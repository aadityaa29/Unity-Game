# Unity Editor Setup Guide

## Quick Setup Steps

### 1. Open Project in Unity
1. Open Unity Hub
2. Click "Add project from disk"
3. Navigate to and select: `C:\Users\ASUS\PUBG_Desktop_Game\SimpleUnityPlatformer`
4. Open the project (Unity will import assets automatically)

### 2. Automatic Level Generation (Easiest Method)
1. In the Unity Editor, create an empty GameObject (GameObject > Create Empty)
2. Name it "LevelGenerator"
3. Add the `LevelEditor` script to it (Component > Scripts > Level Editor)
4. In the inspector, right-click on the LevelEditor script header
5. Select "Generate Basic Level" from the context menu
6. The script will automatically create:
   - Player with movement controls
   - Ground and platforms
   - Collectible coins
   - Game manager
   - UI elements
   - Camera setup

### 3. Manual Setup (If you prefer step-by-step)

#### Create Player:
1. Create a Capsule (GameObject > 3D Object > Capsule)
2. Rename to "Player"
3. Add tag "Player" (Inspector > Tag dropdown > Add Tag > Create "Player" tag)
4. Remove Capsule Collider component
5. Add Character Controller component
6. Add PlayerController script
7. Set Position to (0, 2, 0)

#### Set up Camera:
1. Select Main Camera
2. Add CameraController script
3. Drag the Player object to the "Target" field in CameraController

#### Create Ground:
1. Create a Cube (GameObject > 3D Object > Cube)
2. Name it "Ground" 
3. Set Position to (0, -0.5, 0)
4. Set Scale to (20, 1, 20)
5. Set Layer to "Ground" (create layer if needed)

#### Create Platforms:
1. Create Cubes for platforms
2. Set Layer to "Ground"
3. For moving platforms, add MovingPlatform script
4. Position at different heights around the scene

#### Create Collectibles:
1. Create Cylinders (GameObject > 3D Object > Cylinder)
2. Set Scale to (0.8, 0.3, 0.8)
3. Enable "Is Trigger" on Collider
4. Add Collectible script
5. Place around the level

#### Create Game Manager:
1. Create Empty GameObject named "GameManager"
2. Add GameManager script

#### Create UI:
1. Create UI Canvas (GameObject > UI > Canvas)
2. Add UI Text for Score (GameObject > UI > Text)
3. Add UI Text for Timer
4. Assign these to GameManager script

### 4. Configure Layers and Tags

#### Tags:
- Player
- Collectible  
- Platform
- MovingPlatform

#### Layers:
- Ground (Layer 8)

### 5. Play the Game
1. Click the Play button in Unity Editor
2. Use WASD to move
3. Space to jump
4. Mouse to look around
5. Collect all coins within the time limit!

## Controls
- **WASD**: Move player
- **Space**: Jump
- **Mouse**: Look around
- **P/Escape**: Pause
- **R**: Restart

## Troubleshooting

### Player falls through ground:
- Make sure platforms have "Ground" layer assigned
- Check PlayerController groundMask is set to "Ground" layer

### Camera doesn't follow:
- Ensure CameraController target is assigned to Player object

### Collectibles don't work:
- Make sure Collider "Is Trigger" is enabled
- Check Collectible objects have Collectible script attached
- Verify Player has "Player" tag

### Scripts show missing:
- All scripts are in Assets/Scripts folder
- Make sure Unity has imported all scripts (look in Project window)

### No UI:
- Create Canvas and Text objects manually
- Assign Text components to GameManager script in inspector

## File Structure
```
SimpleUnityPlatformer/
├── Assets/
│   ├── Scenes/
│   │   ├── MainGame.unity
│   │   └── GameScene.unity
│   ├── Scripts/
│   │   ├── PlayerController.cs
│   │   ├── CameraController.cs
│   │   ├── Collectible.cs
│   │   ├── GameManager.cs
│   │   ├── MovingPlatform.cs
│   │   └── LevelEditor.cs
│   ├── Materials/
│   └── Prefabs/
└── ProjectSettings/
```

## Tips
- Use the LevelEditor for quick setup
- Adjust PlayerController settings for different movement feel
- Modify GameManager timer and collectible count
- Add materials to Assets/Materials for better visuals
- Create prefabs in Assets/Prefabs for reusable objects

Enjoy your Unity platformer game!
