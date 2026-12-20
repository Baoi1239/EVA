import asyncio
from http.client import HTTPConnection
from types import SimpleNamespace
import unittest

import numpy as np
from mediapipe.tasks.python import vision
from websockets.asyncio.client import connect

from person_tracker import PersonTracker
from pose_preview import render_frame
from pose_server import HandMatcher, PoseService, local_server


def pose(x, raised=False):
    landmarks = [SimpleNamespace(x=x, y=.5, visibility=0., presence=0.) for _ in range(33)]
    for i, dx, y in ((11, -.05, .4), (12, .05, .4), (23, -.05, .6), (24, .05, .6),
                     (15, -.07, .25 if raised else .5), (16, .07, .5)):
        landmarks[i] = SimpleNamespace(x=x + dx, y=y, visibility=1., presence=1.)
    return landmarks


class PersonTrackerTest(unittest.TestCase):
    def test_partial_association_is_bounded_and_never_used_for_selection(self):
        for hidden in (11, 12, 23, 24):
            tracker = PersonTracker()
            partial = pose(.51, True)
            partial[hidden].visibility = .1
            partial[hidden].x = .99
            for t in range(0, 1100, 100):
                self.assertIsNone(tracker.update([partial], t)[0])
            for t in range(1100, 2200, 100):
                tracker.update([pose(.5, True)], t)
            target = tracker.target
            self.assertIsNotNone(target)
            self.assertEqual(tracker.update([partial], 2300)[0], 0)
            self.assertEqual(partial[hidden].x, .99)
            self.assertIsNone(tracker.update([partial, partial], 2400)[0])
            self.assertEqual(tracker.update([partial], 2600)[0], 0)
            self.assertIsNone(tracker.update([partial], 2700)[0])
            self.assertEqual(tracker.update([pose(.5)], 2800)[0], 0)
            self.assertEqual(tracker.target, target)

    def test_select_and_follow_when_detection_order_changes(self):
        tracker = PersonTracker()
        for t in range(0, 1000, 100):
            self.assertIsNone(tracker.update([pose(.25, True), pose(.75)], t)[0])
        self.assertEqual(tracker.update([pose(.75), pose(.25, True)], 1000)[0], 1)
        for t in range(1100, 2300, 100):
            self.assertEqual(tracker.update([pose(.75, True), pose(.25)], t)[0], 1)

    def test_two_gestures_require_one_to_be_lowered(self):
        tracker = PersonTracker()
        for t in range(0, 1100, 100):
            self.assertIsNone(tracker.update([pose(.25, True), pose(.75, True)], t)[0])
        self.assertEqual(tracker.update([pose(.25), pose(.75, True)], 1100)[0], 1)

    def test_ambiguous_crossing_pauses_and_loss_requires_new_gesture(self):
        tracker = PersonTracker()
        for t in range(0, 1100, 100):
            tracker.update([pose(.25, True), pose(.75)], t)
        target = tracker.target
        tracker.update([pose(.35), pose(.65)], 1100)
        self.assertIsNone(tracker.update([pose(.50), pose(.50)], 1200)[0])
        self.assertEqual(tracker.target, target)
        self.assertEqual(tracker.update([pose(.60), pose(.40)], 1300)[0], 0)
        self.assertIsNone(tracker.update([], 1400)[0])
        self.assertIsNone(tracker.update([pose(.75)], 2400)[0])
        self.assertIsNone(tracker.target)
        for t in range(2500, 3500, 100):
            self.assertIsNone(tracker.update([pose(.75, True)], t)[0])
        self.assertEqual(tracker.update([pose(.75, True)], 3500)[0], 0)

    def test_wrist_shared_with_another_person_is_rejected(self):
        body = pose(.25)
        hand = [SimpleNamespace(x=.18, y=.5, z=0.)] * 21
        result = SimpleNamespace(hand_landmarks=[hand], hand_world_landmarks=[hand], handedness=[])
        matcher = HandMatcher()
        self.assertEqual(len(matcher.match([body], result, 0)), 1)
        self.assertEqual(matcher.match([body], result, 20, other_poses=[pose(.25)]), [])


class PreviewTest(unittest.IsolatedAsyncioTestCase):
    async def test_preview_serves_png_without_taking_unity_connection(self):
        frame = np.zeros((480, 640, 3), dtype=np.uint8)
        png = render_frame(frame, [pose(.5)], vision.PoseLandmarksConnections.POSE_LANDMARKS,
                           0, {0: 1}, {}, 1, 0)
        self.assertFalse(frame.any())
        service = PoseService(None)
        async with local_server(service, 0, "test-client", "test-preview") as server:
            port = server.sockets[0].getsockname()[1]
            async with connect(f'ws://127.0.0.1:{port}', proxy=None, close_timeout=2,
                               additional_headers={"Authorization": "Bearer test-client"}) as unity:
                self.assertIn('idle', await asyncio.wait_for(unity.recv(), 3))
                service.worker = SimpleNamespace(preview_frame=png,
                                                 stop_event=asyncio.Event())
                try:
                    def get(path, headers=None):
                        connection = HTTPConnection('127.0.0.1', port, timeout=3)
                        try:
                            connection.request('GET', path, headers=headers or {})
                            reply = connection.getresponse()
                            return reply.status, reply.read(), reply.getheader("Set-Cookie")
                        finally:
                            connection.close()
                    for path in ('/preview', '/preview/frame.png', '/preview/session'):
                        self.assertEqual((await asyncio.to_thread(get, path))[0], 403)
                    login = {"Authorization": "Bearer test-preview"}
                    status, _, cookie = await asyncio.to_thread(get, '/preview/session', login)
                    self.assertEqual(status, 200)
                    self.assertIn("HttpOnly", cookie)
                    self.assertIn("SameSite=Strict", cookie)
                    headers = {"Cookie": cookie.split(";")[0]}
                    self.assertIn(b'Standbild speichern', (await asyncio.to_thread(get, '/preview', headers))[1])
                    self.assertEqual((await asyncio.to_thread(get, '/preview/frame.png', headers))[1], png)
                    for extra in ({"Host": "invalid.example"}, {"Origin": "https://invalid.example"}):
                        self.assertEqual((await asyncio.to_thread(get, '/preview', headers | extra))[0], 403)
                    service.worker.stop_event.set()
                    self.assertEqual((await asyncio.to_thread(get, '/preview/frame.png', headers))[0], 503)
                    self.assertTrue(service.connected)
                finally:
                    service.worker = None
