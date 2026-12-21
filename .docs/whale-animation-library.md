# Whale animation library

Shared animation plan for all whale species. Unchecked clips are proposals. Use the same action names across species and adapt poses to each skeleton.

**Sperm whale status.** All 21 shape clips are complete. The Vintage Story 1.22.7 client animator played all 21 at 30, 60, 120 and 144 updates per second. The GIFs simulate travel, water and effects. Gameplay integration and in-world testing remain separate.

**Confirmed direction.** Keep both boat attacks with a visible windup before each hit. Player damage starts a strong first stroke into a faster loop that lasts while fleeing. Keep all three jump styles for comparison.

## Clip index

Edit the sperm whale column with `[x]` for a completed shape clip or `[ ]` for unfinished work. Track gameplay integration separately. Add a new column for each species.

Frames are counted from zero. Seconds assume 30 frames per second at 1× for planning. No entity playback settings are present here, so confirm effective timing in game before scheduling effects or contact.

| Shape code | Frames | Seconds | Playback | Trigger and main cue | Sperm whale done |
| --- | ---: | ---: | --- | --- | :---: |
| `swim` | 90 | 3.0 | Loop | Ordinary travel. One relaxed stroke cycle. | [x] |
| `swimfast` | 54 | 1.8 | Loop | Player damage starts escape. First strong push by frame 12. | [x] |
| `ram` | 72 | 2.4 | Once | Boat ahead. Sweep the forehead sideways and up through contact at frame 42. | [x] |
| `tailswipe` | 84 | 2.8 | Once | Boat on the whale's left. Flukes reach the hull around frame 48. | [x] |
| `tailswiperight` | 84 | 2.8 | Once | Boat on the whale's right. Same timing, opposite bank and sweep. | [x] |
| `leap` | 99 | 3.3 | Once | Forward arc. Crest at frame 54, nose enters at 64. | [x] |
| `highleap` | 117 | 3.9 | Once | Flukes clear by frame 54, crest at 66, nose enters at 81. | [x] |
| `breach` | 144 | 4.8 | Once | Steep rolling breach. Roll through frame 72, land on the flank around 96. | [x] |
| `blow` | 60 | 2.0 | Once, head overlay | Surface breath. Emit from the exposed blowhole on frames 15–26. | [x] |
| `dive` | 120 | 4.0 | Once, hold | Deep descent from the surface. Flukes peak around frame 78. | [x] |
| `hurt` | 24 | 0.8 | Once, hold | Harpoon impact. Brief flinch, then gather into a power stroke. | [x] |
| `death` | 150 | 5.0 | Once, hold | Lose propulsion, roll onto one side and settle into the carcass pose. | [x] |
| `deadfloat` | 240 | 8.0 | Loop | Float on the same side with passive rocking and loose flippers. | [x] |
| `idle` | 180 | 6.0 | Loop | Rest horizontally at the surface with small balancing movements. | [x] |
| `sleepenter` | 180 | 6.0 | Once, hold | Leave surface rest, dip headfirst and turn upright underwater. | [x] |
| `sleep` | 300 | 10.0 | Loop | Sperm whale hangs underwater, head up and tail down. | [x] |
| `sleepexit` | 120 | 4.0 | Once, hold | Wake, level out and resume horizontal swimming. | [x] |
| `turnleft` | 90 | 3.0 | Once | Bank left, curve through the body and straighten into the next stroke. | [x] |
| `turnright` | 90 | 3.0 | Once | Bank right with the opposite flipper leading. | [x] |
| `feed` | 75 | 2.5 | Once | Sperm whale takes prey with a short jaw opening and suction motion. | [x] |
| `spyhop` | 180 | 6.0 | Once | Rise upright, look above the surface, then slip back underwater. | [x] |

## Playback handoff for VS Developer

The five rows marked **Once, hold** use `onAnimationEnd: Hold` and `onActivityStopped: Stop`. These clips stay on their final pose until explicitly removed. At 1× speed, use the final frame or elapsed duration to switch. Waiting for the clip to deactivate by itself will stall the sequence. Detect cue crossings even if an update skips a frame.

