# Extraction Shooting 🎮

A first-person zombie survival shooter built with Unity. Fight off waves of zombies using realistic shooting mechanics and strategic gameplay.

## 🎯 Game Features

- **First-Person Shooter Mechanics**
  - Realistic gun shooting with recoil
  - Ammo management and reloading system
  - Bullet physics and trajectory

- **Zombie AI System**
  - NavMesh-based pathfinding
  - Dynamic walking/running states based on player distance
  - Attack animations and damage system
  - Smart zombie behavior

- **Player Systems**
  - Smooth FPS movement controls
  - Health system with damage feedback
  - Mouse look and camera controls
  - Footstep audio system

- **Spawn Management**
  - Zombie wave spawning system
  - Multiple spawn points
  - Progressive difficulty

## 🎮 Controls

| Action | Key |
|--------|-----|
| Move | W, A, S, D |
| Look Around | Mouse |
| Shoot | Left Mouse Button |
| Reload | R |
| Sprint | Left Shift |
| Jump | Space |

## 🛠️ Built With

- **Unity Engine** - Game development platform
- **C#** - Programming language
- **NavMesh AI** - Zombie pathfinding
- **TextMeshPro** - UI text rendering

## 📋 Prerequisites

- Unity 2020.3 or later (recommended: Unity 2021.3 LTS or newer)
- Basic understanding of Unity Editor

## 🚀 Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/extraction-shooting.git
   cd extraction-shooting
   ```

2. **Open in Unity**
   - Open Unity Hub
   - Click "Add" and navigate to the cloned folder
   - Select the project folder
   - Open the project with Unity 2020.3+ or later

3. **Wait for import**
   - Unity will import all assets (this may take a few minutes on first load)
   - The Library folder will be automatically generated

4. **Open the main scene**
   - Navigate to `Assets/Scenes/` 
   - Open the main game scene

5. **Press Play** and start shooting zombies! 🧟

## 📁 Project Structure

```
Assets/
├── Scripts/           # All C# game scripts
│   ├── Player/       # Player movement, health, gun scripts
│   ├── Enemy/        # Zombie AI and health
│   ├── Systems/      # Footsteps, spawning, managers
│   └── Weapons/      # Bullet and weapon scripts
├── Prefabs/          # Game object prefabs
├── Scenes/           # Game scenes
├── Materials/        # Textures and materials
├── Audio/            # Sound effects and music
└── Models/           # 3D models

ProjectSettings/      # Unity project configuration
Packages/            # Unity package dependencies
```

## 🎓 Scripts Overview

| Script | Purpose |
|--------|---------|
| `Player Movement.cs` | Handles player movement and controls |
| `Mouse Movement.cs` | Controls camera and mouse look |
| `PlayerHealth.cs` | Manages player health and damage |
| `MyGunScript.cs` | Shooting mechanics, ammo, and reload |
| `Bullet.cs` | Bullet behavior and collision |
| `ZombieAi.cs` | Zombie pathfinding and behavior |
| `ZombieHealth.cs` | Zombie health and death |
| `ZombieSpawner.cs` | Spawn system for zombies |
| `ZombieSpawnController.cs` | Controls wave spawning |
| `FootstepSystem.cs` | Player footstep audio |
| `GlobalReferences.cs` | Global game references |

## ⚠️ Important Notes for GitHub

- **File Size:** This project is approximately 600MB
- The `.gitignore` file excludes the `Library/` folder (which can be 200-400MB and is auto-generated)
- Large assets (models, textures, audio) are included
- Consider using **Git LFS** (Large File Storage) for files over 50MB

### Setting up Git LFS (Recommended)

```bash
# Install Git LFS
git lfs install

# Track large file types
git lfs track "*.psd"
git lfs track "*.fbx"
git lfs track "*.wav"
git lfs track "*.mp3"
git lfs track "*.mp4"

# Add .gitattributes
git add .gitattributes
```

## 🐛 Known Issues

- None currently reported

## 🔮 Future Improvements

- [ ] Multiple weapon types
- [ ] Power-ups and collectibles
- [ ] Boss zombies
- [ ] Save/Load system
- [ ] Multiple levels/maps
- [ ] Leaderboard system

## 📝 License

This project is available for educational purposes.

## 👤 Author

Your Name - [Your GitHub Profile](https://github.com/YOUR_USERNAME)

## 🙏 Acknowledgments

- Unity Technologies for the game engine
- [Add any asset pack credits here]
- Community tutorials and resources

---

**Note:** This is a student/learning project. Feel free to fork, modify, and learn from it!
