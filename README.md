# Project Black Dice
Scripting 3 Final Assignment </br>
By: Jorge Ignacio-Luque, Samuel Fauteux, William McBain

# Controls
## Go Forward
Keyboard: w </br>
Controller: joystick up or d-pad up
## Go Backwards
Keyboard: s </br>
Controller: joystick down or d-pad down
## Go Left
Keyboard: a </br>
Controller: joystick left or d-pad left
## Go Right
Keyboard: d </br>
Controller: joystick right or d-pad right
## Look
Keyboard: mouse </br>
Controller: right joystick
## Sprint
Keyboard: shift pressed </br>
Controller: left joystick pressed
## Jump
Keyboard: space key </br>
Controller: a/x (south button)
## Light Attack
Keyboard: left click </br>
Controller: x/square (east button)
## Heavy Attack
Keyboard: right click </br>
Controller: y/triangle (north button)

# In case skill issues arise...
In unity, go in SamScene (was a Gym, became more)
In the scene inspector find CharacterController
In CharacterController's components, find the Player (script) component
In there, there should be an invincibility option

# Known Issues
- The enemies attack before you can see them. (this is because it's a test scenario. You will spawn before the enemies once we have balanced encounters.)
- Camera is weird
- Player seems to be immune to knockback and teleportation (even when ungrounded). I'm pretty sure it's the kinematic character controller that's messing me up.
- New model is not implemented yet.
- IK are broken in model so weapon is fakely attached rn, giving a weird effect on how the weapon follows.
- Enemies are not statebased yet so they may attack you during their death animation. 
- Values are not final, so feedback will likely get better as we play more and more with it.
- I don't have an attack buffer, didn't think of it...
- Don't attack while in the jim. There is no game manager in there. 