| Clip | Last frame | Next clip | Handoff |
| --- | ---: | --- | --- |
| `hurt` | 23 | `swimfast` | Match frame 0 when fleeing. |
| `death` | 149 | `deadfloat` | Match frame 0 and keep the same flank up. |
| `dive` | 119 | `swim` | Preserve 68° nose-down pitch. Start near swim frame 53 and blend the remaining stroke difference. |
| `sleepenter` | 179 | `sleep` | Match frame 0, upright and submerged. |
| `sleepexit` | 119 | `swim` | Match frame 0, level and submerged. |

At a matched endpoint, remove the held clip and start the next at full influence in the same animation update. Avoid an empty update or two additive full-body poses. Use `Average` for overlapping full-body animations and reserve `Add` for the head-only breath. For interrupted or off-phase transitions, blend toward the target before removing the outgoing clip.

The original `Stop` endings could interpolate toward the first pose between the final key and the next update. The five held clips retained their last poses through fractional frames in the 1.22.7 animator checks. Test real movement, interruption and water crossings in-world.

## Motion notes

### Ordinary swim · `swim`

Keep the artist's [existing swim](../art/spermwhale-swim.gif) as the baseline. The chest stays quiet as a vertical wave travels from the loin through the tail stock. The fluke tips flex last. Preserve the current `Repeat` end and `EaseOut` stop settings. Use the existing stroke direction and head carriage as matching poses for transitions.

### Escape swim · `swimfast`

[Compare both swim speeds](../art/spermwhale-swim-comparison.gif)

- **0–12** — Draw the flippers closer, steady the head and drive the tail through a firm power stroke. Let the flukes trail briefly under load.
- **13–33** — Reverse from the loin first. Keep the chest moving forward smoothly while the stock catches up.
- **34–53** — Complete the return and flow through frame 0 at the same speed and in the same direction. Keep the stronger stroke on every cycle. A startled jerk would repeat on every loop.

Start on player damage when fleeing. Blend in over roughly 6 frames. Further hits can extend the escape without restarting the stroke. When flight ends, match the nearest ordinary stroke phase and ease back over 10–15 frames. Gameplay controls travel speed and escape duration.

### Bow-on attack · `ram`

[Ram with head sweep, side and overhead](../art/spermwhale-ram-sweep.gif)

The sperm whale starts and ends at frame 0 of `swim`. Play `ram` once with `PlayTillEnd` on activity stop and `Stop` at the end. Check for hull contact around frame 42 (1.4 s at 30 fps). The GIF simulates travel against a hull marker and holds the last pose for 0.6 s before replaying. The shape stays in place. Gameplay controls the charge, collision response and turn away.

- **0–23** — Lower the head slightly, draw the flippers in and load the tail. Give the player time to see the whale line up.
- **24–39** — Drive one hard stroke. Angle the chest and forehead to one side, then start turning back across the target. Keep the jaw closed.
- **40–45** — Sweep the forehead sideways and upward through contact. Let the body carry most of the turn while the tail trails behind. Check forward motion on a hit.
- **46–71** — Finish the sweep in a bank, spread the flippers to brake and ease back into the swimming pose. On a miss, carry through the turn without a recoil.

### Broadside attacks · `tailswipe` and `tailswiperight`

[Left and right swipes from above](../art/spermwhale-tail-swipes.gif) · [Left strike from above and from the side](../art/spermwhale-tailswipe.gif)

Use `tailswipe` for the whale's left (+Z) and `tailswiperight` for its right (−Z). Both ends match frame 0 of `swim`. Play once with `PlayTillEnd` on activity stop and `Stop` at the end. The outer fluke reaches the preview boat around frame 48 (1.6 s at 30 fps). Boat movement and the pause before replay are preview only.

