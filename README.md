# my-ai-bobs-adventure
This is an experimental use of GitHub Copilot to create a simple platformer

## The premise

We are creating a simple platformer game in the style of jet set willy. The player controlled character is called Bob. He will explore a series of rooms collect items and avoiding enemies.

This game has been created as learning exercise to learn and explore the capabilities of GitHub Copilot.

All the game art assets have been created by myself and are CCNC licensed. The code is also MIT licensed.

## Player movement

Bob moves left and right with A/D, the arrow keys, or the gamepad's left stick.
Press Space or the gamepad's south button to jump while standing on a surface.
His `PlayerController` receives input through the `PlayerInput` component, while
`PlayerMovement` applies movement using 2D physics. Adjust **Move Speed** on
Bob's `PlayerMovement` component to change his speed and **Jump Speed** to tune
his jump. Interaction and animation are not implemented yet.

Press **M** to mute or unmute the background music. Muting does not pause it.

## Ghost and lives

In TestScene, the stationary ghost costs Bob one of his three lives on contact.
Bob disappears and his ghost floats to the top of the camera before he respawns
at his starting position. After the final life, the game-over panel appears; its
Respawn button restores three lives without resetting the room or score.
Adjust **Speed** on the BobGhost prefab to tune the effect.
Keep the starting position clear of enemies. Room entry points are not implemented yet.
