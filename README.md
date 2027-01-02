# Souls Ahead

A 2D game made to honor two games I love: **Cuphead** and **Dark Souls**. It combines Cuphead's gameplay with the style of Dark Souls.

![The knight about to throw a lightning spear in the ruined arena](Docs/screenshot.jpg)

> **Status:** early development. The first boss fight is playable from start to finish.

## What's in the game so far

- **Artorias's Arena:** a hand-drawn style background with moving plants, drifting shadows, light shafts, birds, and eyes that watch from the dark.
- **The Astora Knight:** runs, crouches, jumps, rolls and dashes, with separate drawings for left and right.
- **First boss, the fallen knight Artorias:** three phases. He attacks with his sword, slime and dark blades, dives under the floor to change sides in the second phase, and calls a spirit wolf that fights beside him in the last one.
- **Fight introductions:** the knight and the boss each play theirs, and the fight starts when both end.
- **Lives:** you have three, shown on screen. Lose them all and the fight starts again.
- **Roll and dash:** quick moves to get out of the way. They do not protect the knight from damage.
- **Stormthorn Spear:** a lightning spear you can throw while standing, running, crouching or jumping.
- **Sound:** orchestral music that changes in the last phase, a victory theme, and sound effects for the knight, the spear, the boss and his wolf.

## Controls

| Action | Keyboard and mouse | Gamepad (Xbox / PlayStation) |
|---|---|---|
| Move | A / D | Left stick or D-pad |
| Jump (hold to go higher) | W or Space | A / Cross |
| Crouch | S | Down |
| Roll (on the ground) | Shift | B / Circle |
| Dash (in the air, once per jump) | Shift | B / Circle |
| Throw (hold to keep throwing) | C or left click | X / Square |

Gamepad controls are set up but haven't been tested yet.

## How to open the project

You need [Unity](https://unity.com/download) **6000.7.1f1** and [Git LFS](https://git-lfs.com), which stores the artwork.

1. Clone the project:

   ```
   git lfs install
   git clone https://github.com/bino1432/Souls-Ahead.git
   ```

2. In Unity Hub, choose **Add project from disk** and select the `Souls-Ahead` folder.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

If the images look broken or empty, run `git lfs pull` inside the folder.

## Project structure

| Folder | Contents |
|---|---|
| `Assets/Art/Backgrounds` | Arena layers, materials and prefab |
| `Assets/Art/Boss` | Boss images, sprite atlases, animations and prefabs |
| `Assets/Art/Characters` | Character sprite sheets and prefab |
| `Assets/Art/Weapons` | Weapon sprite sheets and prefab |
| `Assets/Audio` | Music and sounds. The files in `Sound Effects` hold the volume of each one |
| `Assets/Scenes` | Game scenes |
| `Assets/Scripts` | Gameplay code |
| `Assets/Shaders` | The wind effect for plants |
| `Assets/UI` | On-screen display |

## Made with

- Unity 6 with the Universal Render Pipeline (2D)
- [Claude](https://claude.com), which helped create the game

## Music and sound credits

> Orchestral and choir samples: Sonatina Symphonic Orchestra, by Mattias Westlund and contributors, licensed under [Creative Commons Sampling Plus 1.0](https://creativecommons.org/licenses/sampling+/1.0/), modified for this game.

Organ, drums and bells in the music, and sound effects, built from CC0 recordings: VSCO 2 CE and VCSL (Versilian Studios), Superpowers Asset Packs (Sparklin Labs), Sonic Pi samples, and freesound.org contributors. The full list is in `Assets/Audio/LEIA-ME_SONS_ESSENCIAIS.md`.

## Disclaimer

This is a fan-made project. It is not affiliated with or endorsed by Studio MDHR, FromSoftware or Bandai Namco. Cuphead and Dark Souls belong to their respective owners.
