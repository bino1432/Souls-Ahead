STORMTHORN - LIGHTNING SPEAR (yellow)
Separate from the character. Transparent PNG, drawn pointing right; flip horizontally for left.
Pivot: center of the frame (0.5, 0.5). That point is the grip. Same pixels-per-unit as the knight.

SHEET              FRAMES  CELL       GRID   FPS  USE
stormthorn_form    4       640 x 256  2 x 2  24   appears in the hand (first 4 frames after the throw's spawnFrame)
stormthorn_hold    6       640 x 256  3 x 2  24   crackling loop while held (until the throw's releaseFrame)
stormthorn_fly     6       640 x 256  3 x 2  24   loop in flight; demo speed 2600 px/s
stormthorn_impact  8       512 x 512  4 x 2  20   burst on hit, plays once

UNITY SETUP
1. Import every sheet: Texture Type Sprite, Sprite Mode Multiple, Max Size 8192 for the knight's sheets
   (the default 2048 would shrink them), the same Pixels Per Unit everywhere (100 is fine).
2. Slice with Grid By Cell Size: 840 x 840 for the knight, Custom pivot 0.5, 0.1202. Keep the automatic
   names (throw_right_0, throw_right_1...): the script reads the frame number from them.
   Spear: the cell sizes above, pivot Center.
3. Knight: add ThrowWeapon. Create two child objects with a SpriteRenderer each, HeldWeapon and
   HandOverlay, at position 0,0,0. Fill in the fields, including the four hand sheets; Hand Points is throw_hand_points.json.
4. Spear prefab: SpriteRenderer, Rigidbody2D, BoxCollider2D (Is Trigger) and SpearProjectile.
   Drag it into ThrowWeapon > Projectile Prefab.
5. Play any throw animation: throw, runthrow, crouchthrow or jumpthrow, _right or _left. The script does the rest.
For the next weapon, swap the sprites and prefab in the Weapon section. The throw stays the same.
