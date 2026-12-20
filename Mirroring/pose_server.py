"""Stream webcam, JSONL recordings, or reference poses to the local Unity mirroring demo."""
import argparse
import asyncio
import contextlib
from dataclasses import dataclass
from http import HTTPStatus
from itertools import count, product
import json
import math
import os
from pathlib import Path
import secrets
import tempfile
import threading
import time
from uuid import uuid4

import cv2
import mediapipe as mp
import numpy as np
from mediapipe.tasks import python as mp_python
from mediapipe.tasks.python import vision
from websockets.asyncio.server import serve
from websockets.exceptions import ConnectionClosed
from pose_quality import PoseQuality
from person_tracker import PersonTracker, visible
from pose_preview import preview_routes, render_frame


@dataclass
class HandObservation:
    wrist: tuple
    extension: tuple
    label: str
    world: list

    @classmethod
    def read(cls, result, index):
        image = result.hand_landmarks[index]
        world = result.hand_world_landmarks[index]
        if len(image) != 21 or len(world) != 21:
            return None
        wrist = (image[0].x, image[0].y)
        xyz = [(p.x, p.y, p.z) for p in world]
        if not all(map(math.isfinite, wrist)) or not all(all(map(math.isfinite, p)) for p in xyz):
            return None
        # Tip-to-base distance divided by finger length distinguishes a fist from an open hand.
        extension = []
        for base in (1, 5, 9, 13, 17):
            length = sum(math.dist(xyz[j], xyz[j + 1]) for j in range(base, base + 3))
            extension.append(math.dist(xyz[base], xyz[base + 3]) / max(length, .001))
        labels = result.handedness[index] if index < len(result.handedness) else []
        label = labels[0].category_name if labels and labels[0].score >= .8 else None
        return cls(wrist, tuple(extension), label, world)


class HandMatcher:
    def __init__(self):
        self.history = {}

    def match(self, pose, result, timestamp, screened_world=None, other_poses=()):
        self.history = {s: old for s, old in self.history.items() if 0 <= timestamp - old[0] <= 350}
        if not pose or not result:
            return []
        count = min(len(result.hand_landmarks), len(result.hand_world_landmarks))
        observations = [obs for i in range(count) if (obs := HandObservation.read(result, i))]
        if not observations:
            return []
        costs, anchored, corroborated = {}, {}, set()
        for i, obs in enumerate(observations):
            foreign = min((math.dist(obs.wrist, (body[j].x, body[j].y))
                           for body in other_poses for j in (15, 16)
                           if len(body) == 33 and visible(body[j])), default=math.inf)
            distances = {}
            for side, index in (('left', 15), ('right', 16)):
                if screened_world and min(screened_world[index]["visibility"], screened_world[index]["presence"]) < .5:
                    continue
                wrist = pose[0][index]
                if min(wrist.visibility or 0, wrist.presence or 0) >= .5:
                    distances[side] = math.dist(obs.wrist, (wrist.x, wrist.y))
            for side, other in (('left', 'right'), ('right', 'left')):
                if screened_world and side not in distances:
                    continue
                distance = distances.get(side, math.inf)
                if foreign < .18 and foreign <= distance + .035:
                    continue
                previous = self.history.get(side)
                clear = distance < .10 and distances.get(other, math.inf) - distance > .07
                if other not in distances and previous and obs.label and previous[1].label:
                    clear = clear and obs.label == previous[1].label
                anchored[i, side] = clear
                if clear:
                    costs[i, side] = distance * .25
                elif previous:
                    _, last = previous
                    travel = math.dist(obs.wrist, last.wrist)
                    if travel > .18 or (side in distances and distance > .18):
                        continue
                    shape = sum(abs(a - b) for a, b in zip(last.extension, obs.extension)) / 5
                    mismatch = bool(last.label and obs.label and last.label != obs.label)
                    costs[i, side] = .45 * min(distance, .14) + .45 * travel + .10 * shape + .09 * mismatch
                    if distance < .10 and obs.label and last.label == obs.label:
                        corroborated.add((i, side))
                elif distance < .18:
                    costs[i, side] = distance

        assignment = self.assign(costs, len(observations))
        hands = []
        for i, side in enumerate(assignment):
            if not side:
                continue
            obs = observations[i]
            if anchored[i, side]:
                self.history[side] = (timestamp, obs)
            elif side in self.history:
                anchor_time, last = self.history[side]
                if (i, side) in corroborated:
                    anchor_time = timestamp
                self.history[side] = (anchor_time, HandObservation(obs.wrist, last.extension, last.label, obs.world))
            hands.append(dict(side=side, landmarks=[dict(x=p.x, y=p.y, z=p.z) for p in obs.world]))
        return hands

    @staticmethod
    def assign(costs, size):
        """Only one observation per side. Keep near ties for ambiguity rejection."""
        ranked = []
        choices = [None, *range(size)]
        for left, right in product(choices, repeat=2):
            if left is not None and left == right:
                continue
            score = .19 * (size - (left is not None) - (right is not None))
            if left is not None:
                score += costs.get((left, "left"), math.inf)
            if right is not None:
                score += costs.get((right, "right"), math.inf)
            if math.isfinite(score):
                ranked.append((score, left, right))
        best, left, right = min(ranked, key=lambda row: row[0])
        result = [None] * size
        for column, side, index in ((1, "left", left), (2, "right", right)):
            if index is not None and not any(
                    row[0] - best < .018 and row[column] != index for row in ranked):
                result[index] = side
        return result


