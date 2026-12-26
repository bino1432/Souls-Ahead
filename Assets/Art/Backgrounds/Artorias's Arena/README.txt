RUINED BELL ARENA - ANIMATION KIT
All numbered PNGs are 4096 x 2304 with straight alpha. Put every one at (0,0).

DRAW ORDER (back to front)
 01_sky
    birds                 sprite_bird_8frames_256x200, so they pass behind the walls
 02_arena
    eyes                  sprite_eye_white, then sprite_eye_pupil
 03_floor_shadows         slide slowly
 04_ivy (shadow copy)     same image, tinted dark, offset +26,+30 px, 36% opacity
 04_ivy                   sway
 05_grass_back            sway
 06_props
    YOUR CHARACTERS       here, or after 08 if they should stand in front of the flowers
 07_void_tendrils         sway
 08_grass_flowers         sway
    bubbles               sprite_bubble
 09_light_shafts          fade opacity 60-100%
 10_foreground_rocks
 11_foreground_foliage    sway

SWAY SHADER
Each swaying layer has a matching sway_*.png mask. Black = pinned, white = moves most.
Import the masks as linear data (not sRGB), clamped, without compression artefacts.
  w  = mask.r;  w = w*w*0.55 + w*0.45
  ph = uv.x*19 + uv.y*3
  g  = 0.65 + 0.35*sin(time*0.37 + uv.x*5)
  uv.x -= amp*wind*g*w*(sin(time*1.25 - ph) + 0.38*sin(time*2.9 - ph*2.3)) / 4096
  uv.y += amp*wind*g*w*0.22*(1 - cos(time*1.25 - ph)) / 2304
  sample the layer at the new uv
amp in pixels: ivy 34, back grass 46, tendrils 44, flowers 52, foreground 58.
For the ivy shadow, use the same shader and the same time.
Hand-drawn feel: time = floor(time*12)/12

EYES
positions.json lists centre x, y and size s for each single eye.
White is 2.6s x 2.67s; pupil is 1.3s square, moving at most 0.27s sideways and 0.5s up or down.
Blink: scale height 1 > 0.07 > 1 over 0.3 s, every 2-6 s, sometimes twice in a row.

BIRDS
8 frames, 256 x 200 each, about 11 fps. Hold frame 1 (counting from 0) to glide.
Scale 0.33-0.62, about 105 px/s.
