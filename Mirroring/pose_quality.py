"""Screen camera estimates before they reach the avatar. Distances below are metres."""
import math


class PoseQuality:
    def __init__(self):
        self.lengths = {}
        self.last_segments = {}
        self.pending = {}
        self.torso_lengths = None
        self.last_torso_ms = None

    def screen(self, world, image, timestamp):
        return self.screen_with_regions(world, image, timestamp)[0]

    def screen_with_regions(self, world, image, timestamp):
        regions = dict(torso=False, head=False, leftArm=False, rightArm=False, leftLeg=False, rightLeg=False)
        if len(world) != 33 or len(image) != 33 or not all(
                math.isfinite(v) for p in world for v in p.values()):
            return [], regions

        xyz = [(p["x"], p["y"], p["z"]) for p in world]
        for idx, (p, projected) in enumerate(zip(world, image)):
            # Lower-body landmarks near the bottom edge often extrapolate extreme Z-depths.
            margin = .015 if idx >= 25 else 0.0
            if not (margin <= projected.x <= 1.0 - margin and margin <= projected.y <= 1.0 - margin):
                p["visibility"] = 0.
            for field in ("visibility", "presence"):
                confidence = getattr(projected, field, None)
                if confidence is not None:
                    p[field] = min(p[field], confidence) if math.isfinite(confidence) else 0.

        def visible(i):
            return min(world[i]["visibility"], world[i]["presence"]) >= .5

        def hide(*indices):
            for idx in indices:
                world[idx]["visibility"] = 0.

        anchors = (11, 12, 23, 24)
        if sum(visible(i) for i in anchors) < 3:
            return [], regions

        if self.last_torso_ms is not None and timestamp - self.last_torso_ms > 2000:
            self.torso_lengths = None
            self.lengths.clear()
            self.last_segments.clear()
            self.pending.clear()

        # A hidden anchor cannot be used to judge the other three or update baselines.
        if all(visible(i) for i in anchors):
            shoulder = math.dist(xyz[11], xyz[12])
            hip = math.dist(xyz[23], xyz[24])
            across = tuple(a - b for a, b in zip(xyz[11], xyz[12]))
            up = tuple((xyz[11][k] + xyz[12][k] - xyz[23][k] - xyz[24][k]) * .5 for k in range(3))
            height = math.hypot(*up)
            if not (.09 < shoulder < .85 and .07 < hip < .75 and .12 < height < 1.
                    and abs(sum(a * b for a, b in zip(across, up))) < .92 * shoulder * height):
                return [], regions
            dimensions = (shoulder, hip, height)
            if self.torso_lengths and any(not .65 * ref <= value <= 1.5 * ref
                                          for ref, value in zip(self.torso_lengths, dimensions)):
                return [], regions
            self.last_torso_ms = timestamp
            self.torso_lengths = tuple(.97 * a + .03 * b for a, b in zip(self.torso_lengths or dimensions, dimensions))
            regions["torso"] = True

        regions["head"] = visible(0) and visible(7) and visible(8)

        # Bilateral leg symmetry check before accepting individual leg chains.
        leg_lengths = {}
        for hip_idx, knee_idx, ankle_idx in ((23, 25, 27), (24, 26, 28)):
            if all(visible(i) for i in (hip_idx, knee_idx, ankle_idx)):
                leg_lengths[hip_idx] = (
                    math.dist(xyz[hip_idx], xyz[knee_idx]),
                    math.dist(xyz[knee_idx], xyz[ankle_idx]),
                )
        if all(i in leg_lengths and i in self.lengths for i in (23, 24)):
            l_tot = sum(leg_lengths[23])
            r_tot = sum(leg_lengths[24])
            if min(l_tot, r_tot) < .78 * max(l_tot, r_tot):
                # Reject the leg that deviates further from its historical baseline.
                l_base = sum(self.lengths.get(23, leg_lengths[23]))
                r_base = sum(self.lengths.get(24, leg_lengths[24]))
                bad_hip = 23 if abs(l_tot - l_base) > abs(r_tot - r_base) else 24
                hide(bad_hip + 2, bad_hip + 4, bad_hip + 6, bad_hip + 8)

        limb_specs = (
            ("leftArm", 11, 13, 15, False),
            ("rightArm", 12, 14, 16, False),
            ("leftLeg", 23, 25, 27, True),
            ("rightLeg", 24, 26, 28, True),
        )
        for region_name, root, joint, tip, is_leg in limb_specs:
            if not all(visible(i) for i in (root, joint, tip)):
                if is_leg:
                    hide(tip + 2, tip + 4)
                continue

            lengths = (math.dist(xyz[root], xyz[joint]), math.dist(xyz[joint], xyz[tip]))
            baseline = self.lengths.get(root, lengths)
            sane = all(.065 < length < .85 and .60 * ref <= length <= 1.55 * ref
                       for length, ref in zip(lengths, baseline))

            local_tip = tuple(a - b for a, b in zip(xyz[tip], xyz[root]))
            local_joint = tuple(a - b for a, b in zip(xyz[joint], xyz[root]))
            old = self.last_segments.get(root)

            if sane and old and 0 < timestamp - old[0] <= 120:
                tip_jump = math.dist(local_tip, old[1]) > max(.20, .95 * baseline[1])
                joint_stationary = math.dist(local_joint, old[2]) < .045

                # Case A: Distal endpoint (wrist/ankle) jumps while mid-joint stays still.
                # Case B (legs): Foot/ankle stays planted while knee snaps in Z-depth.
                tip_stationary = math.dist(local_tip, old[1]) < .045
                knee_snap = is_leg and math.dist(local_joint, old[2]) > .10

                if (tip_jump and joint_stationary) or (knee_snap and tip_stationary):
                    prior = self.pending.get(root)
                    sane = (
                        prior is not None
                        and math.dist(prior[0], local_tip) < .10
                        and math.dist(prior[1], local_joint) < .08
                    )
                    self.pending[root] = (local_tip, local_joint)

            if not sane:
                hide(joint, tip)
                if is_leg:
                    hide(tip + 2, tip + 4)
                continue

            self.pending.pop(root, None)
            self.last_segments[root] = (timestamp, local_tip, local_joint)
            self.lengths[root] = tuple(.97 * a + .03 * b for a, b in zip(baseline, lengths))
            regions[region_name] = True

            # Validate foot landmarks (heel + toe) relative to the verified ankle.
            if is_leg:
                heel, toe = tip + 2, tip + 4
                if visible(heel) and visible(toe):
                    foot_len = math.dist(xyz[heel], xyz[toe])
                    heel_dist = math.dist(xyz[tip], xyz[heel])
                    if not (.04 < foot_len < .40 and heel_dist < .22):
                        hide(heel, toe)
                else:
                    hide(heel, toe)

        return world, regions
