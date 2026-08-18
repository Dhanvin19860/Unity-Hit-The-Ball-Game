# Hit The Ball

A Unity-based game where players click on targets to score points.

## Project Overview

"Hit The Ball" is an interactive clicking game built with Unity. Players click on sphere targets that spawn dynamically to earn points and progress through the game.

## Features

- **Dynamic Target Spawning**: Sphere targets spawn across the game area at intervals
- **Click-based Gameplay**: Players click on targets to score points
- **Game Management**: Comprehensive game state management
- **UI System**: Start and end panels with score tracking
- **Player Controls**: Smooth player controller mechanics

## Project Structure

```
Assets/
├── ClickHandler.cs          # Handles click detection on targets
├── GameManager.cs           # Main game logic and state management
├── PlayerController.cs      # Player movement and input handling
├── SpawnerManager.cs        # Manages target spawning
├── SphereTarget.cs          # Target object behavior
├── UIManager.cs             # UI element management
├── StartPanel.cs            # Game start screen
├── EndPanel.cs              # Game end/results screen
├── Prefab/                  # Game object prefabs
│   └── BlueSphere.prefab    # Target sphere prefab
├── Scenes/                  # Game scenes
├── Fonts/                   # TextMesh Pro fonts
└── UI/                      # UI assets and layouts
```

## Scripts

### Core Components

| Script | Purpose |
|--------|---------|
| **GameManager.cs** | Centralized game state, score tracking, and overall game flow |
| **SpawnerManager.cs** | Controls spawning of target spheres |
| **SphereTarget.cs** | Individual target behavior and interactions |
| **ClickHandler.cs** | Detects and processes click events on targets |
| **PlayerController.cs** | Handles player input and movement |

### UI Components

| Script | Purpose |
|--------|---------|
| **UIManager.cs** | Manages all UI elements and updates |
| **StartPanel.cs** | Game start screen and initialization |
| **EndPanel.cs** | Game over screen and final score display |

## Getting Started

### Prerequisites

- Unity 2020 LTS or newer
- C# 8.0+

### Installation

1. Clone or download the project
2. Open the project in Unity Hub
3. Open the main scene from `Assets/Scenes/`
4. Press **Play** to run the game

## Gameplay

1. Click the **Start** button on the start panel
2. Click on the blue spheres as they spawn
3. Each successful click earns points
4. Continue clicking targets to maximize your score
5. Game ends when conditions are met (time limit, target count, etc.)

## Controls

- **Mouse Click**: Select and click on sphere targets
- **UI Buttons**: Interact with start and end game panels

## Development

### Building

To build the game:
1. Go to `File > Build Settings`
2. Add scenes from `Assets/Scenes/`
3. Select target platform
4. Click **Build**

### Materials

The project includes custom materials for visual consistency:
- `BlueMaterial.mat` - Material for blue sphere targets

## License

[Specify your license here]

## Author

Created for the Hit The Ball game project

---

*For more information or questions, refer to the individual script files or Unity documentation.*
