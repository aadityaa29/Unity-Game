# Simple Unity Platformer

A 3D platformer game created in Unity featuring player movement, collectibles, moving platforms, and basic game mechanics.

## Features

- **Player Movement**: WASD movement with space bar jumping
- **Camera Control**: Mouse look with third-person camera
- **Collectible Items**: Rotating coins that can be collected
- **Moving Platforms**: Platforms that move between waypoints
- **Game Timer**: 3-minute gameplay sessions
- **Score System**: Collect items to increase your score
- **Pause Menu**: Press P or Escape to pause

## Game Scripts Overview

### PlayerController.cs
- Handles player movement using CharacterController
- Includes jumping mechanics with ground detection
- Supports WASD movement and mouse look integration

### CameraController.cs
- Third-person camera that follows the player
- Mouse control for camera rotation
- Smooth camera movement and rotation

### Collectible.cs
- Rotating collectible items (coins)
- Bob up and down animation
- Sound effects and particle effects support
- Automatically updates the game score

### GameManager.cs
- Manages game state, score, and timer
- Handles pause functionality
- Win/lose conditions
- UI management

### MovingPlatform.cs
- Platforms that move between waypoints
- Player follows platform when standing on it
- Customizable movement speed and wait times

## Setup Instructions

1. **Open in Unity**:
   - Open Unity Hub
   - Click "Add project from disk"
   - Select the SimpleUnityPlatformer folder
   - Open the project in Unity 2022.3.7f1 or later

2. **Create the Scene**:
   - Create a new 3D scene or use the MainGame.unity scene
   - Add the following GameObjects:

### Player Setup:
1. Create a Capsule GameObject
2. Rename it to "Player"
3. Add tag "Player" to the GameObject
4. Add CharacterController component
5. Add PlayerController script
6. Set layer mask for ground detection

### Camera Setup:
1. Select Main Camera
2. Add CameraController script
3. Assign the Player as the target

### Ground/Platforms:
1. Create Cubes for platforms
2. Set them to layer "Ground" 
3. Add Collider components
4. For moving platforms, add MovingPlatform script

### Collectibles:
1. Create Cylinder GameObjects for coins
2. Add Collectible script
3. Add Collider component and set as Trigger
4. Position around the level

### Game Manager:
1. Create an empty GameObject named "GameManager"
2. Add GameManager script
3. Create UI Canvas with Text elements for score/timer

## Controls

- **WASD**: Move player
- **Space**: Jump
- **Mouse**: Look around
- **P/Escape**: Pause game
- **R**: Restart game

## Customization

You can easily customize the game by:

- Adjusting movement speed in PlayerController
- Changing camera sensitivity in CameraController
- Adding more collectibles and platforms
- Modifying the game timer and win conditions
- Adding sound effects and particle effects

## Build Instructions

1. Go to File > Build Settings
2. Add the main scene to build
3. Select your target platform
4. Click Build and choose output folder

## Requirements

- Unity 2022.3.7f1 or later
- Windows/Mac/Linux for development
- Standard Unity 3D project requirements

## Game Objective

Collect as many items as possible within the time limit while navigating the platforms. Use moving platforms to reach higher areas and collect all items to win!

Enjoy your Unity platformer game!
