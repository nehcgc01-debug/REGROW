# Windows playtest — 2 December 2026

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