- **0–29** — Brace with the flippers, bank and curve the rear body away from the target. The visible bend signals which side is about to sweep.
- **30–44** — Unwind from chest to loin to tail base. Let the stock and flukes lag so the outer edge moves fastest.
- **45–51** — Sweep the flukes across the boat's side near the waterline. Use the bank and body turn to give the normal vertical stroke a sideways reach.
- **52–83** — Carry past the hull, unroll and ease into the next stroke. Keep the slower return harmless.

The right clip already reverses bank and yaw and swaps the flipper roles. Select one clip per attack. No runtime mirroring is needed.

### Breach playback

[Compare all three leaps](../art/spermwhale-leaps.gif) at the same scale and waterline. The shorter clips hold their last frame until the comparison restarts. Individual previews hold for 0.6 s after recovery.

All three clips match frame 0 of `swim` at both ends. Use `PlayTillEnd` on activity stop and `Stop` at the end. The shape supplies pitch through `SwimRoot` and roll through `Chest`. Gameplay supplies forward and vertical travel. Avoid applying the pitch twice. The preview simulates the trajectory and spray. In game, use the actual water crossings for splash effects.

| Clip | Surface exit | Crest | Re-entry |
| --- | ---: | ---: | ---: |
| `leap` | 27 | 54 | 64, nose |
| `highleap` | 36 | 66 | 81, nose |
| `breach` | 36 | 72 | 96, flank |

[Compare the two nose-first descents](../art/spermwhale-leap-descent.gif). For these jumps, use one continuous parabolic path for the body center from surface exit through nose contact. Keep horizontal speed steady and let downward speed increase through impact. The nose crosses the surface while the body center is still above it. Begin braking as the shoulders submerge, around frame 70 for `leap` and 84 for `highleap`.

### Forward jump · `leap`

[Forward leap preview](../art/spermwhale-leap.gif)

- **0–26** — Gather speed just below the surface and pitch upward with a strong final submerged stroke.
- **27–53** — Break the surface nose first. Tuck the flippers and let the tail follow the rising chest. Stop active propulsion as the flukes leave the water.
- **54–63** — Tip the nose down and accelerate toward the surface while the flukes trail high.
- **64–98** — Enter nose first and continue pitching down through frame 72. Open the flippers underwater and level into `swim` or `swimfast`.

### High full-body jump · `highleap`

[High leap preview](../art/spermwhale-highleap.gif)

- **0–35** — Build speed underwater. Use a deeper approach and a steeper final push than the forward jump.
- **36–53** — Lead with the forehead, draw the flippers in and carry the entire tail clear of the water, even on the largest species.
- **54–66** — Show daylight beneath both flukes. Round the body over the crest without rolling sideways.
- **67–80** — Accelerate downward with a steeper nose angle and the flukes trailing high.
- **81–116** — Enter nose first, carry the pitch through frame 90, then spread the flippers and level out underwater.

### Rolling side breach · `breach`

[Rolling breach preview](../art/spermwhale-breach.gif)

- **0–35** — Drive steeply up from depth. Start a slight bank with one shoulder leading.
- **36–59** — Lift the head and chest above the surface. Open the flippers unevenly to show the direction of the roll.
- **60–83** — Carry the roll through the crest at frame 72. Turn the broad flank toward the water while the tail trails low.
- **84–101** — Land on the side around frame 96. Time the broad splash to flank contact. Let the tail follow through.
- **102–143** — Let the body sink briefly, then ease upright beneath the surface and return to ordinary travel.

**Jump comparison.** Preview all three on the same whale from the side and at boat height, using the same camera distance and waterline. Check whether the forward arc, full-body clearance and sideways landing are distinguishable at a glance. Compare the sense of weight and the transition back to swimming before choosing which variants to keep.

### Surface breath · `blow`

[Sperm whale surface breath preview](../art/spermwhale-blow.gif) shows the 60-frame clip over one 90-frame swim cycle, with 15 frames of swimming on either side. Surfacing, water and spray are preview effects. Gameplay integration is pending.

