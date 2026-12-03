# Project Outline

## 1. The Premise

We are creating a simple platformer game in the style of *Jet Set Willy*. The player-controlled character is called Bob. He will explore a series of rooms, collect items and avoid enemies.

This game has been created as a learning exercise to explore and learn the capabilities of GitHub Copilot.

All game art assets have been created by myself and are CC BY-NC licensed. The code is also MIT licensed.

## 2. Main Features

A simple platformer game with the following features:

- Player-controlled character called Bob.
- A series of rooms to explore.
- Collectible items.
- Enemies to avoid.
- Simple physics and collision detection.
- Basic sound effects and background music.
- Simple user interface that displays score, lives and the room name.

### 2.1 Player and Controls

- The controls will be simple and intuitive.
- Arrow keys, WASD or gamepad will be used to move the character left and right, jump, and move up and down when on ladders or ropes.
- The player will be able to jump and move left and right in the air.
- An action button will be used to interact with NPCs and objects when in close proximity to them.

### 2.2 Level Design and Gameplay Mechanics

- Each room will have a unique design and layout.
- Enemies will be placed strategically to provide challenges.
- Collectible items will be placed throughout the levels. Most will be visible, while some will be hidden and require actions to obtain.
- Enemies will have simple patrol patterns. Most will cause an instant loss of life on contact. Some will require the player to interact with them in some way to avoid or disable them.
- We will use a hybrid approach to room creation. We will use one general room scene. Then use ScriptableObjects to define the room layout, enemies, collectibles and other properties. This will allow us to create new rooms without having to create new scenes. Instaiate  when the room is loaded. This will also allow us to easily create new rooms and modify existing ones without having to modify the scene itself.
- We will create a `RoomManager` that will manage the loading and unloading of rooms, and the transition between rooms. The room manager will also manage the player's position when entering and exiting rooms. This manager will use RoomBuilder to build a room based on a `RoomDefinitionScriptableObject`. The RoomManager ,will also use `RoomBuilder` to instaiate the room based on the `RoomDefinitionScriptableObject` when the room is loaded.
- We will create a `RoomDefinitionScriptableObject` that will define the properties of a room, such as the room name, the layout, the enemies, the collectibles and other properties. This will allow us to easily create new rooms and modify existing ones without having to modify the scene itself.
- A `RoomBuilder` will be created to build the room based on the `RoomDefinitionScriptableObject`.
- We will add Unityeditor script to allow us to change rooms, change the room properties in the editor and create new rooms without having to modify the scene itself.

**Platforms**

- Platforms will be placed throughout the levels. Most will be solid, while some will be moving or disappearing platforms that require timing to cross.
- Others will be breakable platforms that fall after a few seconds of standing on them.
- Some will be one-way platforms that can only be jumped through from below.

**Chains and Ropes**

- Chains and ropes will be used to create swinging platforms and obstacles that require timing to cross.
- The player will climb up and down chains and ropes to reach different areas of the levels.
- The player will be considered to be on top of a chain or rope when directly above it or halfway below it.
- The player will be able to jump off a chain or rope at any time.
- Where a rope is swinging, the player will be able to jump off in the direction of the swing.
- The player will be able to jump on and off a chain or rope at any time.

**Poles**

- A pole will allow the player to slide down and jump off only at the end of the pole.
- The player will not be able to jump on and off a pole at any time.
- To start a slide, the player will press down when on the pole.

**NPCs and Interactions**

- There will be some NPCs that provide hints and information about the levels and enemies.
- Some will give information when the player is nearby.
- Some will require the player to interact with the NPC through a simple chat system to progress through the levels.

### 2.3 Art Style

- The art style will be pixel art, with a retro feel to it.
- The colour palette will be limited to create a cohesive look and feel.
- The primary colours will be blue-grey shades, with vibrant colours used for collectible items and enemies.
- The character and enemy designs will be simple and easy to read.
- The backgrounds will add a cohesive look and feel to the levels, with parallax scrolling to create depth when outside and behind any large windows inside.

### 2.4 Scenes and Room Structure

