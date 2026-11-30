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