import unittest
from types import SimpleNamespace

from pose_quality import PoseQuality
from pose_server import PlaybackWorker


class PoseQualityTest(unittest.TestCase):
    def setUp(self):
        self.quality = PoseQuality()
        self.image = [SimpleNamespace(x=.5, y=.5) for _ in range(33)]
        self.quality.screen(PlaybackWorker.pose(), self.image, 0)

    def test_exit_and_degenerate_torso(self):
        for i in (11, 12, 23):
            self.image[i].x = 1.2
        self.assertFalse(self.quality.screen(PlaybackWorker.pose(), self.image, 33))
        for p in self.image:
            p.x = .5
        pose = PlaybackWorker.pose()
        pose[12] = pose[11].copy()
        self.assertFalse(self.quality.screen(pose, self.image, 66))

    def test_stretched_wrist_local_only(self):
        pose = PlaybackWorker.pose()
        pose[16]["x"] += .8
        screened = self.quality.screen(pose, self.image, 33)
        self.assertEqual(screened[16]["visibility"], 0)
        self.assertTrue(all(screened[i]["visibility"] for i in (11, 12, 15, 23, 24, 27, 28)))
        self.assertTrue(self.quality.screen(PlaybackWorker.pose(), self.image, 66)[16]["visibility"])

    def test_fast_coherent_arm_and_hidden_toe(self):
        self.image[32].x = -.1
        screened = self.quality.screen(PlaybackWorker.pose(right=True), self.image, 33)
        self.assertTrue(screened[16]["visibility"])
        self.assertTrue(screened[28]["visibility"])
        self.assertFalse(screened[32]["visibility"])

    def test_low_confidence_torso(self):
        pose = PlaybackWorker.pose()
        for i in (11,24):
            pose[i]["presence"] = .1
        self.assertFalse(self.quality.screen(pose, self.image, 33))

    def test_hidden_hip_does_not_invalidate_visible_limbs(self):
        pose = PlaybackWorker.pose()
        pose[23].update(visibility=.1, x=5.)
        points, regions = self.quality.screen_with_regions(pose, self.image, 33)
        self.assertEqual(len(points), 33)
        self.assertEqual(regions, dict(torso=False, head=True, leftArm=True,
                                       rightArm=True, leftLeg=False, rightLeg=True))

    def test_departure_packets_drop_hands_and_allow_return(self):
        worker = PlaybackWorker(0)
        for frame in range(5):
            for i in (11, 12, 23, 24):
                self.image[i].x = .84 + frame*.06
            timestamp = 33*frame
            screened = self.quality.screen(PlaybackWorker.pose(), self.image, timestamp)
            worker.publish_pose(screened, timestamp, [worker.hand("right")])
            packet = worker.latest()
            self.assertEqual(packet["valid"], frame < 3)
            if frame >= 3:
                self.assertEqual((packet["landmarks"], packet["hands"]), ([], []))
        for p in self.image:
            p.x = .5
        self.assertTrue(self.quality.screen(PlaybackWorker.pose(right=True), self.image, 400))

    def test_single_wrist_flip_needs_confirmation(self):
        def flipped(t):
            pose = PlaybackWorker.pose()
            pose[16]["y"] = 2*pose[14]["y"] - pose[16]["y"]
            return self.quality.screen(pose,self.image,t)[16]["visibility"]
        self.assertFalse(flipped(33))
        self.assertTrue(flipped(66))


if __name__ == "__main__":
    unittest.main()
