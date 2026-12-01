# Project Development Log

This will be a log of the project development. It will include notes on what was done, what was learned, and any issues that were encountered. It will also include links to relevant resources and references.

```
Look at the project outline. suggest any questions or information that will help when building project with the help of copilot?
```
<span style="color: #00bbbb;">RESPONSE</span>

The outline gives Copilot a clear theme and feature direction, but leaves several choices open that could lead to inconsistent implementations. I’d answer these before building each major system:

- What is the first playable milestone? For example: one room, movement and jumping, one collectible, one enemy, and a working room exit. Which features are explicitly out of scope until that works?
- What are the movement rules? How high/far can Bob jump, can he change direction midair, how does falling damage work, and can he climb ladders?
- How should rooms connect? Are room transitions seamless or scene loads? How do doors identify destinations, and where does Bob appear on arrival?
- What persists? When Bob loses a life or leaves and revisits a room, do collected items, enemies, score, and unlocked doors stay as they were?
- What counts as completion? The outline says the game ends when all collectibles are recovered, but also mentions locked rooms and tasks. Are all rooms and tasks required, or only a specific set of collectibles?
- What does “interact” mean? What actions can the player take with NPCs, objects, and hazards, and how are those actions indicated?

After adding clarity on these points and using chatgpt to restructure the outline.

```
recheck
```
<span style="color: #00bbbb;">RESPONSE</span>

The outline is much more actionable now: it sets milestones, gives specific movement and room-transition intentions, separates required from optional collectibles, and postpones scrolling transitions and tiling. A few decisions would still help Copilot avoid building conflicting systems:
- Resolve the rope/ladder jump rule. The outline says Bob can jump off chains and ropes, but later says he cannot jump off ladders or ropes. State the intended behavior separately for ladders, static ropes, and swinging ropes.
- Define the technical baseline before the controller milestone. Which Unity version and 2D physics setup are you using? Will you use the Input System package? What pixel resolution and pixels-per-unit should assets follow?
- Clarify what “pixel-perfect collision” means. Does this mean pixel-art rendering and crisp edges, or collision shapes that match sprite pixels? Those are different implementation choices; the outline’s desire for natural sliding and pushing may be better served by Unity colliders.
- Explain how rooms will be organized for instant transitions. Since tiling and scene-per-room are still undecided, say whether the first version will keep multiple rooms in one scene or use another approach. That decision affects room exits, persistent state, and loading.
- Set the first milestone’s acceptance checks. For example: Bob moves and jumps reliably, collides with solid platforms, and can interact with one object. Specify what “interact” means for the initial version.
- Clarify save-limit terminology when that feature is reached. “Limited to 3–5 saves” could mean save slots or a cap on save operations; overwriting the oldest suggests slots.

# Sugest outline to progresss

```
I have add a basic Bob player character and platform to the scene. break down building the project in peices, suggest an outline in progressing.
```

I’d build this as a series of small playable pieces, starting with Bob and the platform already in MainScene. The project uses Unity 6000.3.20f1 and already has the Input System package and an input actions asset, so there’s a foundation to build on.
Suggested progression
| Step | Build | Ready to move on when... |
|:---:|---|---|
| 1 | **Bob's movement:** Left/right movement, jumping, air control and solid-platform collisions. | Bob lands reliably, cannot jump repeatedly in midair, and works with keyboard and gamepad. |
| 2 | **A small test room:** Add a floor, walls and platforms at different heights. Tune movement and camera framing. | You can consistently navigate the room and the pixel art looks acceptable at your chosen game resolution. |
| 3 | **Collectibles and score:** Add one collectible, a score counter and the 100-point rule. | Touching it removes it and awards points exactly once. |
| 4 | **Lives and hazards:** Add a simple hazard, three starting lives, respawning and game over. | A hazard costs one life; Bob respawns safely; losing the last life ends the run. |
| 5 | **One patrol enemy:** Move an enemy between two points and make contact dangerous. | The enemy patrols predictably and causes the same death/respawn behaviour as a hazard. |
| 6 | **Two connected rooms:** Add room names, matching exits and entry points, and instant transitions. | Bob can move between rooms in both directions and respawns at his most recent entry point. |
| 7 | **Persistent run progress:** Remember collected items, unlocked doors, score and visited rooms while backtracking. | Revisiting a room does not restore collected items or relock doors. |
| 8 | **A small complete game loop:** Add a required collectible, an optional collectible, a locked door and a win condition. | A player can start, explore, unlock the door, complete the objective and reach a win screen. |

## Expand after the vertical slice

1. Interactions and NPCs: add a proximity prompt, an action button and a simple conversation. Then connect one conversation or task to a door.
2. Traversal mechanics: add ladders first, then moving, one-way and breakable platforms. Tackle ropes, swinging and poles individually once basic movement is stable.
3. World building: create additional rooms, branching routes, hidden items, traps and enemy variations.
4. Save and load: persist the current room and entry point, lives, score, collected items, unlocked doors and other required progress. Decide save-slot behavior before implementation.
5. Presentation and polish: main menu, intro, death and victory scenes, sound, music, animation and backgrounds.
6. Optional goals: achievements, more elaborate transitions and other features that don’t block the core game.

## Working with Copilot
Ask for one step at a time, with a clear result to check in Unity. For example:
Using the existing Bob and Platform in MainScene, help me implement step 1: left/right movement and jumping using Unity’s Input System and 2D physics. Support keyboard and gamepad, prevent jumping while airborne, and explain which components and Inspector settings I need to configure. Keep the movement values adjustable.
Review and playtest each piece before moving on, and record the prompt in the relevant commit as described in your outline. Before implementing ropes or ladders, resolve the conflicting statements about whether Bob can jump off them.

# Creating Bob's movement script

```
Using best practice, create movement script for Bob to move left and right. Keep seperate that the moven script with player control script. Keep in mind that later will need oto add jump, action and assciated animation
```

## Creating Music Manager

First created MusicManager script just to play music. Later will add more functionality to it.

Copilot promt:
```
Added Music Manager that will play at the start. I want to "M" to toggle music on off
```

Now have toogle music on and off with "M" key.

## Adding player Jump

```
Lets add jump to the player
```

Jump is working but theere is issue that if press jump before land then nogthing happens. A little bit of  keeping jump action in memory will be good. So if player press jump before land then when player land then jump will happen.

## Adding coyetee time to the jump

Before the promy some house keeping was done  on existing code and assest. A test scene been created to test the jump and coyote time. 

Copilot prompt:
```
want to add coyeote time to BoBs jumping that is, when bob moves of the block/platform, there is brief time allowed to still complete pressing jump, also if jump is pressed a momment before bob land on ground,block/platform should allow the jump to go ahead.
```

<span style="color: #00bbbb;">RESPONSE</span>

Bob now has coyote time after leaving a platform and a jump buffer before landing. Both default to 0.1 seconds and can be adjusted on the Player Movement component in the Inspector.
Each jump consumes its ground grace period, preventing an accidental double-jump.