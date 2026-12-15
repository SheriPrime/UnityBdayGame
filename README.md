# Wissgame

> **Under construction:** This game is not completed yet and is actively being developed.

A cozy 2D adventure built with Unity, where a small cat explores a village, tends crops, completes mini-games, and helps friends along the way.

![Wissgame village preview](Exports/MilkMoon/milkmoon-village-final.png)

## Features

- **Village exploration** with tile-based maps, NPC dialogue, shops, and scene transitions
- **Farming and inventory systems** with crop growth, harvesting, stacking, swapping, saving, and a 24-slot bag
- **Chopping and item collection** for gathering resources and earning coins
- **Milk Moon**: a relaxing rhythm mini-game with adjustable timing, hold notes, settings, rewards, and cow interactions
- **Glowing Cave of Cocoa**: an atmospheric exploration quest with light management, collectible cocoa pods, fireflies, and a forager
- **Flappy-style and bunny platforming scenes**
- Persistent cross-scene saves, backup recovery, and player-position restoration

## Built with

- Unity `6000.6.0f1`
- Universal Render Pipeline for 2D
- Unity 2D Animation, Tilemap Extras, Input System, Cinemachine, and TextMesh Pro
- C# gameplay and editor tooling

## Getting started

### Requirements

- Unity Hub
- Unity Editor `6000.6.0f1` or a compatible 6000.6 editor
- Git

### Open and run

1. Clone the repository:

   ```bash
   git clone https://github.com/SheriPrime/UnityBdayGame.git
   cd UnityBdayGame
   ```

2. Open the repository folder in Unity Hub using Unity `6000.6.0f1`.
3. Open `Assets/Scenes/menu.unity`.
4. Press **Play** in the Unity Editor.

The build settings include the menu, village lobby, home, bunny game, Flappy-style scene, Milk Moon, and Cocoa Cave.

## Controls

| Action | Control |
| --- | --- |
| Move | `WASD` or arrow keys |
| Jump / flap | `Space` |
| Interact / dialogue / lantern | `E` |
| Chop | `F` |
| Open or close menu | `Escape` |
| Confirm UI actions | `Enter` or `Space` |
| Navigate menu rows | Arrow keys, `Tab`, or `Shift+Tab` |
| Milk Moon: hold directions | `W`, `A`, `S`, `D` or arrow keys |

## Gameplay

### Village

Explore the lobby and home scenes, talk to NPCs, plant crops on tilled soil, harvest wheat, collect resources, and manage items in the inventory.

### Milk Moon

Visit the cow in the village and offer ripe wheat to begin the rhythm mini-game. Match the incoming directions, hold long notes, and watch the cow's calm meter. Results can award milk and Moon Milk, while wheat is consumed when a run begins.

### Glowing Cave of Cocoa

In the lobby, find the forager west of the house and accept her request. Enter the cave through the north fork, collect cocoa pods within the lantern's light, and recharge or escape as needed. Fireflies and glowing mushrooms help reveal the cave and restore light.

### Mini-games

- **Bunny game:** run, jump, and defeat enemies or collect coins.
- **Flappy-style scene:** fly through the course with repeated flap input.

## Saving

The game stores runtime progress in Unity's `Application.persistentDataPath` as `savefile.json`, with an automatic backup at `savefile.json.bak`.

In the Unity Editor, native Play Mode checks use a separate temporary save path and do not overwrite the player's save file.

## Testing

Run the standalone inventory model checks with .NET 8:

```bash
dotnet run --project Tests/InventoryModel/InventoryModel.Tests.csproj
```

For Unity Play Mode regression checks:

1. Open the project in Unity.
2. Enter Play Mode.
3. Run **Tools > Wissgame > Run Regression Checks**.

Additional editor and scripted acceptance tools are available under `Tools/` and Unity's **Tools/Wissgame** menu. The `Exports/MilkMoon` folder contains generated screenshots and validation reports.

## Project layout

```text
Assets/
  Scenes/                 Main village and mini-game scenes
  Scripts/                Core gameplay, inventory, saving, and UI systems
  MilkMoon/               Rhythm mini-game scene, scripts, art, and audio
  CocoaCave/              Cocoa cave quest scene, scripts, art, and audio
  Sprites/                Characters, tilemaps, and environment art
  Audio/                  Shared voice and effect audio
Tests/
  InventoryModel/         Standalone inventory regression executable
Tools/
  *.cs                    Editor authoring, build, and acceptance utilities
  *.py                    Deterministic asset generation and validation
Exports/
  MilkMoon/               Screenshots and validation reports
```

## Asset notes

Milk Moon and Cocoa Cave include authored/generated assets and local manifests:

- [Milk Moon assets](Assets/MilkMoon/ASSETS.md)
- [Cocoa Cave assets](Assets/CocoaCave/ASSETS.md)

Existing third-party and example assets may ship with their own license or attribution requirements. Review the asset folders and included license text before redistribution.
