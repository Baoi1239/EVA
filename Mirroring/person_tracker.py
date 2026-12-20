"""Associate image poses and select one person by a sustained hand raise."""
from dataclasses import dataclass, field
from itertools import product
from math import dist, isfinite


def visible(point):
    return (min(point.visibility or 0, point.presence or 0) >= .5
            and all(isfinite(v) and 0 <= v <= 1 for v in (point.x, point.y)))


ANCHORS = (11, 12, 23, 24)


def torso(pose, aspect, reference=None):
    if len(pose) != 33:
        return None
    points = {i: (pose[i].x * aspect, pose[i].y) for i in ANCHORS if visible(pose[i])}
    complete = len(points) == 4
    if not complete:
        if len(points) != 3 or reference is None:
            return None
        # Estimate translation only for association. Never edit the original pose.
        delta = tuple(sum(p[k] - reference.anchors[i][k] for i, p in points.items()) / 3
                      for k in (0, 1))

        def translated(i):
            return tuple(a + b for a, b in zip(reference.anchors[i], delta))

        if any(dist(p, translated(i)) > .25 * reference.size for i, p in points.items()):
            return None
        missing = next(i for i in ANCHORS if i not in points)
        points[missing] = translated(missing)
    shoulder, hip = [
        tuple((u + v) / 2 for u, v in zip(points[a], points[b]))
        for a, b in ((11, 12), (23, 24))
    ]
    size = dist(shoulder, hip)
    if size >= .02:
        return tuple((a + b) / 2 for a, b in zip(shoulder, hip)), size, points if complete else None
    return None


@dataclass
class Track:
    center: tuple
    size: float
    seen: int
    anchors: dict
    last_full: int
    velocity: tuple = (0., 0.)
    raised: dict = field(default_factory=dict)


class PersonTracker:
    hold_ms = 1000
    lost_ms = 1000
    partial_ms = 500

    def __init__(self):
        self.tracks = {}
        self.target = None
        self.next_id = 1

    def update(self, poses, now, aspect=1.):
        tracks = self.tracks
        if self.target is not None and now - tracks[self.target].seen > self.lost_ms:
            self.target = None
            for track in tracks.values():
                track.raised.clear()
        for key in list(tracks):
            if now - tracks[key].seen > self.lost_ms:
                del tracks[key]
        target = tracks.get(self.target)
        reference = target if target and now - target.last_full <= self.partial_ms else None
        candidates = {i: body for i, pose in enumerate(poses) if (body := torso(pose, aspect, reference))}
        ids = list(tracks)
        costs = []
        for key in ids:
            track = tracks[key]
            elapsed = min(now - track.seen, 250)
            predicted = tuple(p + v * elapsed for p, v in zip(track.center, track.velocity))
            row = {None: 1.25}
            for i, (center, size, anchors) in candidates.items():
                distance = dist(predicted, center) / track.size
                if anchors is None and (key != self.target or distance > .5 or any(
                        other != key and dist(center, t.center) <= t.size
                        for other, t in tracks.items())):
                    continue
                if distance <= 1 and 2 / 3 <= size / track.size <= 1.5:
                    row[i] = distance
            costs.append(row)
        # A camera result contains at most four poses. Keep the track pool bounded too.
        ranked = []
        for assignment in product(*costs):
            used = [i for i in assignment if i is not None]
            if len(used) == len(set(used)):
                ranked.append((sum(row[i] for row, i in zip(costs, assignment)), assignment))
        best, assignment = min(ranked, key=lambda row: row[0])
        plausible = [option for score, option in ranked if score - best < .25]
        matched = {}
        reserved = set()
        for slot, (key, index) in enumerate(zip(ids, assignment)):
            track = tracks[key]
            alternatives = {option[slot] for option in plausible}
            reserved.update(alternatives - {None})
            if index is None or len(alternatives) != 1:
                track.raised.clear()
                continue
            center, size, anchors = candidates[index]
            if anchors is not None:
                track.anchors, track.last_full = anchors, now
            dt = now - track.seen
            if dt > 250:
                track.raised.clear()
            track.velocity = tuple((b - a) / max(dt, 1) for a, b in zip(track.center, center))
            track.center, track.size, track.seen = center, size, now
            matched[index] = key
        for index in candidates.keys() - reserved:
            if len(tracks) >= 4:
                break
            center, size, anchors = candidates[index]
            if anchors is None:
                continue
            matched[index] = self.next_id
            tracks[self.next_id] = Track(center, size, now, anchors, now)
            self.next_id += 1

        progress = {}
        if self.target is None:
            for index, key in matched.items():
                pose = poses[index]
                raised = tracks[key].raised
                for shoulder, wrist in ((11, 15), (12, 16)):
                    if visible(pose[wrist]) and pose[wrist].y < pose[shoulder].y:
                        raised.setdefault(wrist, now)
                    else:
                        raised.pop(wrist, None)
                progress[index] = min(1., max((now - start for start in raised.values()), default=0) / self.hold_ms)
            ready = [matched[i] for i, value in progress.items() if value == 1.]
            if len(ready) == 1:
                self.target = ready[0]
        selected = next((i for i, key in matched.items() if key == self.target), None)
        return selected, matched, progress
