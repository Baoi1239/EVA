"""Regression checks for anatomical side assignment in the webcam service."""
import unittest
from itertools import product
from random import Random
from types import SimpleNamespace as Record

from pose_server import HandMatcher, PlaybackWorker


class HandMatcherTest(unittest.TestCase):
    def test_sparse_assignment_matches_exhaustive_reference(self):
        rng = Random(42)
        for size in range(9):
            for _ in range(8):
                costs = {(i, side): rng.choice((.02, .02, .031, .09, .2, float("inf")))
                         for i in range(size) for side in ("left", "right")}
                ranked = []
                for assignment in product((None, "left", "right"), repeat=size):
                    if assignment.count("left") > 1 or assignment.count("right") > 1:
                        continue
                    score = sum(costs[i, s] if s else .19 for i, s in enumerate(assignment))
                    ranked.append((score, assignment))
                best, choice = min(ranked, key=lambda row: row[0])
                expected = [side if all(a[i] == side for score, a in ranked if score - best < .018)
                            else None for i, side in enumerate(choice)]
                self.assertEqual(HandMatcher.assign(costs, size), expected)

    def setUp(self):
        self.matcher = HandMatcher()
        self.fist = PlaybackWorker.hand("left", (2, 2, 2, 2, 2))["landmarks"]
        self.open = PlaybackWorker.hand("right")["landmarks"]

    def sample(self, time, left_x, right_x, *, wrists=None, quality=(1, 1),
               reversed_order=False, label_score=1):
        wrists = wrists or (left_x, right_x)
        pose = [None] * 33
        for index, x, confidence in zip((15, 16), wrists, quality):
            pose[index] = Record(x=x, y=.4, visibility=confidence, presence=confidence)
        observations = [(left_x, self.fist, "Right"), (right_x, self.open, "Left")]
        if reversed_order:
            observations.reverse()
        result = Record(hand_landmarks=[], hand_world_landmarks=[], handedness=[])
        for x, shape, label in observations:
            result.hand_landmarks.append([Record(x=x, y=.4)] * 21)
            result.hand_world_landmarks.append([Record(**p) for p in shape])
            result.handedness.append([Record(category_name=label, score=label_score)])
        hands = self.matcher.match([pose], result, time)
        return {h["side"]: h["landmarks"] for h in hands}

    def expect_correct(self, *args, **kwargs):
        self.assertEqual(self.sample(*args, **kwargs), {"left": self.fist, "right": self.open})

    def test_crossing_with_shuffled_detections_and_noisy_wrists(self):
        self.expect_correct(0, .40, .60)
        self.expect_correct(33, .46, .54)
        for frame in range(2, 20):
            self.expect_correct(33*frame, .50, .50, wrists=(.51,.49),
                                reversed_order=bool(frame%2))
        self.expect_correct(660, .54, .46, reversed_order=True)
        self.expect_correct(693, .62, .38)

    def test_shape_supports_brief_occlusion_then_history_expires(self):
        self.expect_correct(0, .44, .56)
        self.expect_correct(33, .50, .50, quality=(.1,.1), label_score=.4, reversed_order=True)
        self.assertFalse(self.sample(400, .50, .50, quality=(.1,.1)))
        self.expect_correct(433, .60, .40)

    def test_no_guess_for_ambiguous_start(self):
        self.assertFalse(self.sample(0, .50, .50))
        self.assertFalse(self.sample(33, .40, .60, quality=(.1,.1)))


if __name__ == "__main__":
    unittest.main()
