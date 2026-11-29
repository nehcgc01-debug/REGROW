# REGROW polish verification — 1 October 2026

Project: `D:\regrowth11`. Target: Unity **6000.3.13f1 (8c4f11e4fb20)**.

## This pass

- Each adaptation owns one visual subtree. Equipped traits determine visibility immediately on changes and on every visual update, including during pause. Old serialized art is disabled; stale public root references are repaired.
- The existing regrowth callbacks shrink/fade the sacrifice before removal and grow the replacement. Restores, teleports and player reactivation settle the presentation without constructing additional trait objects.
- Only the body child is enlarged by 22%, with a small vertical correction. The player root, capsule size, Rigidbody2D and movement code are unchanged.
- Procedural gradients, silhouettes, roots, mushrooms, floating leaves, bubbles and soft lights decorate the existing regions. Ending flowers reveal through the existing meadow regrowth coroutine.
- Rounded panels, leaf ornaments, trait icons and softer invitation/choice text use the existing Unity UI components.
- One optional Clinger detour covers x=332.8–354 in the thorn region. Hold Space on the green vine, then jump between the three thin canopy perches. Shell is still needed to reach this area; the existing ground route stays open beneath it.
- Bloom-like lighting uses translucent sprite glows and palette layers. No render pipeline, postprocessing package or project setting was added. The regrowth vignette is a brief, very faint mint light at the screen edges.

## Verification

- Runtime C# compilation (22 sources): passed with Unity 6000.3.13f1's Roslyn compiler, its Unity/.NET Standard references and the project's installed uGUI assembly; no warnings or errors.
- Editor and diagnostic C# compilation (25 sources): passed with the same toolchain; no warnings or errors.
- Source hashes checked to confirm ProjectSettings, Packages, scene, player controller, TraitManager, GameManager, GameBootstrap and checkpoint/hazard/water/ending gameplay scripts remain unchanged.
- Temporary compiler response files and output stayed under D:\regrowth11 and were removed after verification. Library/Bee artifacts were not repaired or generated manually.
- Unity import, Play Mode, rendered appearance, route execution, restart and a player build were **not tested during this pass**. Compilation is not an engine playthrough or a visual acceptance test.

## Local Play Mode checklist

Open D:\regrowth11 in Unity **6000.3.13f1**, open Assets/Scenes/Game.unity, and press Play directly. The scene assembles its existing world through GameBootstrap; no bake or rebuild is needed.

1. Grow Clinger, climb the first wall, then grow Gills. Confirm roots and aquatic frills are both visible, with clear eyes/sprout and no altered collision behavior.
2. At Shell, release Clinger. Watch its roots shrink/fade and disappear, then watch amber plates grow. Reopen the same node several times: no extra art or replacement option for an already equipped trait should appear.
3. Die after a sacrifice; check the checkpoint restores exactly the saved two adaptations. Pause/resume during movement and restart from pause and ending: a new game starts without adaptations or leftover particles.
4. Complete the ordinary route: Clinger → wall → Gills → flood → Shell → thorn path → Glide → final gap → flowering meadow. At Glide, either older trait may be released once the thorns and water are behind you.
5. On another run, release Gills at Shell and retain Clinger. At x≈333, hold Space on the green vine to climb; jump between the three perches and return to the Shell path. Check that Shell without Clinger can still walk underneath freely.
6. Check prompts, icons, modal choices and the ending at 1280×720 and 1920×1080. Check underwater text readability, gentle effects, frame rate and flower regrowth. Confirm the Console has no errors.

## Optional automated engine smoke test (not executed here)

Outside Play Mode choose **Tools → REGROW → Run Smoke Test**. This opens the supplied scene and runs the existing editor-only diagnostic. It now also checks:

- Sacrifice shrink, replacement growth, repeated transitions and bounded trait art count.
- Independent trait roots, stale-reference recovery, interrupted restore, reactivation and removal.
- Unchanged capsule size and player root scale.
- Reused node behavior and actual checkpoint restoration after sacrifice.
- Clinger reaching the canopy height, a perch supporting the player and the clear Shell route underneath.

The earlier movement, climbing, water, thorn, glide, final-gap and ending checks remain. A failure logs REGROW TEST FAILED; completion logs REGROW SMOKE TEST. The diagnostic teleports between representative situations and leaves the game at the ending. Restart afterward; also do the manual full-route pass above.
