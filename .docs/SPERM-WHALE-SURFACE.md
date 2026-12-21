# Sperm whale surfacing behaviour

**Status** — Design for future implementation. The timings and probabilities below are starting values for playtesting.

Surface is a brief interruption to the whale’s activity. A whale following a boat can come up for air, linger alongside it, then continue following the same boat. A travelling whale might barely break stride.

This spec revises the ordinary Surface exit in the [state machine design](SPERM-WHALE-STATE-MACHINE.md). After breathing, the whale can resume a valid interrupted activity. Cruise remains the fallback. The four behaviours below are variations within Surface.

## One visit to the surface

1. **Remember the activity.** When the whale needs air or chooses to surface for rest, save the previous state and its relevant context before leaving it.
2. **Choose a behaviour once.** Use the previous activity to select a row in the table below. Keep that choice throughout the visit.
3. **Ascend.** Swim towards the waterline, adjusting speed and pitch for the selected behaviour.
4. **Breathe.** Play the chosen sequence. A breath succeeds only when the blowhole reaches air. If the attempt fails, remain in Surface, reposition and retry without replacing the saved activity.
5. **Leave the surface.** Once the sequence has finished with a successful breath, enter Rest directly if rest was chosen. Otherwise submerge, check whether the saved activity is still valid and resume it or fall back to Cruise. Clear the saved context after the handoff.

## What the player sees

Time at the surface begins when the whale breaks the waterline. It excludes the underwater approach and return to swimming depth. A timer alone cannot complete a breath.

| Behaviour | Time at surface | Sequence |
| --- | --- | --- |
| Quick Breath | 3–5 seconds | Keep moving forward, lift the head just enough to blow and inhale, then slip back under. The tail usually stays submerged. |
| Lingering Breath | 8–15 seconds | Slow down, blow and inhale, then float horizontally. Drift or turn gently to survey the surroundings before descending. |
| Spyhop | 10–18 seconds | Slow near a point of interest, rise upright and look around. Blow while the blowhole is exposed, then settle vertically back into the water. |
| Recovery Breathing | 20–45 seconds | Surface, blow and remain horizontal. Take several spaced breaths with quiet drifting between them, then make a deliberate dive. |

## Behaviour selection

Roll once per visit. Each row totals 100%. The general mix applies when the previous activity has no specific row.

| Previous activity | Quick Breath | Lingering Breath | Spyhop | Recovery Breathing |
| --- | ---: | ---: | ---: | ---: |
| General mix | 55% | 25% | 5% | 15% |
| Cruise | 60% | 25% | 5% | 10% |
| Observe | 30% | 40% | 25% | 5% |
| Forage | 35% | 10% | 0% | 55% |
| Waking from Sleep | 20% | 40% | 5% | 35% |

Use these weights as written. There are no additional selection rules for oxygen level, stamina, player proximity, depth or recent spyhops. Breathing during Flee and Defend is deferred until escape behaviour is designed. This spec assigns neither a forced breath style nor a probability row to combat.

## Resuming an activity

| Activity | What to remember and how to return |
| --- | --- |
| Cruise | Remember the general heading and resume travel along it. |
| Observe | Preserve the player ID, remaining interest time and encounter history. Pause the interest timer during Surface. Resume with the remaining time if the same player is still eligible, within the existing lost range and the water is suitable. Otherwise return to Cruise. |
| Forage | Remember the prey and resume pursuit if it is still available. Otherwise return to Cruise. |
| Rest | A whale already resting can breathe in place. A whale that surfaced to rest stays horizontal after breathing and enters Rest without an intervening dive. |
| Sleep | If sleep was interrupted for air, return to sleep if the whale is still tired and has room to hang upright. Otherwise return to Cruise. |

Resuming Observe continues the existing encounter. It does not roll curiosity again, grant a fresh observation duration or switch to a different visitor. For example, a whale with 40 seconds of interest remaining before a 12-second surface visit returns with 40 seconds remaining.

## Animation and effects

Use the [existing animation library](ANIMATION-HANDOFF.md). The sequences describe intended playback. In-world movement, breath detection, spray and sound still need integration.

| Behaviour | Suggested clips |
| --- | --- |
| Quick Breath | `swim` → `blow` → `swim` |
| Lingering Breath | `swim` → `blow` → `idle` → `swim` or `dive` |
| Spyhop | `swim` → `spyhop` → `swim`. Time the breath within the upright portion of the clip. |
| Recovery Breathing | `swim` → `blow` → alternate `idle` and `blow` → `dive` |

Use the model’s `BlowholeLeft` attachment as the reference for the visible spray and exhalation sound. Synchronize each blow with the exposed opening. The whale’s body can remain underwater. Only a successful breath replenishes [oxygen](SPERM-WHALE-PROPERTIES.md).

Vary the departure to suit the movement. A shallow return continues forward with a gentle downward pitch. A deeper return uses the flukes-up `dive`. The `spyhop` clip already includes a descent, so let it finish without adding a second dive. Rapid escape descents belong with future Flee work.

## Playtest checks

- Watch a cruising whale take a quick breath. It should keep its general heading and slip under without a full tail lift.
- Interrupt Observe for a breath. Verify the same visitor and remaining interest time survive the visit. Repeat with the visitor leaving range and verify the whale returns to Cruise.
- Watch a spyhop from a boat. The blow should occur above water during the upright pose, followed by one descent.
- Watch recovery breathing. Several distinct blows should occur during one visit, with quiet intervals between them.
- Keep the blowhole submerged during an attempted breath. Verify no spray or oxygen gain, then allow a retry and check the original activity is still remembered.
- Surface for rest. Verify the whale remains at the waterline after breathing.

Exact oxygen consumption, oxygen gained per breath, recovery breath spacing and stamina recovery amounts remain open for tuning with the physiology system.
