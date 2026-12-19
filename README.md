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
- **Honeywick**: a lively eastern village area with residents, a bakery and farm stall, and wheat/egg trading
- **Storm Roof Run**: a stormy rooftop runner where you switch lanes, jump gaps, and hammer down repairs to earn wheat seeds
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
   git clone https://github.com/SheriPrime/wiss.git
   cd wiss
   ```

2. Open the repository folder in Unity Hub using Unity `6000.6.0f1`.
3. Open `Assets/_Project/Scenes/menu.unity`.
4. Press **Play** in the Unity Editor.

The build settings include the menu, village lobby, home, Milk Moon, Cocoa Cave, and Storm Roof Run.

### Optional Linux launcher for AngieBar users

On GNOME, AngieBar's periodic status refresh can delay frame presentation. If you see these pauses, copy [the launcher](Tools/Play-WISS-with-AngieBar-paused.sh) next to `WISS.x86_64` and run `./Play-WISS-with-AngieBar-paused.sh`. The launcher temporarily pauses AngieBar for the desktop session while WISS runs. It leaves an already disabled extension alone. The ordinary executable never changes desktop settings.

For Play Mode, open the project in Unity, then run `./Tools/Play-WISS-with-AngieBar-paused.sh --editor` from the repository with Unity CLI and Pipeline connected. Keep the terminal open until you stop Play Mode.

The launcher uses a systemd user service to restore the extension on exit, including after a crash. Use one session at a time. If the desktop session itself ends unexpectedly, run `gnome-extensions enable AngieBar@garrati.com` after logging back in.

## Controls

| Action | Control |
| --- | --- |
| Move | `WASD` or arrow keys |
| Jump (Storm Roof Run) | `Space` |
| Interact / dialogue / lantern | `E` |
| Chop | `F` |
| Open or close menu | `Escape` |
| Confirm UI actions | `Enter` or `Space` |
| Navigate menu rows | Arrow keys, `Tab`, or `Shift+Tab` |
| Milk Moon: hold directions | `W`, `A`, `S`, `D` or arrow keys |
| Storm Roof Run: switch lanes | `A` / `D` or left / right arrow keys |
| Storm Roof Run: jump | `W`, `Space`, or up arrow key |
| Storm Roof Run: hammer repairs | `A`, `S`, `D`, `F` when prompted |
| Storm Roof Run: pause | `Escape` |

## Gameplay

### Village

Explore the lobby and home scenes, talk to NPCs, plant crops on tilled soil, harvest wheat, collect resources, and manage items in the inventory.

Cross east into **Honeywick** to meet its residents and use the market counters: sell wheat at the baker's counter (2 coins each) or buy eggs at the farm stall (2 coins each).

### Day and night

After the birthday opening, the village and home share a nine-minute cycle with 270 seconds of day, 60 of dusk, 150 of night and 60 of dawn. Menus, conversations, transitions and mini-games pause the clock. The home stays bright. Enable **Brighter nights** in the title settings for a lighter village.

Press **E** beside the bed to rest until night or, at night, until morning. Resting at dawn takes you to the following night. Rest leaves crops and the furnace deadline unchanged.

### Milk Moon

Look for the crescent sign in the west meadow at night and offer ripe wheat to begin the rhythm mini-game. Match the incoming directions, hold long notes, and watch the cow's calm meter. Results can award milk and Moon Milk, while wheat is consumed when a run begins. You can sing again during the visit for another wheat per song. Once you return to the village, the cow sleeps until dawn and will be ready again next night.

### Glowing Cave of Cocoa

In the lobby, find the forager west of the house and accept her request. Enter the cave through the north fork, collect cocoa pods within the lantern's light, and recharge or escape as needed. Fireflies and glowing mushrooms help reveal the cave and restore light.

### Storm Roof Run

Dash across village rooftops during a storm. Switch lanes and jump gaps to keep your run going, then hammer each repair prompt with `A`, `S`, `D`, and `F` before its timer runs out. Finishing a run awards wheat seeds for planting back in the village, with better rewards for repairing most of the roofs you attempt.

## Saving

The game stores runtime progress in Unity's `Application.persistentDataPath` as `savefile.json`, with an automatic backup at `savefile.json.bak`.
Version 4 saves track the phase time, day, opening gate, cow visit and night notice in `worldClock`. Version 3 saves start on day 0, 20 seconds into daytime.

If the main save is missing, Play starts a new game with the birthday cutscene. A damaged main save can still recover from the backup. Finishing the opening or pressing Esc marks it as seen.

In the Unity Editor, native Play Mode checks use a separate temporary save path and do not overwrite the player's save file.

## Testing

Run `dotnet run --project Tests/DayNight/DayNight.Tests.csproj` for standalone clock tests. In Unity, open a clean EnterLobby and use the Pipeline script runner with `Tools/CheckDayNight.cs` and entry `CheckDayNight.Run`. For the Play Mode loop, set the Editor SessionState key `Wissgame.TestSavePath` to a fresh temporary JSON path containing `daynight-` before entering Play Mode. Run `Tools/PlayCheckDayNight.cs` with entry `PlayCheckDayNight.Run`. The **Tools/Wissgame/Day-Night** menu provides phase jumps and normal, 10× and 60× speeds.

Run the standalone inventory model checks with .NET 8:

```bash
dotnet run --project Tests/InventoryModel/InventoryModel.Tests.csproj
```

For Unity Play Mode regression checks:

1. Open the project in Unity.
2. Enter Play Mode.
3. Run **Tools > Wissgame > Run Regression Checks**.

Additional editor and scripted acceptance tools are available under `Tools/` and Unity's **Tools/Wissgame** menu, including authoring, checking, and Play Mode tools for Milk Moon, Cocoa Cave, Honeywick, and Storm Roof Run. The `Exports/MilkMoon` folder contains generated screenshots and validation reports.

## Project layout

```text
Assets/
  _Project/
    Scenes/               Village, home, menu and mini-games
    Scripts/              Core, gameplay, UI, ScriptableObjects and Editor tools
    Art/                  Sprites, animations, materials and tilemaps
    Audio/                Music and sound effects
    Data/                 Feature settings, dialogue, manifests and Resources
    Prefabs/              Characters, items and UI
    Settings/             Input, rendering and scene templates
    UI/                   Fonts
  Scripts/                Slot and UIManager
  Prefabs/                Slot and dialogue panel
  Sprites/                External packs and retained art
Tests/
  DayNight/               Standalone clock regression executable
  InventoryModel/         Standalone inventory regression executable
Tools/
  *.cs                    Editor authoring, build, and acceptance utilities
  *.py                    Deterministic asset generation and validation
Exports/
  MilkMoon/               Screenshots and validation reports
```

## Asset notes

Milk Moon, Cocoa Cave, and Storm Roof Run include authored/generated assets and local manifests:

- [Day and night assets](Assets/_Project/Data/DayNight/Assets.md)
- [Milk Moon assets](Assets/_Project/Data/MilkMoon/Assets.md)
- [Cocoa Cave assets](Assets/_Project/Data/CocoaCave/Assets.md)
- [Storm Roof Run assets](Assets/_Project/Data/StormRoofRun/Assets.md)

Existing third-party and example assets may ship with their own license or attribution requirements. Review the asset folders and included license text before redistribution.
