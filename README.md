# REGROW

![Seedling and the four material forms](Docs/forms.jpg)

A short 2D platform adventure for Windows. Carry two adaptations through a forest that changes from living bark to deep water, amber thorns and airborne silk. The seeds teach your heroine a form. Touching its material brings that form to life.

**[Download REGROW v0.2.0 for Windows x64](https://github.com/nehcgc01-debug/REGROW/releases/download/v0.2.0/REGROW-Windows-x64-v0.2.0.zip)** · [Release notes](https://github.com/nehcgc01-debug/REGROW/releases/tag/v0.2.0) · [Playtest results](TESTING.md)

Extract the whole ZIP and open **REGROW.exe**. Keep the data folder, runtime folders and DLLs beside it. Unity is bundled with the game.

中文试玩方法：完整解压 Windows ZIP，双击 **REGROW.exe**。在发光种子旁按 **E** 学习形态。角色可以同时保留两种能力，碰到对应材料时自动变身。死亡会回到最近的检查点，恢复在那里保存的能力组合。

| Material | Adaptation | How to use it |
| --- | --- | --- |
| Living bark | Clinger | Hold toward the wall or hold Space on the vine to climb. |
| Deep water | Gills | Swim through the flood. Tap Space to rise over submerged ledges. |
| Amber thorns | Shell | Cross the thorns in protective armor. Jump over the raised roots. |
| Wind silk | Glide | Take a running jump at the last ledge and hold Space as you fall. |

Move with **A/D** or **←/→**. **Space** jumps. At a seed, press **E**, then click the adaptation to release or grow. **Esc** closes the choice or pauses the game. You can take the low Shell route through the thorn field or keep Clinger and use the marked high vine.

## Open the project

[Windows gameplay screenshots](Docs/windows-playthrough.jpg)

Add the extracted source directory in Unity Hub and use **Unity 6000.3.13f1 (8c4f11e4fb20)**. Open `Assets/Scenes/Game.unity` and press Play. The bootstrap builds the level when the scene starts. **Tools → REGROW → Build Windows** builds this scene into `Builds/Windows`. **Tools → REGROW → Run Smoke Test** runs the opt-in editor checks.

The heroine and her costumes are original AI-assisted artwork created for REGROW. The project uses its own platform layout, adaptations and characters.
