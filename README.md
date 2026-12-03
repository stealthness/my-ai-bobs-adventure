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

## Rooms

Open `Assets\Scenes\RoomScene.unity` to play the shared room scene. Its
`RoomManager` loads the assigned `TestRoomDefinition` at startup; the definition
contains the room name and references the `TestRoom` prefab. Edit the prefab
visually to change its layout and contents. Bob, the camera, UI and managers
remain in the shared scene, and Bob respawns at his initial scene position.
Losing a life does not rebuild the room. Room transitions and the custom room
editor are not implemented yet.

To see the room outside Play mode, select `RoomManager` in RoomScene, choose a
Starting Room, and click **Load Room Preview**. The preview is temporary and is
removed before Play mode. Use **Edit Room Prefab** to make and save room layout
changes, then reload the preview to see them. **Clear Room Preview** removes it.
Use **Create Blank New Room** to create a room definition and empty prefab, or
**Copy Starting Room** to create independent copies of the selected definition
and prefab. Choose a name and location for the definition; both actions select
and preview the new room. Changes made to shared nested prefabs still affect all
rooms that use them.