Play once with `Add` over gentle `swim`, `EaseOut` on interruption and `Stop` at the end. Only `Head.rotationZ` changes. Keep the X and Y rotations explicitly zero on every keyframe so the 1.22.7 animator can interpolate the rotation. The lift peaks at −4.35° on frame 18, then returns to zero. Keep the underlying stroke running.

In the Vintage Story 1.22.7 client animator, `blow` started at frame 15 of `swim`. The attachment tracked the opening for all 60 frames and cleared the simulated waterline throughout frames 15–26. Live particles and world water checks remain untested.

- **0–14** — Let the crown settle just above the surface. Keep the jaw closed and the tail cycling gently.
- **15–26** — Release one short exhale from the exposed blowhole. Use a subtle head lift and a strong initial puff that quickly thins.
- **27–59** — Hold the airway clear for the breath, then settle into ordinary swimming or begin `dive`.

#### Blowhole attachment standard for all whales

Use one invisible attachment point per anatomical outlet. Choose the code from the whale's own perspective, regardless of camera angle. Match spelling and capitalization exactly.

| Outlet arrangement | Required attachment codes |
| --- | --- |
| Single, centered | `BlowholeCenter` |
| Single, offset left (sperm whale) | `BlowholeLeft` |
| Single, offset right | `BlowholeRight` |
| Paired | `BlowholeLeft` and `BlowholeRight` |

**VS Artist** places each point at the exposed center of the opening in the shape's `attachmentpoints` array on the element that carries it. Make the point follow the head through every pose. Use each code once and omit unused points. The visible geometry can have a different name.

**VS Animator** reuses `blow` and its emission window across species. Adjust head lift for the rig. The points inherit motion without their own keyframes. Keep spray out of the shape.

**Sperm whale reference.** The single `BlowholeLeft` point sits on `Head → Blowhole` at [0.7, 0.14, 0.375] relative to `Blowhole`, with zero rotation. This places it at the opening's top center, [1.4, 8.34, 6.35] relative to `Head` before animation. Other species supply their own positions.

#### Particle handoff for VS Developer