class LatestFrameGrabber:
    """Continuously drains OpenCV capture buffers and keeps only the newest frame."""
    def __init__(self, cap):
        self.cap = cap
        self.stop_event = threading.Event()
        self.ready = threading.Event()
        self.lock = threading.Lock()
        self.latest = None
        self.thread = threading.Thread(target=self._run, daemon=True)

    def start(self):
        self.thread.start()

    def _run(self):
        last_ts = 0
        while not self.stop_event.is_set():
            try:
                ok, frame = self.cap.read()
            except cv2.error:
                ok, frame = False, None
            if not ok:
                with self.lock:
                    self.latest = (-1, None, None)
                self.ready.set()
                break
            ts = max(last_ts + 1, time.monotonic_ns() // 1_000_000)
            last_ts = ts
            with self.lock:
                self.latest = (ts, frame, time.time())
            self.ready.set()

    def pop_latest(self, timeout=0.5):
        if not self.ready.wait(timeout):
            return None
        self.ready.clear()
        with self.lock:
            item = self.latest
            self.latest = None
            return item

    def stop(self):
        self.stop_event.set()
        self.ready.set()
        self.thread.join()


class RecordingError(Exception):
    """A failed recording needs operator attention, not a camera reconnect."""


def recording_paths(path):
    """One generator per service. Never overwrite an earlier session."""
    for session in count(1):
        if path is None or session == 1:
            yield path
        else:
            yield path.with_name(f"{path.stem}-{session:03d}{path.suffix}")


class BaseWorker:
    """Common snapshot publication, optional JSONL recording, and wake-up callback."""
    def __init__(self, on_publish=None, record_path=None):
        self.on_publish = on_publish
        self.record_path = Path(record_path) if record_path else None
        self._record_file = None
        self.stop_event = threading.Event()
        self.lock = threading.Lock()
        self.snapshot = None
        self.thread = threading.Thread(target=self.run, daemon=True)

    def _open_recorder(self):
        if self.record_path is not None:
            try:
                self.record_path.parent.mkdir(parents=True, exist_ok=True)
                self._record_file = self.record_path.open("x", encoding="utf-8")
            except OSError as error:
                raise RecordingError(str(error)) from error
            print(f"Aufzeichnung: {self.record_path}", flush=True)

    def fail(self, error, code="source_failed"):
        print(f"Pose-Quelle: {error}", flush=True)
        if isinstance(error, RecordingError):
            code = "record_failed"
        message = {
            "source_failed": "Kamera ausgefallen",
            "record_failed": "Aufzeichnung fehlgeschlagen (siehe Terminal)",
            "replay_failed": "Wiedergabe fehlgeschlagen (siehe Terminal)",
        }[code]
        self.publish(type="error", code=code, message=message, valid=False)

    def _close_recorder(self):
        if self._record_file is not None:
            with contextlib.suppress(Exception):
                self._record_file.close()
            self._record_file = None

    def publish(self, **message):
        if self._record_file is not None and message.get("type") == "pose":
            try:
                self._record_file.write(json.dumps(message, allow_nan=False) + "\n")
                self._record_file.flush()
            except OSError as error:
                raise RecordingError(str(error)) from error
        with self.lock:
            self.snapshot = message
        if self.on_publish is not None:
            self.on_publish()

    def latest(self):
        with self.lock:
            return self.snapshot

    def publish_pose(self, landmarks, capture_ts, hands=None, regions=None, done_ts=None, selection_id=None):
        valid = len(landmarks) == 33 and all(
            isinstance(value, (int, float)) and math.isfinite(value)
            for point in landmarks for value in point.values())
        done_ms = done_ts if done_ts is not None else (time.monotonic_ns() // 1_000_000)
        self.publish(
            type="pose",
            schemaVersion=1,
            selectionId=selection_id,
            coordinateSpace="mediapipe_world_m",
            sourceTimestampMs=capture_ts,
            captureTimestampMs=capture_ts,
            poseDoneTimestampMs=done_ms,
            timestampMs=done_ms,
            valid=valid,
            regions=regions or {},
            landmarks=landmarks if valid else [],
            hands=(hands or []) if valid else [],
        )

    def run(self):
        raise NotImplementedError

    async def stop(self):
        self.stop_event.set()
        await asyncio.to_thread(self.thread.join, 5.0)
        return not self.thread.is_alive()


class CaptureWorker(BaseWorker):
    """Owns camera/model; publishes a single immutable latest snapshot."""
    def __init__(self, index, model, hand_model=None, on_publish=None, record_path=None,
                 preview=False, open_source=None):
        super().__init__(on_publish=on_publish, record_path=record_path)
        self.index, self.model, self.hand_model = index, model, hand_model
        self.hand_matcher = HandMatcher()
        self.pose_quality = PoseQuality()
        self.tracker = PersonTracker()
        self.preview = preview
        self.preview_frame = None
        self.open_source = open_source or self._open_camera

    @staticmethod
    def _open_camera(index):
        if os.name == "nt":
            cap = cv2.VideoCapture(index, cv2.CAP_DSHOW)
            if cap.isOpened():
                return cap
            cap.release()
        return cv2.VideoCapture(index)

    def run(self):
        cap, grabber, detector, hand_detector = None, None, None, None
        try:
            options = vision.PoseLandmarkerOptions(
                base_options=mp_python.BaseOptions(
                    model_asset_path=str(self.model),
                    delegate=mp_python.BaseOptions.Delegate.CPU),
                running_mode=vision.RunningMode.VIDEO, num_poses=4,
                output_segmentation_masks=False)
            detector = vision.PoseLandmarker.create_from_options(options)
            if self.hand_model is not None:
                try:
                    hand_options = vision.HandLandmarkerOptions(
                        base_options=mp_python.BaseOptions(
                            model_asset_path=str(self.hand_model),
                            delegate=mp_python.BaseOptions.Delegate.CPU),
                        running_mode=vision.RunningMode.VIDEO, num_hands=8)
                    hand_detector = vision.HandLandmarker.create_from_options(hand_options)
                except Exception as error:
                    print(f"Handtracking nicht verfuegbar: {error}", flush=True)
            if self.stop_event.is_set():
                return

            cap = self.open_source(self.index)
            if not cap.isOpened():
                raise RuntimeError(f"Kamera {self.index} nicht verfuegbar")
            self._open_recorder()
            cap.set(cv2.CAP_PROP_BUFFERSIZE, 1)
            cap.set(cv2.CAP_PROP_FRAME_WIDTH, 640)
            cap.set(cv2.CAP_PROP_FRAME_HEIGHT, 480)
            cap.set(cv2.CAP_PROP_FPS, 30)

            grabber = LatestFrameGrabber(cap)
            grabber.start()
            self.publish(type="status", state="capturing", message="Kamera aktiv")

            last_mp_ts = 0
            last_preview_ts = -100
            filter_target = None
            selection_id = None
            while not self.stop_event.is_set():
                item = grabber.pop_latest(timeout=0.25)
                if item is None:
                    continue
                capture_ts, frame, captured_at = item
                if capture_ts < 0 or frame is None:
                    raise RuntimeError("Kamera liefert kein Bild")

                mp_ts = max(last_mp_ts + 1, capture_ts)
                last_mp_ts = mp_ts
                image = mp.Image(image_format=mp.ImageFormat.SRGB,
                                 data=cv2.cvtColor(frame, cv2.COLOR_BGR2RGB))
                result = detector.detect_for_video(image, mp_ts)
                projected = result.pose_landmarks
                selected, matched, progress = self.tracker.update(
                    projected, capture_ts, frame.shape[1] / frame.shape[0])
                if self.tracker.target != filter_target:
                    self.pose_quality = PoseQuality()
                    self.hand_matcher = HandMatcher()
                    filter_target = self.tracker.target
                    selection_id = uuid4().hex if filter_target is not None else None
                try:
                    hand_result = (hand_detector.detect_for_video(image, mp_ts)
                                   if hand_detector and selected is not None else None)
                except Exception as error:
                    print(f"Handtracking beendet: {error}", flush=True)
                    hand_detector.close()
                    hand_detector = None
                    hand_result = None

                points = result.pose_world_landmarks
                landmarks = [dict(x=p.x, y=p.y, z=p.z,
                                  visibility=p.visibility, presence=p.presence)
                             for p in points[selected]] if selected is not None and selected < len(points) else []
                selected_pose = projected[selected] if selected is not None else []
                landmarks, regions = self.pose_quality.screen_with_regions(
                    landmarks, selected_pose if landmarks else [], capture_ts)
                hands = self.hand_matcher.match(
                    [selected_pose] if landmarks else [], hand_result, capture_ts,
                    screened_world=landmarks if landmarks else None,
                    other_poses=[pose for i, pose in enumerate(projected) if i != selected])
                done_ts = time.monotonic_ns() // 1_000_000
                self.publish_pose(landmarks, capture_ts, hands, regions=regions,
                                  done_ts=done_ts, selection_id=selection_id)
                if self.preview and capture_ts - last_preview_ts >= 100:
                    self.preview_frame = render_frame(
                        frame, projected, vision.PoseLandmarksConnections.POSE_LANDMARKS,
                        selected, matched, progress, self.tracker.target, captured_at)
                    last_preview_ts = capture_ts
        except Exception as error:
            self.fail(error)
        finally:
            self.preview_frame = None
            try:
                if grabber is not None:
                    grabber.stop()
                if cap is not None:
                    cap.release()
            finally:
                self._close_recorder()
                if detector is not None:
                    detector.close()
                if hand_detector is not None:
                    hand_detector.close()


class JsonlReplayWorker(BaseWorker):
    """Replays a recorded .jsonl pose session using its original inter-frame intervals."""
    def __init__(self, replay_path, on_publish=None):
        super().__init__(on_publish=on_publish)
        self.replay_path = Path(replay_path)

    @staticmethod
    def validate(record):
        def points(data, size, fields):
            return (isinstance(data, list) and len(data) == size and all(
                isinstance(p, dict) and all(type(p.get(k)) in (int, float)
                                            and math.isfinite(p[k]) and abs(p[k]) <= 3.4e38
                                            for k in fields) for p in data))

        stamp = record.get("sourceTimestampMs")
        if (type(record.get("schemaVersion")) is not int or record["schemaVersion"] != 1
                or record.get("coordinateSpace") != "mediapipe_world_m"
                or type(stamp) is not int or not 0 <= stamp < 2**63
                or type(record.get("valid")) is not bool
                or not isinstance(record.get("selectionId"), (str, type(None)))):
            raise ValueError("Ungueltige Pose-Metadaten")
        regions = record.get("regions", {})
        if not isinstance(regions, dict) or not all(type(v) is bool for v in regions.values()):
            raise ValueError("Ungueltige Regionsmaske")
        size = 33 if record["valid"] else 0
        if not points(record.get("landmarks"), size, ("x", "y", "z", "visibility", "presence")):
            raise ValueError("Ungueltige Koerperpunkte")
        hands = record.get("hands", [])
        if (not isinstance(hands, list) or len(hands) > (2 if size else 0)
                or not all(isinstance(h, dict) and h.get("side") in ("left", "right")
                           and points(h.get("landmarks"), 21, "xyz") for h in hands)
                or len({h["side"] for h in hands}) != len(hands)):
            raise ValueError("Ungueltige Handpunkte")
        # Reject non-finite numbers in optional fields before waking the sender.
        json.dumps(record, allow_nan=False)

    def records(self):
        with self.replay_path.open(encoding="utf-8") as stream:
            previous = None
            for number, line in enumerate(stream, 1):
                if self.stop_event.is_set():
                    return
                if not line.strip():
                    continue
                try:
                    item = json.loads(line)
                    if not isinstance(item, dict):
                        raise ValueError("JSON-Objekt erwartet")
                    if item.get("type") != "pose":
                        continue
                    self.validate(item)
                    stamp = item["sourceTimestampMs"]
                    if previous is not None and not 0 <= stamp - previous < threading.TIMEOUT_MAX * 1000:
                        raise ValueError("Ungueltiger Zeitabstand")
                    previous = stamp
                except (ValueError, OverflowError) as error:
                    raise ValueError(f"Zeile {number}: {error}") from error
                yield item

    def run(self):
        try:
            self.publish(type="status", state="capturing", message=f"Replay aktiv: {self.replay_path.name}")
            while not self.stop_event.is_set():
                first = None
                for record in self.records():
                    if self.stop_event.is_set():
                        return
                    stamp = record["sourceTimestampMs"]
                    if first is None:
                        first = stamp
                        start = time.monotonic()
                    delay = (stamp - first) / 1000.0 - (time.monotonic() - start)
                    if delay > 0 and self.stop_event.wait(delay):
                        return
                    now_ms = time.monotonic_ns() // 1_000_000
                    self.publish_pose(record["landmarks"], now_ms, record.get("hands"),
                                      record.get("regions"), now_ms, record.get("selectionId"))
                if first is None and not self.stop_event.is_set():
                    raise ValueError("Keine Pose-Frames in der Replay-Datei")
                if self.stop_event.wait(0.25):
                    return
        except Exception as error:
            self.fail(error, "replay_failed")


class PlaybackWorker(BaseWorker):
    """Repeats isolated, combined and partially occluded upper-body poses."""
    def __init__(self, index, on_publish=None, record_path=None):
        super().__init__(on_publish=on_publish, record_path=record_path)
        self.index = index

    @staticmethod
    def hand(side, curls=(0, 0, 0, 0, 0), turn=0):
        """Deterministic 21-point hand with independently bending fingers."""
        sign = 1 if side == "left" else -1
        points = [(0., 0., 0.)]
        for finger, spread in enumerate((-.042, -.023, 0., .023, .044)):
            bend = curls[finger]
            base = (sign * spread, -.035 if finger else -.02, 0.)
            points.append(base)
            direction = np.array([sign * (-.55 if finger == 0 else 0.), -(.8 if finger == 0 else 1.), 0.])
            position = np.array(base)
            for segment in range(3):
                angle = bend * (segment + 1) * .52
                step = np.array([direction[0], direction[1] * math.cos(angle), math.sin(angle)])
                position = position + (.025 if finger else .021) * step
                points.append(tuple(position))
        rotation = cv2.Rodrigues(np.radians((0, turn, 0)))[0]
        return dict(side=side, landmarks=[dict(zip(("x", "y", "z"), map(float, rotation @ np.array(p))))
                                          for p in points])

    @staticmethod
    def pose(*, left=False, right=False, trunk=(0, 0, 0), head=(0, 0, 0),
             invalid_arm=False, hidden_face=False, stance="stand"):
        vertices = {0: (0, -.68, -.11), 7: (.075, -.70, 0), 8: (-.075, -.70, 0)}
        for side, raised, sign in ((11, left, 1), (12, right, -1)):
            vertices[side] = (.18 * sign, -.46, 0)
            vertices[side + 2] = ((.44 if raised else .21) * sign, -.56 if raised else -.18, 0)
            vertices[side + 4] = ((.45 if raised else .23) * sign, -.80 if raised else .06, 0)
        if invalid_arm:
            vertices[14] = vertices[12]
        head_rotation = cv2.Rodrigues(np.radians(head))[0]
        torso_rotation = cv2.Rodrigues(np.radians(trunk))[0]
        ears = np.array([0, -.70, 0])
        landmarks = [dict(x=0., y=0., z=0., visibility=0., presence=0.) for _ in range(33)]
        for index, position in vertices.items():
            if index in (0, 7, 8):
                position = ears + head_rotation @ (position - ears)
            x, y, z = torso_rotation @ position
            confidence = 0. if hidden_face and index in (0, 7, 8) else 1.
            landmarks[index] = dict(x=float(x), y=float(y), z=float(z),
                                    visibility=confidence, presence=confidence)
        for index, x in ((23, .14), (24, -.14)):
            lift = stance == ("lift_left" if index == 23 else "lift_right")
            squat = stance == "squat"
            knee = (x, .24 if lift else .34 if squat else .42, -.32 if lift else -.24 if squat else -.02)
            ankle = np.array((x, .50 if lift else .68 if squat else .84, -.12 if lift else 0.))
            axis = np.array((.10 if stance == "foot_turn" else 0.,
                             .08 if stance == "roll" else 0., -.16))
            if stance == "roll":
                ankle[1] -= .08
            for offset, pos in enumerate(((x, 0., 0.), knee, ankle,
                                          ankle + (0., .04, .045), ankle + axis + (0., .04, .045))):
                i = index + offset * 2
                if stance == "turn":
                    pos = torso_rotation @ pos
                visible = not (index == 24 and ((stance == "hide_leg" and offset > 0)
                                                or (stance == "hide_toe" and offset == 4)))
                landmarks[i] = dict(x=float(pos[0]), y=float(pos[1]), z=float(pos[2]),
                                    visibility=float(visible), presence=float(visible))
        return landmarks

    @classmethod
    def angle_poses(cls):
        poses = []
        for left_elbow, right_elbow, knee in ((0, 0, 0), (22, 22, 18), (0, 70, 8)):
            pose = cls.pose()
            for shoulder, hip, angle in ((11, 23, left_elbow), (12, 24, right_elbow)):
                x = pose[shoulder]["x"]
                elbow_y = pose[shoulder]["y"] + .28
                bend = math.radians(angle)
                pose[shoulder + 2].update(x=x, y=elbow_y, z=0.)
                pose[shoulder + 4].update(x=x, y=elbow_y + .24 * math.cos(bend), z=-.24 * math.sin(bend))
                half = math.radians(knee / 2)
                height = .42 * math.cos(half)
                pose[hip + 2].update(y=height, z=-.42 * math.sin(half))
                for offset in (4, 6, 8):
                    pose[hip + offset]["y"] += 2 * height - .84
            poses.append(pose)
        return poses

    @classmethod
    def sequence(cls):
        sequence = [
            (cls.pose(), 2.5),
            (cls.pose(right=True), 1.5),
            (cls.pose(left=True), 1.5),
            (cls.pose(left=True, right=True), 1.5),
            (cls.pose(trunk=(0, 35, 0)), 1.5),
            (cls.pose(trunk=(25, 0, 0)), 1.5),
            (cls.pose(trunk=(0, 0, 20)), 1.5),
            (cls.pose(head=(0, 30, 0)), 1.5),
            (cls.pose(head=(20, 0, 0)), 1.5),
            (cls.pose(head=(0, 0, 20)), 1.5),
            (cls.pose(left=True, right=True, trunk=(0, 35, 0), head=(20, 0, 0)), 1.5),
            (cls.pose(left=True, right=True, head=(20, 0, 0), invalid_arm=True), 1.5),
            (cls.pose(left=True, right=True, hidden_face=True), 1.5),
            (None, 1.5),
            (cls.pose(left=True, right=True), 1.5),
        ]
        for i in range(91):
            pose = cls.pose()
            angle = math.radians(min(i, 60) * 1.5)
            jitter = .012 * (-1) ** i if i >= 60 else 0
            for index, length in ((14, .28), (16, .52)):
                pose[index].update(x=-.18 - length * math.sin(angle),
                                   y=-.46 + length * math.cos(angle), z=jitter)
            if i == 76:
                pose[16]["z"] += .18
            sequence.append((pose, 1 / 30))
        sequence.extend([
            (cls.pose(left=True, right=True), 1.5, [cls.hand("left"), cls.hand("right")]),
            (cls.pose(left=True, right=True), 1.5, [cls.hand("left", (1, 1, 1, 1, 1)), cls.hand("right", (1, 1, 1, 1, 1))]),
            (cls.pose(left=True, right=True), 1.5, [cls.hand("left", (1, 0, 1, 1, 1)), cls.hand("right", (1, 0, 1, 1, 1))]),
            (cls.pose(left=True, right=True), 1.5, [cls.hand("left", (0, 1, 0, 1, 0)), cls.hand("right", (1, 0, 1, 0, 1))]),
            (cls.pose(left=True, right=True), 1.5, [cls.hand("left", turn=45), cls.hand("right", turn=-45)]),
            (cls.pose(left=True, right=True), 1.5, [cls.hand("right")]),
            (cls.pose(left=True, right=True), 1.5, [cls.hand("left"), cls.hand("right")]),
        ])
        sequence.extend((pose, 3.0) for pose in cls.angle_poses())
        for stance in ("stand", "squat", "lift_right", "lift_left", "foot_turn", "roll",
                       "turn", "hide_toe", "hide_leg", "stand"):
            turn = (0, 25, 0) if stance == "turn" else (0, 0, 0)
            sequence.append((cls.pose(stance=stance, trunk=turn), 3.0))
        return sequence

    def run(self):
        try:
            self._open_recorder()
            sequence = self.sequence()
            self.publish(type="status", state="capturing", message="Referenzdaten aktiv")
            while not self.stop_event.is_set():
                for phase in sequence:
                    landmarks, duration = phase[:2]
                    hands = phase[2] if len(phase) > 2 else []
                    if landmarks is None:
                        self.stop_event.wait(duration)
                    elif self.play_pose(landmarks, duration, hands):
                        return
                    if self.stop_event.is_set():
                        return
        except Exception as error:
            self.fail(error, "replay_failed")
        finally:
            self._close_recorder()

    def play_pose(self, landmarks, seconds, hands=None):
        deadline = time.monotonic() + seconds
        while not self.stop_event.is_set() and time.monotonic() < deadline:
            now_ms = time.monotonic_ns() // 1_000_000
            self.publish_pose(landmarks, now_ms, hands, done_ts=now_ms)
            if self.stop_event.wait(1 / 30):
                return True
        return self.stop_event.is_set()


class PoseService:
    def __init__(self, create_worker):
        self.create_worker = create_worker
        self.connected = False
        self.worker = None

    async def handler(self, socket):
        if self.connected or (self.worker and self.worker.thread.is_alive()):
            await socket.close(1008, "Kamera besetzt oder wird noch freigegeben")
            return
        self.connected = True
        loop = asyncio.get_running_loop()
        pose_ready = asyncio.Event()

        def notify_pose():
            loop.call_soon_threadsafe(pose_ready.set)

        async def receive():
            async for raw in socket:
                try:
                    data = json.loads(raw)
                    if not isinstance(data, dict):
                        raise ValueError("JSON-Objekt erforderlich")
                    command = data.get("type")
                    if command == "start":
                        index = data.get("cameraIndex", 0)
                        if type(index) is not int or not 0 <= index <= 10:
                            raise ValueError("cameraIndex muss eine Ganzzahl von 0 bis 10 sein")
                        if self.worker and self.worker.thread.is_alive():
                            raise ValueError("Kamera bereits aktiv oder wird noch freigegeben")
                        self.worker = self.create_worker(index, notify_pose)
                        self.worker.thread.start()
                        await socket.send(json.dumps(dict(type="status", state="starting", message="Pose-Quelle startet")))
                    elif command == "stop":
                        if self.worker and not await self.worker.stop():
                            raise ValueError("Kamera wird noch freigegeben; neuer Start ist gesperrt")
                        self.worker = None
                        await socket.send(json.dumps(dict(type="status", state="idle", message="Kamera aus")))
                    else:
                        raise ValueError("Unbekannter Befehl; start oder stop erwartet")
                except (ValueError, TypeError) as error:
                    await socket.send(json.dumps(dict(type="error", message=str(error))))

        async def send():
            last_snapshot = None
            sequence = 0
            while True:
                await pose_ready.wait()
                pose_ready.clear()
                worker = self.worker
                if worker is None or worker.stop_event.is_set():
                    continue
                snapshot = worker.latest()
                if snapshot is None or snapshot is last_snapshot:
                    continue
                last_snapshot = snapshot
                if snapshot["type"] == "pose":
                    sequence += 1
                    snapshot = dict(
                        snapshot,
                        sequence=sequence,
                        sendTimestampMs=time.monotonic_ns() // 1_000_000,
                    )
                await socket.send(json.dumps(snapshot, allow_nan=False))
                if snapshot.get("code") in ("source_failed", "record_failed", "replay_failed"):
                    await socket.close(1011, "Pose-Quelle beendet")
                    return

        tasks = []
        try:
            await socket.send(json.dumps(dict(type="status", state="idle", message="Verbunden; Kamera aus")))
            tasks = [asyncio.create_task(receive()), asyncio.create_task(send())]
            done, _ = await asyncio.wait(tasks, return_when=asyncio.FIRST_COMPLETED)
            for task in done:
                task.result()
        except ConnectionClosed:
            pass
        finally:
            for task in tasks:
                task.cancel()
            await asyncio.gather(*tasks, return_exceptions=True)
            try:
                if self.worker and not await self.worker.stop():
                    print("Kamera-Thread antwortet nicht; neue Verbindungen bleiben gesperrt", flush=True)
            finally:
                self.connected = False


def token_path(port):
    base = Path(os.environ["LOCALAPPDATA"]) if os.name == "nt" else Path.home() / ".local/share"
    return base / "EVA" / "Mirroring" / f"pose-{port}.token"


@contextlib.contextmanager
def publish_token(path, key):
    path.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(dir=path.parent, delete=False) as handle:
        temp = Path(handle.name)
        handle.write(key.encode("ascii"))
    try:
        temp.replace(path)
        yield
    finally:
        temp.unlink(missing_ok=True)
        with contextlib.suppress(FileNotFoundError):
            if path.read_text(encoding="ascii") == key:
                path.unlink()


def local_server(service, port, key, preview_key=None):
    preview = preview_routes(service, preview_key) if preview_key else None

    def authorize(connection, request):
        host = f"127.0.0.1:{connection.local_address[1]}"
        if request.headers.get_all("Host") != [host]:
            return connection.respond(HTTPStatus.FORBIDDEN, "Lokaler Host erforderlich")
        if request.path.startswith("/preview"):
            if not preview:
                return connection.respond(HTTPStatus.NOT_FOUND, "Vorschau deaktiviert")
            origins = request.headers.get_all("Origin")
            if origins and origins != ["http://" + host]:
                return connection.respond(HTTPStatus.FORBIDDEN, "Ungueltige Herkunft")
            return preview(connection, request)
        if (request.path != "/" or "Origin" in request.headers
                or request.headers.get_all("Authorization") != ["Bearer " + key]):
            return connection.respond(HTTPStatus.FORBIDDEN, "Sitzungsschluessel erforderlich")
        return None

    return serve(service.handler, "127.0.0.1", port, max_size=2048, max_queue=4,
                 origins=[None], process_request=authorize)


async def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--port", type=int, default=8766)
    parser.add_argument("--preview", action="store_true", help="Lokale Posevorschau aktivieren.")
    parser.add_argument("--model", type=Path, default=Path(__file__).parent / "models/pose_landmarker_lite.task")
    parser.add_argument("--hand-model", type=Path, default=Path(__file__).parent / "models/hand_landmarker.task")
    parser.add_argument("--playback", action="store_true",
                        help="Synthetische Referenzfolge abspielen; keine Webcam verwenden.")
    parser.add_argument("--record", type=Path, default=None,
                        help="Erkannte Pose-Frames als .jsonl-Datei aufzeichnen.")
    parser.add_argument("--replay", type=Path, default=None,
                        help="Aufgezeichnete .jsonl-Datei wiedergeben; keine Webcam verwenden.")
    args = parser.parse_args()
    paths = recording_paths(args.record)

    if args.preview and (args.replay or args.playback):
        parser.error("--preview benoetigt eine Webcam-Aufnahme")
    if args.replay and (args.record or args.playback):
        parser.error("--replay ist mit --playback und --record nicht kombinierbar")
    if args.replay is not None:
        if not args.replay.is_file():
            parser.error(f"Replay-Datei nicht gefunden: {args.replay}")
        replay_path = args.replay.resolve()
        service = PoseService(lambda _index, notify: JsonlReplayWorker(replay_path, on_publish=notify))
        source = f"JSONL-Replay ({replay_path.name})"
    elif args.playback:
        service = PoseService(lambda index, notify: PlaybackWorker(index, on_publish=notify, record_path=next(paths)))
        source = "Referenzdaten"
    else:
        if not args.model.is_file():
            parser.error("Pose-Modell fehlt. Zuerst setup_mirroring.ps1 ausfuehren.")
        model = args.model.resolve()
        hand_model = args.hand_model.resolve() if args.hand_model.is_file() else None
        if hand_model is None:
            print("Hand-Modell fehlt; nur Oberkoerper aktiv. setup_mirroring.ps1 ausfuehren.", flush=True)
        service = PoseService(
            lambda index, notify: CaptureWorker(
                index, model, hand_model, on_publish=notify, record_path=next(paths), preview=args.preview))
        source = f"Webcam ({model.name})"

    key = secrets.token_urlsafe(32)
    preview_key = secrets.token_urlsafe(32) if args.preview else None
    async with local_server(service, args.port, key, preview_key) as server:
        port = server.sockets[0].getsockname()[1]
        with publish_token(token_path(port), key):
            print(f"Pose-Dienst: ws://127.0.0.1:{port}; {source} wartet auf Start", flush=True)
            if preview_key:
                print(f"Posevorschau: http://127.0.0.1:{port}/preview/open#{preview_key}", flush=True)
            await asyncio.Future()


if __name__ == "__main__":
    with contextlib.suppress(KeyboardInterrupt):
        asyncio.run(main())
