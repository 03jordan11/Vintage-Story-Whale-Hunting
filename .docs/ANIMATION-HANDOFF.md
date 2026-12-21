# Sperm whale animation handoff

The [current sperm whale model](../art/assets/whalehunting/shapes/entity/spermwhale.json) contains all **21 completed animation clips** in its `animations` array. The [art folder](../art/) contains 27 GIF previews, including comparisons and continuous sequences. This handoff covers the assets and their review status. Gameplay design and integration remain open.

## Asset locations

All paths are relative to the project root. The asset domain is `whalehunting`.

| File | Contents |
| --- | --- |
| [art/assets/whalehunting/shapes/entity/spermwhale.json](../art/assets/whalehunting/shapes/entity/spermwhale.json) | Active shape with 46 elements, 21 clips and the `BlowholeLeft` attachment point |
| [art/assets/whalehunting/textures/entity/spermwhale-rough.png](../art/assets/whalehunting/textures/entity/spermwhale-rough.png) | Current texture, referenced as `skin` by the shape |
| [.docs/whale-animation-library.md](whale-animation-library.md) | Detailed motion notes, frame timings, species conventions and earlier integration ideas. Those ideas are provisional. |
| [art/spermwhale-preview.png](../art/spermwhale-preview.png) | Still image of the model |
| [art/review/spermwhale-approved.json](../art/review/spermwhale-approved.json) | Earlier art review snapshot without the animation library |

## Clip index

Each code links to a preview. The frame counts and ending settings come directly from the active shape. `Repeat` loops, `Stop` ends playback and `Hold` retains the last pose.

| Clip | Motion | Frames | Ending |
| --- | --- | ---: | --- |
| [`swim`](../art/spermwhale-swim.gif) | Relaxed swimming | 90 | Repeat |
| [`swimfast`](../art/spermwhale-swim-comparison.gif) | Faster, stronger strokes shown alongside the normal swim | 54 | Repeat |
| [`turnleft`](../art/spermwhale-turnleft.gif) | Left bank and turn | 90 | Stop |
| [`turnright`](../art/spermwhale-turnright.gif) | Right bank and turn | 90 | Stop |
| [`ram`](../art/spermwhale-ram-sweep.gif) | Forward charge with a sideways and upward head sweep | 72 | Stop |
| [`tailswipe`](../art/spermwhale-tailswipe.gif) | Tail strike toward the whale’s left | 84 | Stop |
| [`tailswiperight`](../art/spermwhale-tail-swipes.gif) | Tail strike toward the whale’s right, shown beside the left strike | 84 | Stop |
| [`leap`](../art/spermwhale-leap.gif) | Low forward leap | 99 | Stop |
| [`highleap`](../art/spermwhale-highleap.gif) | High, full-body leap | 117 | Stop |
| [`breach`](../art/spermwhale-breach.gif) | Rolling breach with a flank landing | 144 | Stop |
| [`blow`](../art/spermwhale-blow.gif) | Head lift for a surface breath | 60 | Stop |
| [`dive`](../art/spermwhale-dive.gif) | Headfirst descent with raised flukes | 120 | Hold |
| [`hurt`](../art/spermwhale-hurt.gif) | Brief harpoon impact reaction | 24 | Hold |
| [`death`](../art/spermwhale-death.gif) | Loss of propulsion and roll onto one side | 150 | Hold |
| [`deadfloat`](../art/spermwhale-deadfloat.gif) | Passive rocking on one side | 240 | Repeat |
| [`idle`](../art/spermwhale-idle.gif) | Horizontal rest at the surface | 180 | Repeat |
| [`sleepenter`](../art/spermwhale-sleepenter.gif) | Headfirst dip followed by rotation into vertical sleep | 180 | Hold |
| [`sleep`](../art/spermwhale-sleep.gif) | Head-up underwater drift | 300 | Repeat |
| [`sleepexit`](../art/spermwhale-sleepexit.gif) | Return to horizontal swimming | 120 | Hold |
| [`feed`](../art/spermwhale-feed.gif) | Jaw opening and throat movement during suction feeding | 75 | Stop |
| [`spyhop`](../art/spermwhale-spyhop.gif) | Upright rise, look around and descent | 180 | Stop |

## Combined previews

These GIFs show how the poses flow together. The sequences are visual examples. Travel, water, spray, wakes, boats and prey were simulated for the previews.

- [Swimming, left turn and right turn from above](../art/spermwhale-swim-turns.gif)
- [All three leaps](../art/spermwhale-leaps.gif) and [the two nose-first descents](../art/spermwhale-leap-descent.gif)
- [Swimming, surface breath and flukes-up dive](../art/spermwhale-swim-blow-dive.gif)
- [Harpoon reaction, escape stroke, death roll and floating carcass](../art/spermwhale-hunt-sequence.gif)
- [Surface rest, sleep entry and vertical sleep](../art/spermwhale-rest-to-sleep.gif)

## Review status

All 21 clips played through in the Vintage Story 1.22.7 client animator at 30, 60, 120 and 144 updates per second. The final pass corrected end-pose resets in `hurt`, `death` and `dive`. The two sleep transitions also held their final poses during testing.

The single `BlowholeLeft` attachment sits on the `Blowhole` element under `Head`. It tracked the opening during breathing tests over both swimming and surface rest.

The review covered the saved shape, animator playback and rendered previews. In-world behavior, live effects and gameplay integration have not been tested.
