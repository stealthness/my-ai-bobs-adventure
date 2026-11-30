# Project Outline

## The premise

We are creating a simple platformer game in the style of jet set willy. The player controlled character is called Bob. He will explore a series of rooms collect items and avoiding enemies.

This game has been created as learning exercise to learn and explore the capabilities of GitHub Copilot.

All the game art assets have been created by myself and are CCNC licensed. The code is also MIT licensed.

## Main Features

A simple platformer game with the following features:
- Player controlled character called Bob
- A series of rooms to explore
- Collectible items
- Avoiding enemies
- Simple physics and collision detection
- Basic sound effects and background music
- Simple user interface that displays score, lives and the room name
- Level Design:
  - Each room will have a unique design and layout
  - Enemies will be placed strategically to provide challenges
  - Collectible items will be place throughout the levels, most will visible and some will be hidden require actions to obtain
  - Enemies will have simple patrol patterns, most will be instant life loss on contact. Some will be required to interact in some way to avoid or disabling them.
  - platform will be place throughout the levels, most will be solid and some will be moving or disappearing platforms that require timing to cross. Others will be breakable platforms that will fall after a few seconds of standing on them. Some will be one way platforms that can only be jumped through from below.
  - Chains and rope will be used to create swinging platforms and obstacles that require timing to cross. A player will climb up and down chains and ropes to reach different areas of the levels. The player will be consider to on top of the chain of rope when directly above it or half way below it. The player will be able to jump of  a chain or rope. wher a rope is swinging the player will be able to jump off in the direction of the swing. The player will be able to jump on and off a chain or rope at any time.
  - A pole will allow player to slide down and jump of only at the end of the pole. The player will not be able to jump on and off a pole at any time. To start a slide a player will press down when on the pole.
  - There will be some NPCs that will provide hints and information about the levels and enemies, some will give inforamtion when nearby. Some will be required to interact with NPC by simple chat system to progress through the levels.
- Art Style:
  - The art style will be pixel art, with a retro feel to it.
  - The color palette will be limited to create a cohesive look and feel. The primeray colors will be blue gray shades, with vibrant colors uses collectible items and enemies.
  - The character and enemy designs will be simple and easy to read.
  - The backgrounds will add a cohesive look and feel to the levels, with parallax scrolling to create depth when outside and any large windows inside.
- Controls:
  - The controls will be simple and intuitive
  - Arrows keys, WASD or gamepad will be used to move the character left and right, jump. Up and down when on ladders or ropes. the player will be able to jump. and be able to move left and right in the air.
  - An action button will be used to interact with NPCs and objects when in close proximity to them.
- Scenes
  - The game will have a main menu scene.
  - The game will have a short intro scene that will set the premise of the game and introduce the player to the controls.
  - The game will be a series of rooms. Each room will hava entry and exit point to other rooms. The player will be able to move between rooms by entering and exiting through the doors or other obvious exit, ie an open space at the edge of the room. The player will also appear at fixed location in the room. If exiting a room through a door, the player will appear at the corresponding door in the next room. If exiting a room through an open space, the player will appear at the corresponding open space in the next room. The transition between rooms will be seamless, with no loading screens or interruptions to the gameplay, unless special circumstance apply.
  - The game does not have liner progression. The player may visit rooms in any order, but some rooms will be locked until the player has collected certain items or completed certain tasks. The player will be able to backtrack to previous rooms to collect items or complete tasks that were not possible before. One a door is unlocked, it will remain unlocked for the rest of the game. The player will be able to revisit rooms to collect items or complete tasks that were not possible before.
  - The game will be over when all rooms all collectables have been recovered, this will require player to have explored all rooms. There will be a main set of collectables that are required to complete the game, these will be clearly marked as such, but there will also be optional collectables that will provide additional challenges and rewards. The player will be able to see their progress towards completing the game in the main menu.
- The player will start with 3 lives and will lose a life if they come into contact with a dangerous enemy, hit some kinda of trap, or fall from a great height, this is to be determine through play test, but intuatively 3-4 time the height of Bob.
- The player will be able to collect extra lives throughout the game. If the player loses all their lives the game will be over and death scene will play before return to the main menu.
- The game score system will 100 points per collectable item. 
- When a player loses his life he spwn at the point where they entered the room. This might be change if issues arise with this system.

Secondary Features:
- The game will have a save and load system that will allow the player to save their progress and continue from where they left off or some limited modified version that will allow save when next to a save point. Any save system will be limited to a number of saves. Each save will store just basic information about the player's progress, such as the number of lives, score, and the state of the rooms, including which doors are unlocked. The save system will be implemented using PlayerPrefs or a similar system.
- Achievements will be unlocked for completing certain tasks or collecting certain items. The achievements will be displayed in the main menu and will provide a sense of accomplishment for the player.

Other considerations:
- Try not reinvent the wheel. Use existing assets and code where possible, example use  Use existing assets and code where possible, example use player input system and collision detection system provided by Unity.
- I have yet to decide if game will use tiling or not. I will need to consider the pros and cons of using tiling, and how it will affect the level design and performance of the game. If I do use tiling, I will need to create a tilemap for each room, and use the tilemap to create the level layout. If I do not use tiling, I will need to create each room as a separate scene, and use the scene manager to load and unload the rooms as needed.
- Use best practices for coding and project management. This includes using version control, writing clean and maintainable code, and following the SOLID principles of object-oriented design.

Non-game Project Goals:
- To learn and explore the capabilities of GitHub Copilot.
- To improve my programming skills and knowledge of Unity and C#.
- To improve my art skills and knowledge of pixel art and game design.
- When using GitHub Copilot anu prompts will  be document in commit history. This will distinguish between code that was written by myself and code that was generated by GitHub Copilot.
