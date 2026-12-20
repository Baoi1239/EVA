"""Protocol tests and optional camera-free endpoint for MirroringPlayCheck."""
import asyncio
from http.client import HTTPConnection
import json
from pathlib import Path
import secrets
import sys
import tempfile
import time
import tracemalloc
import unittest

from websockets.asyncio.client import connect
from websockets.exceptions import InvalidStatus

from pose_server import (BaseWorker, JsonlReplayWorker, PlaybackWorker, PoseService,
                         local_server, publish_token, recording_paths, token_path)


class FailedCamera(BaseWorker):
    def run(self):
        self.fail(RuntimeError("simulated camera failure"))


async def receive(socket, expected):
    async with asyncio.timeout(4):
        async for message in socket:
            packet = json.loads(message)
            if packet.get("state", packet["type"]) == expected:
                return packet
            if packet["type"] == "error":
                raise AssertionError(packet)
    raise AssertionError(f"Missing {expected}")


class ServiceTest(unittest.IsolatedAsyncioTestCase):
    async def asyncSetUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.path = Path(tmp.name) / "session.jsonl"
        self.paths = recording_paths(self.path)
        self.service = PoseService(lambda i, notify: PlaybackWorker(i, notify, next(self.paths)))
        server = await self.enterAsyncContext(local_server(self.service, 0, "test"))
        self.port = server.sockets[0].getsockname()[1]

    def client(self, key="test", origin=None):
        headers = {"Authorization": "Bearer " + key} if key else {}
        return connect(f"ws://127.0.0.1:{self.port}", proxy=None,
                       additional_headers=headers, origin=origin, close_timeout=2)

    async def released(self):
        async with asyncio.timeout(3):
            while self.service.connected:
                await asyncio.sleep(.01)

    async def test_access_and_disabled_preview(self):
        for key, origin in ((None, None), ("wrong", None), ("test", "https://invalid.example")):
            with self.assertRaises(InvalidStatus) as failure:
                async with self.client(key, origin):
                    self.fail("Unauthorised connection")
            self.assertEqual(failure.exception.response.status_code, 403)
        self.assertIsNone(self.service.worker)

        def request():
            conn = HTTPConnection("127.0.0.1", self.port, timeout=2)
            try:
                conn.request("GET", "/preview/frame.png")
                return conn.getresponse().status
            finally:
                conn.close()
        self.assertEqual(await asyncio.to_thread(request), 404)
        async with self.client() as socket:
            await receive(socket, "idle")
            await socket.send('{"type":"start","cameraIndex":true}')
            await receive(socket, "error")
            self.assertIsNone(self.service.worker)

    async def test_repeated_recordings_and_reconnect(self):
        async def sample(socket):
            await socket.send('{"type":"start"}')
            frame = await receive(socket, "pose")
            await socket.send('{"type":"stop"}')
            await receive(socket, "idle")
            return frame["sequence"]

        async with self.client() as socket:
            first = await sample(socket)
            before = self.path.read_bytes()
            self.assertGreater(await sample(socket), first)
        await self.released()
        async with self.client() as socket:
            self.assertEqual(await sample(socket), 1)
        self.assertEqual(self.path.read_bytes(), before)
        for name in ("session", "session-002", "session-003"):
            worker = JsonlReplayWorker(self.path.with_name(name + ".jsonl"))
            self.assertTrue(list(worker.records())[0]["valid"])

    async def test_existing_recording_is_protected(self):
        self.path.write_bytes(b"keep")
        async with self.client() as socket:
            await socket.send('{"type":"start"}')
            error = await receive(socket, "error")
            self.assertEqual(error["code"], "record_failed")
            self.assertNotIn(str(self.path), error["message"])
            await asyncio.wait_for(socket.wait_closed(), 3)
        self.assertEqual(self.path.read_bytes(), b"keep")

    async def test_failed_camera_releases_socket_and_reconnects(self):
        normal = self.service.create_worker
        self.service.create_worker = lambda i, notify: FailedCamera(notify)
        async with self.client() as socket:
            await socket.send('{"type":"start"}')
            self.assertEqual((await receive(socket, "error"))["code"], "source_failed")
            await asyncio.wait_for(socket.wait_closed(), 3)
            self.assertEqual(socket.close_code, 1011)
        await self.released()
        self.service.create_worker = normal
        async with self.client() as socket:
            await socket.send('{"type":"start"}')
            await receive(socket, "pose")


