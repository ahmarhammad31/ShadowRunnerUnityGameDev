# ShadowRunnerUnityGameDev
An action-packed 3D Endless Runner built in Unity featuring a dual-character mechanic. Players switch between a main character and a 'Shadow' form to navigate through complex industrial obstacles, collect coins, and survive an increasingly difficult environment.

Features
Dual Character System: Toggle between the Main Player and a Shadow character.
Complex Obstacles: Industrial-themed barriers made of parent-child meshes with precise collision detection.
Lane-Based Movement: Smooth 3-lane switching, jumping, and sliding mechanics.
Dynamic Spawner: An intelligent obstacle spawner that scales difficulty over time.
AudioManager: Centralized sound system for music, jumps, slides, and game-over effects.

Built With
Engine: Unity 2022.x (or your version)

Language: C#
Physics: Character Controller and Rigidbody-based collision system.

How to Play
Left/Right Arrow or A/D or Playing on android/IOS by using sliding right/left: Change Lanes
Up Arrow or Space or Playing on android/IOS sliding up: Jump
Down Arrow or S or using sliding down on IOS/android: Slide
Switch Mechanic: Activate the Shadow to pass through specific industrial barriers (if enabled).

Project Structure
/Scripts: All C# scripts (PlayerController, ShadowController, Spawner, etc.)
/Prefabs: Ready-to-use game objects with colliders and tags.
/Textures: Custom industrial and hazard textures.

Technical Highlights
Implementation of OnControllerColliderHit for reliable collision with Character Controllers.
Recursive tagging system in the spawner to ensure all sub-meshes are detectable.
Singleton pattern used for GameManager and AudioManager.
Developed by Ahmar Hammad.
