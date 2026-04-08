Gravity Runner: Procedural Puzzle Prototype
A fast-paced 3D platformer prototype built in Unity 6 that challenges players to manipulate gravity to navigate a sci-fi arena and collect objectives.

🚀 Core Features
Dynamic Gravity Shifting: Players can reorient "down" to any surface (floors, walls, or ceilings) using a hologram-assisted targeting system.

Procedural Objective Spawning: Collectibles are procedurally distributed within a 3D volume, ensuring a unique layout every time the game is played.

Physics-Based Movement: Custom character controller that maintains momentum and orientation across all six gravity axes.

Unified HUD: Real-time gravity direction indicator, countdown timer, and objective tracker.

🛠️ Technical Stack
Engine: Unity 6 (6000.0.x)

Input: New Input System (Actions-based)

Camera: Cinemachine 3 (Orbital Follow with Gravity Tracking)

Visuals: Universal Render Pipeline (URP) with custom Hologram Shaders.

🎮 How to Play
Move: WASD

Jump: Space

Aim Gravity: Arrow Keys (Shows a hologram preview)

Shift Gravity: E (Instantly flips world orientation)

Goal: Collect all 10 cubes before the 2-minute timer expires. Don't fall into the void!

📂 Project Structure
PlayerMovement.cs: Unified controller for movement and gravity physics.

LevelManager.cs: Handles procedural spawning, game states, and UI updates.

CollectibleCube.cs: Trigger-based logic for objective pickup.

MenuManager.cs: Standard navigation between the Main Menu and Gameplay.
