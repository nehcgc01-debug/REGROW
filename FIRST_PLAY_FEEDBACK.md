# REGROW | First-play feedback

An isolated source iteration from the v0.1.0 baseline. The Windows download attached to the original release is unchanged.

**Question:** Can a player predict what the next obstacle demands before dying, and understand what is lost when regrowing a trait?

| Where | What changed | What to look for in a blind playtest |
| --- | --- | --- |
| Opening | The bottom placard starts with movement and jump only, then changes to the action that matters near the current obstacle. | The player uses the first two gaps to learn jumping, without having to read the later actions. |
| Living wall, flood, thorns, cliff | The adaptation glyph seen at the flower appears again at the next obstacle, paired with a short text label on a dark plate. The original landscape and obstacle geometry stay in place. | The player sees the matching cue before contact and can tell which adaptation to use even with the colors hidden. |
| Regrowth flower | The prompt distinguishes a free slot, a full body and a trait already equipped. The modal says when nothing will be lost, and names both possible sacrifices with 1/2 shortcuts. An invalid choice leaves the modal and body untouched. | At Shell, the player accurately predicts what their choice removes and can cancel without growing a trait. Neither sacrifice is forced. |
| Runtime HUD | Status is separated from instructions; feedback has its own dark surface. Header and footer use edge anchoring and a fit-inside scale policy. | At 16:9 and 4:3, compare legibility, overlaps and whether the controls remain visible. |

## Design references

- COMP5415 Week 5: emphasis by position and value contrast. Interaction affordances use dark/light separation rather than expecting a bright accent alone to carry meaning.
- COMP5415 Week 6: alignment, proximity, repetition and contrast. Put the cue beside the relevant obstacle, repeat its glyph, and group HUD feedback separately from input instructions. No course slides or figures are included.
- [Stormveil Castle breakdown (upper part)](https://www.bilibili.com/video/BV1kQM961EBP/) and [Cathedral of the Deep breakdown (part 2)](https://www.bilibili.com/video/BV1tAcWzaEtV/): use the previously reviewed route annotations and graybox route cues as design inspiration. Translate those to nearby landmarks that answer “where next?” without giving a complete route or copying assets. The videos were not exhaustively reviewed.

No changes to physics, colliders, trait capacity, checkpoints, level geometry or the end condition. This is a first-play experiment, not proof of better onboarding or a new playable release.

## Checks

- Compiled runtime sources and, separately, the editor-only smoke diagnostic against managed assemblies from the v0.1.0 Windows player, treating warnings as errors. This is not a Unity editor import or an executed scene.
- Checked choice policy and the route-cue thresholds with a separate managed harness; 59 checks passed (50 choice combinations and 9 position boundaries).
- Extended the existing Unity smoke diagnostic to inspect the changed cue logic and verify that an invalid choice does not close the full-capacity modal or alter the equipped traits.

**Still to do in Unity 6000.3 LTS:** Open Assets/Scenes/Game.unity, Play, and run Tools → REGROW → Run Smoke Test. Check each cue against its obstacle at 1152×648 and 960×720, plus mouse, keys 1/2, Esc, retries, and the trip from spawn to the meadow. Do one blind first play without explaining the rules. No Play mode, build, screenshot-based verification or human playtest was performed on the cloud machine.
