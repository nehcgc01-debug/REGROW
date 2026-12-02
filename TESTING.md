# Living Adaptations · Windows v0.4.0

## Willow Weir with the HUD hidden

The Windows test player recorded 285 consecutive frames of the gameplay camera at 25 fps. The overlay and the floating instructions were omitted for this capture. The 11.40-second close-up follows the character using crops of those same frames. [Watch the uninterrupted recording](Docs/willow-weir-v04.webp)

In a separate visual check, an AI reviewer saw four shuffled, unlabelled filmstrips and identified landing, swimming, taking off and climbing in order. A single still of the crouch could also look like preparation for a jump. The preceding airborne frame made the landing clear.

The east perch exposed a missed landing pose when vertical velocity returned to zero before the ground check registered contact. The rig now remembers peak downward speed through the jump. Both perches showed the new planted-foot landing and bent knees in rendered frames.

## Growth and contact

The Windows test driver compared the roots of the rendered organs with independent barycentric samples of the character mesh. Across 1,957 sampled frames on the main route, maximum root separation rounded to 0.0000 world units. The measurements covered both facing directions, changes of costume and ability replacement. During the return climb the newly growing tendril tip travelled toward its contact point. Once extended, the tip stayed at the same wall location as the body rose. In 102 samples of the held glide, the membrane met the wrist within 0.0001 world units. [Four rendered forms](Docs/v04-adaptations.jpg)

## Whole-game verification

The packaged Windows x64 player was extracted into an empty directory and driven with keyboard and mouse from the opening to the meadow. The run missed the first weir jump, swam back to the return vine, crossed both dry perches and continued downstream. It released Clinger for Shell and Gills for Glide. Deliberately missing the final gap restored Shell and Glide at the seed. The retry reached the ending with two sacrifices and one return. Restart reopened the first area with zero equipped traits. [Cropped footage from the shipping window](Docs/v04-windows-weir.webp) · [Ending screen](Docs/v04-ending.jpg)

Five additional Windows runs passed 351 assertions, including water and thorn deaths, equipment restoration, the final glide, the ending and restart. Direct3D 11 covered all four choices on the [ground, keeping Shell](Docs/playtest/v04/ground-keep-shell.txt), [ground, releasing Shell](Docs/playtest/v04/ground-release-shell.txt), [canopy, keeping Shell](Docs/playtest/v04/canopy-keep-shell.txt) and [canopy, releasing Shell](Docs/playtest/v04/canopy-release-shell.txt) routes. [Direct3D 12 ground run](Docs/playtest/v04/d3d12-ground.txt)

The Unity 6000.3.13f1 editor passed 563 smoke checks. The Windows build reported zero build errors and zero build warnings. Rendering was tested on an NVIDIA GeForce RTX 3070 Ti Laptop GPU.

## Earlier release · Willow Weir v0.3.0

Tested on Windows with Unity 6000.3.13f1 and an NVIDIA GeForce RTX 3070 Ti Laptop GPU.

## Water crossing

The release ZIP was extracted into a fresh directory and the player was driven with keyboard and mouse. The run grew Clinger and Gills, climbed the weir, walked off the west platform into the catch pool, returned via the vine, landed both dry jumps and swam downstream. [Window capture at the first jump](Docs/willow-weir.jpg)

In the separate Windows route tests, one run deliberately missed the second jump as well. The pool remained connected under the middle platform, so the player could swim back to the west vine with both abilities intact. On the successful crossing the player landed on the middle perch at x=148.36 and the east bank at x=154.40. The test observed the Gills form again at x=161.00. [Continuous water crossing](Docs/willow-weir.webp)

## Abilities, returns and the ending

In the same keyboard-and-mouse run of the extracted release, the player released Clinger for Shell and then Gills for Glide. The failed final crossing returned the player to the seed with Shell and Glide. The retry crossed the gap with a running jump and held Space. The meadow ending recorded two sacrifices and one return. Clicking Restart restored the opening and zero equipped traits. The final player log recorded no game exceptions. [Six release-window captures](Docs/v03-windows.jpg)

Each instrumented run used the normal movement inputs, colliders, ability-choice buttons and camera. The driver played from spawn, reached the meadow, and restarted with empty slots and reset counters. It triggered water, thorn and final-gap deaths through contact or falling. The saved abilities were restored at x=54, x=274 and x=480. The final running jump took off at x=494.74 and passed the far lip at x=519.56, y=7.17.

| Windows graphics | Thorn route | Released at final seed | Result |
| --- | --- | --- | --- |
| Direct3D 11 | Ground | Gills | [Ending and restart](Docs/playtest/v03/ground-keep-shell.txt) |
| Direct3D 11 | Ground | Shell | [Ending and restart](Docs/playtest/v03/ground-release-shell.txt) |
| Direct3D 11 | Canopy | Clinger | [Ending and restart](Docs/playtest/v03/canopy-keep-shell.txt) |
| Direct3D 11 | Canopy | Shell | [Ending and restart](Docs/playtest/v03/canopy-release-shell.txt) |
| Direct3D 12 | Ground | Gills | [Ending and restart](Docs/playtest/v03/d3d12-ground.txt) |

