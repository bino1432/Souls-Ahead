THE GRAVEWARDEN - CHARACTER KIT
All sprite sheets are in the midnight folder. No weapon and no cape in any frame.
Sprite sheets, transparent PNG, 840 x 840 px per frame, read left to right, top to bottom.
Each clip has a _right and a _left sheet. Left is redrawn, not flipped, so the light stays consistent.

Feet anchor in every frame: x 420, y 739 (Unity pivot: 0.5, 0.1202).

CLIP  FRAMES  FPS  LOOP  GRID   USE
idle  16      12   yes   4 x 4  breathing
run   16      24   yes   4 x 4  move at about 650 px/s so the feet do not slide
jump  26      24   no    6 x 5  0-3 crouch, 4-6 launch, 7-10 rise, 11-12 top, 13-17 fall, 18-25 land
roll  18      24   no    6 x 3  ground only: 0-2 dive, 3-14 tumble, 15-17 stand up
dash  12      24   no    4 x 3  air only: 0-1 launch, 2-8 tumble with speed lines, 9-11 open into the fall

crouch 16     12   part  4 x 4  0-3 drop (play at 24 fps), 4-15 hold loop (12 fps)
                                stand up: play 3, 2, 1, 0 at 24 fps

throw  22     24   no    6 x 4  0-8 wind up, 9 fully drawn (freeze here to charge), 10 whip, 11 RELEASE,
                                12-16 follow through, 17-21 recover

runthrow    16 24  no    4 x 4  legs are the run cycle, frame for frame. Weapon appears 1, RELEASE 7
crouchthrow 18 24  no    6 x 3  starts and ends on the crouch hold. Weapon appears 3, RELEASE 8
jumpthrow   16 24  no    4 x 4  air only, ends on the falling pose. Weapon appears 2, RELEASE 8

THROWS: ATTACHING A WEAPON
All four throws are drawn with an empty hand. His right hand throws in both directions.
throw_hand_points.json holds a list of clips (throw, runthrow, crouchthrow, jumpthrow). Each has its spawnFrame,
releaseFrame and the palm for every frame, in pixels from the feet anchor: x right, y up, plus tilt in degrees.
Draw order facing right:  body, weapon, <clip>_right_hand (his fist, so it closes over the weapon).
Draw order facing left:   weapon, body (the throwing arm is on his far side; no hand layer needed).
Run throw: keep moving at the run speed (about 650 px/s). It is one full stride, so go back to run frame 0
when it ends. To switch in the middle of it without losing the weapon:
  player stops or turns:  go to throw, current frame + 4
  player jumps:           go to jumpthrow, current frame + 1
Jump throw: keep normal gravity and let the player drift. If he lands before frame 8, switch to the
ground throw at frame 10 so the weapon still leaves his hand. After frame 15, go to the falling frames.

absorb      46 24  no    8 x 6  fight introduction. 0-11 raise the hand, 12-21 hold the light, 22 crush,
                                24-37 beam into the chest, 30-43 glow, 40-45 recover
                                Draw absorb_light_right / _left above him: same grid, same frame, same position.

COMMANDS IN THE DEMO
C throws: standing, running, crouching or in the air.
Hold Down or S to crouch. He stops moving, can turn around, and can jump or roll straight out of it.
Space jumps. X or Shift rolls on the ground and dashes in the air, once per jump.
During the dash: hold vertical speed at 0 for 0.5 s, move at 900 px/s, then 1650, then 900.
When it ends, go to the falling frames of the jump clip. Landing gives the dash back.
All clips are drawn in place: your code moves the character.

SHADOW
shadow.png is a separate sprite, so it stays on the ground while he is in the air.
Draw it at ground height, about 300 x 56 px (270 in the roll and dash, 330 in the run).
With h = height above ground:  k = max(0.6, 1 - h/1400);  scale = k;  opacity = 0.45 + 0.55*k

Other demo values (px, 4096-wide scene): jump speed 2750, gravity 7300 (13000 when jump is released early),
roll speed 1050 at peak over 0.75 s. knight.json holds the frame data for import scripts.
