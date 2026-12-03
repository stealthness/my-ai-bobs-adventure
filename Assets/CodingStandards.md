This code was intial generated using chatgpt and edited by Stealthness


# Coding Standards and Guidelines

## 1. General Principles

All code in this project should follow these principles:

- Write clean, readable and maintainable code.
- Prefer simple solutions over unnecessary complexity.
- Follow SOLID principles where appropriate.
- Avoid reinventing existing functionality. Use Unity's built-in features and established solutions where practical.
- Avoid duplicated code. Reuse common functionality where it makes sense.
- Each class should have a clear responsibility.
- Avoid introducing unnecessary dependencies between systems.
- Write code that is easy to test, debug and extend.
- Prioritise readability over clever or overly compact code.

Code should be written with the expectation that another developer may need to understand and maintain it.

## 2. Naming Conventions

Use consistent C# naming conventions throughout the project.

| Element | Convention | Example |
|---|---|---|
| Classes | PascalCase | `PlayerController` |
| Methods | PascalCase | `MovePlayer()` |
| Properties | PascalCase | `CurrentHealth` |
| Public fields | PascalCase (avoid where possible) | `MoveSpeed` |
| Private fields | camelCase with underscore | `_moveSpeed` |
| Local variables | camelCase | `currentSpeed` |
| Parameters | camelCase | `targetPosition` |
| Constants | PascalCase | `MaxLives` |
| Interfaces | IPascalCase | `IDamageable` |
| Enums | PascalCase | `PlayerState` |
| Enum values | PascalCase | `Jumping` |

Additional rules:

- Use descriptive names that explain the purpose of a variable or method.
- Avoid abbreviations unless they are widely understood.
- Avoid generic names such as `data`, `temp`, `manager` or `helper` unless their purpose is clear.
- Boolean variables should use descriptive prefixes such as `is`, `has`, `can` or `should`.

## 3. Code Formatting

- Use 4 spaces for indentation. Do not use tabs.
- Use braces for all conditional statements and loops, even when they contain only one statement.
- Keep one statement per line.
- Add blank lines to separate logical sections of code.
- Keep methods reasonably short and focused on one responsibility.
- Avoid deeply nested conditional statements.
- Use early returns where they improve readability.
- Avoid excessively long lines.
- Follow standard C# formatting conventions.

Example:

    private void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

## 4. Classes and Responsibilities

- Each class should have one clearly defined responsibility.
- Avoid large classes that manage unrelated functionality.
- Keep player movement, health, animation, interaction and inventory systems separate where appropriate.
- Prefer composition over inheritance when it results in simpler and more maintainable code.
- Use interfaces where they provide a clear benefit, such as shared interactions between different object types.
- Avoid creating abstractions for functionality that only has one simple use.
- Do not introduce design patterns without a clear reason.

Examples of potential classes:

- `PlayerController`
- `PlayerMovement`
- `PlayerHealth`
- `PlayerAnimation`
- `PlayerInteraction`
- `Collectible`
- `ScoreManager`
- `RoomManager`
- `EnemyPatrol`

These are examples, not mandatory class structures.

## 5. Unity-Specific Guidelines

### MonoBehaviour Lifecycle

- Use Unity lifecycle methods appropriately (`Awake`, `OnEnable`, `Start`, `Update`, `FixedUpdate`, `OnDisable`).
- Initialise component references in `Awake` where possible.
- Use `Start` for initialisation that depends on other objects having completed their `Awake` methods.
- Use `Update` for frame-based logic.
- Use `FixedUpdate` for physics-related operations.
- Use `OnEnable` and `OnDisable` for subscribing and unsubscribing from events.
- Avoid unnecessary work in frequently called lifecycle methods.

### Components and References

- Prefer `[SerializeField] private` fields over public fields for Inspector configuration.
- Avoid repeatedly calling `GetComponent` when a reference can be cached.
- Validate required component references.
- Avoid unnecessary use of `FindObjectOfType`, `GameObject.Find` and similar scene-search operations.
- Avoid unnecessary use of singletons and global static references.
- Use ScriptableObjects where they provide a useful way to share configuration or game data.