- Synchronize one breath start per whale. On each client, start the exhale sound and particle burst once when playback crosses frame 15 (0.5 s at 30 fps). Taper emission through frame 26 and stop at frame 27 (0.9 s). Stop early if interrupted or submerged. Let existing mist disperse.
- For each configured outlet, resolve its code with [IAnimator.GetAttachmentPointPose](https://apidocs.vintagestory.at/api/Vintagestory.API.Common.IAnimator.html) on the client. Use the current [attachment pose](https://apidocs.vintagestory.at/api/Vintagestory.API.Common.AttachmentPointAndPose.html) and local point offset, then apply the model-to-world transform once. Sample again while emitting so the spray follows a moving head. Skip missing or submerged outlets. Never fall back to the entity origin.
- Use [SpawnParticles](https://apidocs.vintagestory.at/api/Vintagestory.API.Common.IWorldAccessor.html) with [particle properties](https://apidocs.vintagestory.at/api/Vintagestory.API.Common.IParticlePropertiesProvider.html) for expanding, fading mist and a smaller number of droplets that fall back. Spawn at the moving outlet, then let emitted particles travel independently. Start with the built-in renderer.
- Configure plume direction, height, width and strength by species and outlet. Aim the sperm whale plume up, forward and toward its left (local −X, +Y, +Z). For paired outlets, use one breath cue and one sound for both emitters.

**Acceptance check for each species.** Verify the point count, codes and alignment from above and from the side at rest, at peak lift and during a turn. In game, confirm that each exposed outlet emits at its opening, submerged outlets stay dry, and interrupting the breath stops new particles.

### Flukes-up descent · `dive`

[Sperm whale dive, stern and side views](../art/spermwhale-dive.gif). The GIF uses the 1.22.7 client animator's poses with simulated travel, water and droplets. It holds the last frame for 0.6 s before replaying.

[Watch the continuous swim, breath and dive preview](../art/spermwhale-swim-blow-dive.gif) to check the head lift, the pause at the surface and the first downward stroke together.

Start from frame 0 of `swim` after the breath ends. Hold the last pose until the descending swim takes over. In the preview, both flukes clear the surface around frame 57, peak near frame 78, and slip underwater tips last around frame 103. Use the actual surface crossing for effects.

- **0–29** — From level surface travel, dip the head and let the shoulders follow. The back rounds above the water.
- **30–59** — Steepen the descent. The crest of the back travels aft as the head disappears and the tail stock rises.
- **60–83** — Lift the flukes clear, presenting both lobes at the peak near frame 78. Slow the rotation briefly as water drains. Keep the body descending.
- **84–119** — Draw the flukes down through the surface, tips last. Resume the first underwater stroke aligned with the descent. Avoid snapping back to horizontal.

The clip finishes with 68° of nose-down pitch on `SwimRoot`. During the blend back to `swim`, transfer this pitch to the entity as the clip weight falls. Maintain the descent angle through the handoff and level out later under gameplay control.

For species that seldom show their flukes, keep the same sequence with a lower lift. The distinguishing silhouette is the tail rising after the head has gone under.

## Hunting sequence

[Watch the combined preview](../art/spermwhale-hunt-sequence.gif). A normal swim leads into the impact, one escape stroke, the death roll and two float cycles. The poses come from the 1.22.7 client animator. The preview simulates the rise to the surface and shows the reaction without a projectile.

### Harpoon impact · `hurt`

[Impact preview](../art/spermwhale-hurt.gif). The first pose matches `swim` frame 0 and the held last pose matches `swimfast` frame 0. The individual GIF pauses before and after the reaction for review.

- **0–4** — Start at contact without a windup. Give the near shoulder a short twitch and pull the flipper inward. Keep the heavy forehead moving along its original path.
- **5–12** — Carry a shallow bend through the chest into the loin. Let the tail lag behind and the far flipper open for balance.
- **13–23** — Release the bend and load the first stroke of `swimfast`. Also preview a softer return to `swim`. Keep the flinch out of both repeating strokes.

### Death roll · `death`

[Death roll preview](../art/spermwhale-death.gif). Begin on `swimfast` frame 0. The right shoulder sinks and the left flank rises. The chest rolls to 95° at frame 114 before settling at 90°. Hold until `deadfloat` takes over.

- **0–34** — Let the final stroke run out of strength. The tail falls behind, the flippers relax and the body coasts.
- **35–104** — Let one shoulder sink first. Carry the roll slowly through the chest, then the tail stock and flukes. Keep the body roughly horizontal as it rolls.
- **105–149** — Settle at about 90° of roll with one flank uppermost. Allow one small overshoot, then ease into frame 0 of `deadfloat`. Keep the jaw and flippers loose.

### Floating carcass · `deadfloat`

[Floating carcass preview](../art/spermwhale-deadfloat.gif). Use `Repeat` and `EaseOut`. Frame 0 matches the final `death` pose across all 46 model elements.

- **0–119** — Start on the exact final pose of `death`. Let the exposed flank rock a few degrees with the swell. The lower flipper hangs and the fluke tips trail the body.
- **120–239** — Drift back to the starting angle. Match the speed across the loop seam. Keep the same flank uppermost throughout.

Preview the death roll followed by two float cycles. Watch for an upright reset, a renewed tail beat or a breathing motion. All three would make the carcass appear alive.

## Rest and sleep

[Surface rest to vertical sleep](../art/spermwhale-rest-to-sleep.gif) shows one six-second rest cycle, a six-second transition and one ten-second sleep cycle. The model stores both transitions separately from the two repeating loops. The previews supply changes in depth.

### Surface rest · `idle`

[Surface rest preview](../art/spermwhale-idle.gif). The 1.22.7 client animator also played `blow` over `idle` starting at frame 15. The attachment cleared the simulated surface throughout the exhale.

- **0–59** — Float belly down with the back just breaking the surface. Hold the head level and relax the tail stock.
- **60–119** — Make one small flipper correction and let the opposite shoulder settle a moment later. Keep the flukes nearly still.
- **120–179** — Ease back to the level pose. Match the loop seam and preview `blow` over the resting posture once.

### Sleep entry · `sleepenter`

[Sleep entry preview](../art/spermwhale-sleepenter.gif). Begin on `idle` frame 0. Dip headfirst to 33° at frame 54, level near frame 90 and let the tail follow the rising head. Settle at 87° head up by frame 179. Switch to `sleep` without resetting the body.

### Vertical sleep · `sleep`

[Vertical sleep preview](../art/spermwhale-sleep.gif). The sperm whale drifts between 82.7° and 87° nose up. Its flippers stay close to its sides. The full head remains below the preview waterline for all 300 frames.

- **0–99** — Start already suspended just below the surface. For the sperm whale, hold the head up at roughly 80–90° above horizontal, with the flukes hanging below.
- **100–199** — Drift a few degrees off vertical. Let the flippers hang close to the sides and the tail follow slowly, without a propulsive stroke.
- **200–299** — Return gently to the opening angle. Keep the entire head submerged throughout the loop.

Choose the resting posture separately for each future species.

### Sleep exit · `sleepexit`

[Sleep exit preview](../art/spermwhale-sleepexit.gif). Begin on `sleep` frame 0. Open the flippers, lead with the head and let the stock lag as the body levels. Resume the tail stroke around frame 82 and hold the opening pose of `swim` at frame 119. Keep the head submerged.

## Turning

### Swimming turns · `turnleft` and `turnright`

[Left turn](../art/spermwhale-turnleft.gif) · [Right turn](../art/spermwhale-turnright.gif) · [Continuous overhead sequence](../art/spermwhale-swim-turns.gif)

The individual views hold the heading fixed to show the bank and body bend. Each clip preserves the 90-frame vertical `swim` stroke, including the transition from frame 89 to frame 0. Play once with `EaseOut` and `Stop`.

The overhead comparison uses one swim cycle, one left turn, one right turn and half a swim cycle. The preview simulates travel, wake and a 75° heading change each way. The two saved clips contain the body movements only.

- **0–19** — Begin on a familiar `swim` pose. Lower the inside shoulder slightly and angle the flippers to start the bank.
- **20–59** — Lead with the chest and let the loin, tail base and stock follow in sequence. Keep a vertical tail beat under the turn. Show the strongest curve around frame 45.
- **60–89** — Unroll the shoulders first, then straighten the tail into the next swimming stroke.

Use the whale's own left and right. Reverse bank, lateral bend and paired flipper roles while preserving the vertical stroke. Compare both turns overhead and from the side. Keep the sweep gentle enough to distinguish it from `tailswipe`.

## Feeding and observation

Both clips start and finish on the opening pose of `swim`. Each uses `PlayTillEnd` on activity stop and `Stop` at the end. The previews hold the final pose for 0.6 seconds before replaying.

### Feeding · `feed`

[Feeding from the side and below](../art/spermwhale-feed.gif). The lower jaw opens widest at frame 33. The throat expands through frame 36 and settles as the jaw closes. The squid is a preview prop.

- **0–19** — Align the head with the prey and steady the body with the flippers. Let the last approach stroke taper off.
- **20–34** — For the sperm whale, lower `Jaw` briefly and give the head a small forward pulse. Suggest suction with a subtle movement under the jaw if the existing `Throat` element permits it.
- **35–49** — Close the jaw and let the throat settle. Check the chin and upper lip for intersections.
- **50–74** — Relax the flippers and resume the swimming posture. Review the capture from the side and below.

Keep the shared `feed` code. Adapt the capture motion to each species' feeding anatomy.

### Spyhopping · `spyhop`

[Spyhopping with a boat-height view](../art/spermwhale-spyhop.gif). Both eyes clear the simulated waterline from frame 57 through frame 126. The flukes stay submerged throughout. The shape supplies the pitch and small turn while the preview supplies the rise and descent.

- **0–59** — Approach slowly from below, nose up. Use a gentle submerged tail stroke and spread the flippers to steady the rise.
- **60–119** — Lift the head until the eyes clear the water. Keep the tail submerged and turn slightly as if looking around. Use a boat-height view to check eye clearance on the sperm whale’s long head.
- **120–179** — Sink tail first, ease back toward horizontal and match the next swim stroke. Keep the surface disturbance small.

The defining pose is a sustained look above the surface. In `sleep` the head stays submerged, while `breach` carries momentum into a landing. See [Whale and Dolphin Conservation’s description of spyhopping](https://uk.whales.org/2022/10/21/what-are-whales-doing/).

## Applying the library to another species

Map motion by function. The [sperm whale shape](../art/assets/whalehunting/shapes/entity/spermwhale.json) provides these examples.

| Function | Reference elements | Adaptation |
| --- | --- | --- |
| Body attitude | `Origin → SwimRoot → Chest` | Keep world travel in gameplay. Use local pitch and bank only for movement the entity does not already supply. |
| Head and breath | `Chest → Head → Blowhole`, with `Jaw` under `Head` | Follow the [blowhole attachment standard](#blowhole-attachment-standard-for-all-whales). The sperm whale uses `BlowholeLeft`. |
| Stroke | `Chest → Loin → TailBase → TailStock → Flukes` | Spread the bend over available joints. Shorter chains need fewer delays. Check the combined bend at the tip. |
| Fluke tips | `LeftFlex`, `RightFlex` under `Flukes` | Add light trailing flex where available. Keep a rigid fluke pair together otherwise. |
| Steering | `LeftShoulder`, `RightShoulder` under `Chest` | Use paired flippers for braking and asymmetric poses for banking. Check both sides. |

The reference faces local −X. Its swim uses local Z rotation for the main vertical tail stroke and X for body roll. Check axes and pivots on each new model. Adjust stroke range and duration to body mass, then scale cue times by the same fraction of the clip. For example, ram contact at 42 of 72 frames falls about 58% through any species variant.

## Playback and review

- Run one locomotion loop at a time. Allow a surface breath over gentle swimming. Give attacks, leaps and dives full-body control until recovery. Finish the breath before submerging.
- Gameplay owns the trajectory, waterline checks, contact detection, damage, sound and particles. Treat attack windows as chances to register one confirmed hull hit per action. A missed sweep or ram deals no damage.
- Check a side view for stroke continuity and water crossings, a top view for attack reach, and a boat-height view for warning poses. Test loop seams, both swipe directions, misses and transitions back to travel.
- Confirm playback speed and blending with the final entity settings. Check plume and splash timing against actual water crossings at each species' scale.

## Visual references

The [University of St Andrews account of sperm whale rest](https://news.st-andrews.ac.uk/archive/drifting-off-to-sleep/) informs the vertical sleep pose. [Comparative research on whale jaws](https://onlinelibrary.wiley.com/doi/10.1111/joa.70008) informs the sperm whale's suction-feeding motion. The proposed timings and degree of movement are animation choices.

[Segre et al., eLife, Figure 4D](https://pmc.ncbi.nlm.nih.gov/articles/PMC7065846/#fig4) shows a tagged sperm whale accelerating toward the surface. The [figures and video](https://elifesciences.org/articles/51760/figures) illustrate variation in ascent, emergence and roll across species. The three game clips use original timing and poses.

NOAA's [sperm whale identification illustration](https://www.fisheries.noaa.gov/s3/2024-04/nmfs-gear-guide-march-2024.pdf#page=77) shows the angled blow and raised flukes. Use the [group dive footage](https://videos.fisheries.noaa.gov/detail/video/6398002891112/sperm-whale-group-dive) for the surface sequence and the [porpoising dolphin photograph](https://www.fisheries.noaa.gov/science-blog/whales-dolphins-and-beautiful-skies-oh-my) for the forward leap silhouette. Attack choreography and all proposed cue timings are gameplay design choices.
