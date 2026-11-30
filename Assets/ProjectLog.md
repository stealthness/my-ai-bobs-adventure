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