class ReplayTest(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.path = Path(tmp.name) / "record.jsonl"
        worker = PlaybackWorker(0)
        worker.publish_pose(worker.pose(), 10, [worker.hand("left")], selection_id="person")
        self.pose = worker.latest()

    def test_token_lifetime(self):
        with publish_token(self.path, "old"):
            self.assertEqual(self.path.read_text(), "old")
        self.assertFalse(self.path.exists())
        with publish_token(self.path, "new"):
            self.path.write_text("other")
        self.assertEqual(self.path.read_text(), "other")

    def test_validation_and_lazy_first_frame(self):
        for change in (dict(schemaVersion=2), dict(landmarks=[]), dict(hands=[{}]),
                       dict(sourceTimestampMs="time"), dict(sourceTimestampMs=1),
                       dict(timestampMs=float("nan")), dict(timestampMs=float("inf"))):
            self.path.write_text(json.dumps(self.pose) + "\n" + json.dumps(self.pose | change))
            with self.subTest(change=change):
                stream = JsonlReplayWorker(self.path).records()
                self.assertEqual(next(stream)["selectionId"], "person")
                with self.assertRaisesRegex(ValueError, "Zeile 2"):
                    next(stream)
        self.path.write_text("  \n")
        worker = JsonlReplayWorker(self.path)
        worker.run()
        self.assertEqual(worker.latest()["code"], "replay_failed")

    def test_memory_is_bounded(self):
        def peak(n):
            line = json.dumps(self.pose) + "\n"
            with self.path.open("w") as stream:
                for _ in range(n):
                    stream.write(line)
            tracemalloc.start()
            try:
                self.assertEqual(sum(1 for _ in JsonlReplayWorker(self.path).records()), n)
                return tracemalloc.get_traced_memory()[1]
            finally:
                tracemalloc.stop()
        small = peak(8)
        self.assertLess(peak(400), small + 256 * 1024)

    def test_intervals_loop_and_interruptible_wait(self):
        def write(stamps):
            self.path.write_text("".join(json.dumps(self.pose | dict(sourceTimestampMs=t)) + "\n"
                                         for t in stamps))
        times = []
        def notify():
            if worker.latest()["type"] == "pose":
                times.append(time.monotonic())
                if len(times) == 3:
                    worker.stop_event.set()
        write([0, 100])
        worker = JsonlReplayWorker(self.path, notify)
        worker.thread.start()
        worker.thread.join(3)
        self.assertEqual(len(times), 3)
        self.assertGreaterEqual(times[1] - times[0], .08)
        self.assertGreaterEqual(times[2] - times[1], .23)
        self.assertEqual(worker.latest()["selectionId"], "person")
        write([0, 60000])
        worker = JsonlReplayWorker(self.path)
        worker.thread.start()
        try:
            until = time.monotonic() + 2
            while (worker.latest() or {}).get("type") != "pose" and time.monotonic() < until:
                time.sleep(.01)
            self.assertEqual(worker.latest()["type"], "pose")
        finally:
            worker.stop_event.set()
            worker.thread.join(1)
        self.assertFalse(worker.thread.is_alive())


class SlowCamera(PlaybackWorker):
    """5 Hz body and hands, followed by one occluded hip and a new subject."""
    def run(self):
        hands = [self.hand("left"), self.hand("right")]
        start = time.monotonic_ns() // 1_000_000
        deadline = time.monotonic()
        for n in range(100):
            points = self.pose()
            regions = dict(torso=True, head=True, leftArm=True, rightArm=True,
                           leftLeg=True, rightLeg=True)
            if 16 <= n < 21:
                points[23]["visibility"] = 0.
                regions.update(torso=False, leftLeg=False)
            self.publish_pose(points, start + n * 200, hands, regions,
                              selection_id="A" if n < 21 else "B")
            deadline += .2
            if self.stop_event.wait(max(0., deadline - time.monotonic())):
                return


async def unity_fixture():
    attempts = 0
    def make(index, notify):
        nonlocal attempts
        attempts += 1
        # Exhaust the initial attempt and three automatic retries. Unity must
        # wait for the operator's retry button before starting the good stream.
        return FailedCamera(notify) if attempts <= 4 else SlowCamera(index, notify)

    key = secrets.token_urlsafe(32)
    service = PoseService(make)
    async with local_server(service, 0, key) as server:
        port = server.sockets[0].getsockname()[1]
        with publish_token(token_path(port), key):
            print(f"PORT={port}", flush=True)
            async with asyncio.timeout(150):
                while attempts < 5 or service.connected:
                    await asyncio.sleep(.1)


if __name__ == "__main__":
    if sys.argv[1:] == ["--unity-fixture"]:
        asyncio.run(unity_fixture())
    else:
        unittest.main()