The five runs passed 334 assertions in total. Each worn material form bound the intended costume texture and shader to the 1,353-vertex character mesh. Actual render captures show the kick, vine reach, running stride, tucked jump and open wings. Independent Unity Editor smoke tests passed 563 checks. The Windows release build reported zero build errors and zero build warnings.

![Character poses captured from a running Windows player](Docs/courier-motion.png)

## Earlier Windows playtest · v0.1.0 and v0.2.0

Unity 6000.3.13f1, Windows x64. The original project was read only. Verification covered the public v0.1.0 player, the v0.2.0 release build, and dedicated Windows QA players for repeatable comparisons.

## Public v0.1.0 executable

The installed player directory matched all 143 files in the published ZIP by SHA-256. An external keyboard/mouse run jumped the two starting pits, grew Clinger, climbed the wall, opened the Gills seed, and deliberately entered the flood before growing Gills. After respawn the player grew Gills and swam the entire flood. Entering the thorns without protection caused a second checkpoint return. At the Shell seed the player released Clinger. At the wind seed the player released Gills. A deliberately failed crossing returned the player to the seed with Shell and Glide. A running jump and held Space crossed the final gap, reached the flowering meadow and displayed the ending. Restart returned to the opening scene.

## Continuous route comparison

[Ending in the original downloadable v0.1.0 EXE](Docs/v01-ending.jpg) · [Ending in the v0.2.0 release candidate before the menu-input fix](Docs/v02-ending.jpg)

Separate Windows QA builds used normal movement and physics through the game's existing input hooks. The driver activated the real node and button handlers from within interaction distance. The entire route ran from spawn without teleporting the character, granting traits, or calling death or ending routines. A fixed game-time step allowed repeatable comparisons. The evidence files include position, velocity, saved checkpoint, equipment and each assertion. [Route logs](Docs/playtest/)

| Choice at Shell | Route | Released at Glide | v0.1.0 | v0.2.0 |
| --- | --- | --- | --- | --- |
| Release Clinger | Ground | Gills | Finished | Finished and restarted |
| Release Clinger | Ground | Shell | Finished | Finished and restarted |
| Release Gills | Three canopy perches | Clinger | Finished | Finished and restarted |
| Release Gills | Three canopy perches | Shell | Finished | Finished and restarted |

Every route included two replacements and three deaths. Water before Gills restored Clinger at x=54. Thorns before Shell restored Clinger + Gills at x=274. A missed final crossing restored the post-sacrifice pair at x=480. Equipped roots matched the restored slots. The final meadow opened every blossom. On restart, the new player had zero traits, deaths and sacrifices.

| Ground route measurement | v0.1.0 | v0.2.0 |
| --- | ---: | ---: |
| Gills acquired to Shell seed | 72.44 game seconds | 50.82 game seconds |
| Shell acquired to Glide seed | 60.84 game seconds | 52.86 game seconds |
| Sustained glide descent | −2.29 units/s | −1.70 units/s |
| Altitude at far ledge (x≈519.5), same late jump | 1.85 | 7.17 |

## Findings and changes

- **First jump.** The first pit previously displayed an instruction to use Glide before the player could learn it. The opening pits now mark the running jump with small arcs. Falling provides a region-appropriate hint.
- **Abilities.** The HUD distinguishes the two learned abilities from the current material form. Touching living bark, water, thorns or wind with the matching adaptation swaps the heroine's costume and portrait. Leaving the material restores the meadow form. The vine above the thorn route takes visual priority while equipped Shell still protects the player.
- **Pacing.** Water and thorns previously required long stretches of identical horizontal input. Swimming and armored movement now gain speed in their materials. The final wind catches a falling player, and holding Space slows descent further.
- **Readability.** Shorter signs, a crop of the character's face and four color-coded costumes make state changes visible during movement. The ending records the player's returns and sacrifices.
- **Jump and menu confirmation.** Repeated jumping during real-window testing exposed a second use of Space as Unity's UI Submit button. A previously focused choice could accept a sacrifice while the player was still pressing jump. The release reserves Space for movement, gives a newly opened menu a predictable selection and uses Enter or a mouse click to confirm.

![Six gameplay captures from the Windows QA route](Docs/journey.jpg)

## Verification and limits

The final distributable Windows executable was also played from the opening to the ending through its actual keyboard and mouse interface. Pressing Space three times at each of the four seed menus left the choice open until a click. The run released Clinger for Shell and Gills for Glide, fell into the final gap, restored Shell + Glide, jumped and held glide on the retry, and reached the flowering ending. Its ending screen recorded two sacrifices and one checkpoint return.

![Actual release player, from opening through the four materials to the ending](Docs/windows-playthrough.jpg)

The final editor smoke test passed 558 checks. The Windows release build finished with zero build errors and zero build warnings. The editor-only Unity Search startup warning was recorded separately from game errors. Independent player tests confirmed all four material sprites rendered and meadow ground restored the base costume. The test machine provided Windows graphics and keyboard/mouse input. First-time player difficulty and other graphics hardware were not measured.

To repeat the editor diagnostics, open the project in Unity 6000.3.13f1 and select **Tools → REGROW → Run Smoke Test** outside Play Mode. For a manual run, play the Windows download, try one choice at each full seed, fall deliberately after acquiring Glide, then complete the last jump and restart from the ending.