- The game will have a main menu scene.
- The game will have a short intro scene that will set the premise of the game and introduce the player to the controls.
- The game will consist of a series of rooms. Each room will have an entry and exit point to other rooms.
- The player will be able to move between rooms by entering and exiting through doors or other obvious exits, e.g. an open space at the edge of the room.
- The player will also appear at fixed locations in the room.
- If exiting a room through a door, the player will appear at the corresponding door in the next room.
- If exiting a room through an open space, the player will appear at the corresponding open space in the next room.
- The transition between rooms will be seamless (ie instant), with no loading screens or interruptions to gameplay, unless special circumstances apply. For door transition there might add a short fade to black and fade back in effect to indicate the transition. For edge exit transitions, It will be instant flick to the next room. A later goal might explore adding transition of screen scrolling to the next room, but this will be a later goal and not part of the initial development.

### 2.5 Game Progression and Collectibles

- The game will not have linear progression. The player may visit rooms in any order, but some rooms will be locked until the player has collected certain items or completed certain tasks.
- The player will be able to backtrack to previous rooms to collect items or complete tasks that were not possible before.
- Once a door is unlocked, it will remain unlocked for the rest of the game.
- The player will be able to revisit rooms to collect items or complete tasks that were not possible before.
- The game will be over when all rooms and all required collectables have been recovered. This will require the player to have explored all rooms.
- There will be a main set of collectables that are required to complete the game. These will be clearly marked as such.
- There will also be optional collectables that provide additional challenges and rewards.
- The player will be able to see their progress towards completing the game in the main menu.

### 2.6 Lives, Death and Scoring

**Lives and Death**

- The player will start with 3 lives.
- The player will lose a life if they come into contact with a dangerous enemy, hit some kind of trap, or fall from a great height.
- The height required to cause a fall-related death is to be determined through playtesting, but intuitively should be 3–4 times the height of Bob.
- The player will be able to collect extra lives throughout the game.
- If the player loses all their lives, the game will be over and a death scene will play before returning to the main menu.
- When a player loses a life, they will respawn at the point where they last entered the room. This might change if issues arise with this system.

**Scoring**

- The game score system will award 100 points per collectible item.

## 3. Secondary Features

### 3.1 Save and Load System

- The game will have a save and load system that allows the player to save their progress and continue from where they left off, or some limited modified version that allows saving when next to a save point.
- Any save system will be limited to a number of saves. But may overqrite the oldest save when the limit is reached. The number of saves will be determined through playtesting, but intuitively should be 3–5 saves.
- Each save will store just basic information about the player's progress, such as the number of lives, score, and the state of the rooms, including which doors are unlocked.
- The save system will be implemented using PlayerPrefs or a similar system.

### 3.2 Achievements

- Achievements will be unlocked for completing certain tasks or collecting certain items.
- The achievements will be displayed in the main menu and will provide a sense of accomplishment for the player.

## 4. Technical and Development Considerations

### 4.1 Technical Considerations
- The CodingStandards.md document will be followed to ensure that the code is clean, readable, and maintainable.

### 4.2 Game Specific Considerations
- Due to the limitation that pixel-perfect display is not totaly possible in Unity, I will need to consider how to best implement the pixel art style and ensure that the game looks good on different screen sizes and resolutions.
- Collision detection should be pixel-perfect, but I will need to consider how to best implement this and ensure that the player can interact with the environment in a way that feels natural and intuitive. When Bob hit an imoveable object, he should not be able to move through it and will not bounce off it, but should be able to slide along it. When Bob hit a movable object, he should be able to push it, but not pull it. When Bob hit a ladder or rope, he should be able to climb up and down it, but not jump off of it. When Bob hit a pole, he should be able to slide down it, but not jump off of it.
- Try not to reinvent the wheel. Use existing assets and code where possible. For example, use the Player Input System and collision detection systems provided by Unity.
- Player Bob will be able to interact with NPC and objects in the enviroment. When an option is avaiable, the player will be informed through a visual prompt. The player will then be able to press an action button, "E", to interact with the NPC or object. The interaction will be context sensitive, and will depend on the NPC or object being interacted with. The room design will be such the player will only be able to interact with one NPC or object at a time. The player will not be able to interact with multiple NPCs or objects at the same time.

### 4.3 Level Construction and Tiling

- I have yet to decide if the game will use tiling or not.
- I will need to consider the pros and cons of using tiling, and how it will affect the level design and performance of the game.
- I will start intially with a simple level design that does not use tiling, and then consider adding tiling later if it is deemed necessary.


## 5. Non-Game Project Goals

- To learn and explore the capabilities of GitHub Copilot.
- To improve my programming skills and knowledge of Unity and C#.
- To improve my art skills and knowledge of pixel art and game design.
- When using GitHub Copilot, any prompts will be documented in the commit history. This will distinguish between code that was written by myself and code that was generated by GitHub Copilot.