### Physics and Collision

- Use Unity's physics system rather than implementing custom collision detection without a clear reason.
- Use Rigidbody2D and Collider2D appropriately.
- Keep physics calculations in the appropriate update cycle.
- Avoid directly modifying Rigidbody2D transforms when using physics-based movement.
- Use collision layers and masks to control interactions between game objects.

## 6. Error Handling and Validation

- Validate external inputs and references where appropriate.
- Handle unexpected or missing references safely.
- Use clear error messages when something goes wrong.
- Do not silently ignore unexpected errors.
- Avoid using exceptions for normal gameplay logic.
- Use assertions or development-time validation where appropriate.
- Do not add unnecessary defensive checks when the situation is already guaranteed by the design.

## 7. Comments and Documentation

- Write comments to explain why something is done, not simply what the code does.
- Avoid comments that repeat the code.
- Use XML documentation for public APIs when it provides useful information.
- Update comments when the associated code changes.
- Remove outdated or misleading comments.
- Use TODO comments only for genuine outstanding work.

Example:

    // Preserve the player's horizontal momentum when jumping.
    private void Jump()
    {
        // Jump implementation
    }

## 8. Performance

- Avoid unnecessary memory allocations in frequently executed methods.
- Avoid unnecessary LINQ operations in Update and FixedUpdate.
- Cache references where appropriate.
- Avoid repeated searches through the scene.
- Use object pooling when frequent creation and destruction of objects causes measurable performance issues.
- Optimise based on profiling rather than assumptions.
- Prioritise correctness and readability before premature optimisation.

## 9. Events and Communication

- Prefer events or interfaces when systems need to communicate without becoming tightly coupled.
- Avoid direct references between unrelated systems where possible.
- Subscribe and unsubscribe from events appropriately.
- Avoid circular dependencies between classes.
- Keep event responsibilities clear and predictable.

## 10. Code Changes and Maintenance

When modifying existing code:

- Follow the established conventions and architecture.
- Avoid rewriting unrelated code.
- Do not introduce unnecessary changes outside the requested scope.
- Preserve existing functionality unless explicitly asked to change it.
- Update affected references and dependencies.
- Remove obsolete code when it is safe to do so.
- Ensure that changes do not introduce duplicate functionality.
- Update relevant documentation when necessary.

## 11. AI Coding Agent Guidelines

When generating, modifying or reviewing code, the AI agent must:

1. Read and follow this document before making code changes.
2. Inspect relevant existing code before creating new classes or systems.
3. Follow existing project architecture and naming conventions.
4. Prefer reusing existing functionality over introducing new implementations.
5. Avoid introducing unnecessary packages, dependencies or design patterns.
6. Explain significant architectural decisions.
7. Identify potential side effects when modifying existing functionality.
8. Avoid modifying unrelated files.
9. Ensure generated code is compatible with the project's Unity version.
10. Do not assume that generated code has been tested or compiled successfully.

Before considering a change complete:

- Review the code for readability and consistency.
- Check for missing references and potential null references.
- Check for duplicate or unnecessary functionality.
- Check that Unity lifecycle methods are used appropriately.
- Check that existing functionality has not been unintentionally broken.
- Report any testing that still needs to be performed in Unity.

## 12. Code Review Checklist

Before accepting code changes, check the following:

- [ ] Does the code follow the naming conventions?
- [ ] Is the code readable and appropriately structured?
- [ ] Does each class have a clear responsibility?
- [ ] Are methods focused and reasonably sized?
- [ ] Are Unity lifecycle methods used correctly?
- [ ] Are component references handled safely?
- [ ] Are there unnecessary dependencies or duplicated implementations?
- [ ] Are there potential performance issues?
- [ ] Are comments and documentation accurate?
- [ ] Has existing functionality been preserved?
- [ ] Has the code been tested or have outstanding tests been identified?
