# Gameplay reliability improvements

The runtime keeps the existing script names and Inspector references. Unity 6000.6.0f1 is the project's recorded Editor version.

## Inventory and rewards

- `InventoryModel` stores permanent item IDs, quantities, and slot indices independently of the Canvas hierarchy.
- Inventory initializes 24 slots in the lobby on a fresh start. Repeated loads reuse those slots.
- Adds are atomic: insufficient capacity changes nothing. Existing stacks fill first, up to each item's `maxStack`.
- IDs 1 (egg), 2 (milk), and 3 (wood) retain their authored values; wheat uses ID 4. Do not reuse an ID for another item.
- Inventory views contain UI components only. World pickup colliders and renderers are no longer cloned into UI slots.
- Dragging swaps inventory data and only accepts another slot owned by the same inventory.
- Harvesting awards wheat; a full inventory leaves the mature crop intact.
- Shop slots display their price and expose a `Buy` action. Purchases require an assigned Item and sufficient coins/capacity; coins are charged only after a successful inventory addition. The existing scene contains empty shop placeholders; product selection and prices remain Inspector configuration rather than invented economy data.

## World state and saving

Version 2 JSON saves retain inventory, coins, per-scene player positions, stable camera-boundary IDs, crop stages/timers, removed tree IDs, and remaining world pickups. Versionless saves migrate their lobby position, boundary name, and inventory (quantity defaults to one).

Scene transitions capture the current scene before loading. The session retains other scenes' snapshots. Crop growth uses game time and pauses while its scene is unloaded; offline growth is not implemented.

Disk saves use a temporary file and atomic replacement. The previous valid primary becomes `.bak`; a corrupt primary does not overwrite a valid backup. Loading tries the backup if necessary. If neither existing file can be loaded, automatic writes are disabled for that session to preserve them. Review/move those files explicitly before starting a replacement save.

Trees have authored IDs and cell memberships. Chopping locks until removal completes and grants one drop per tree. New or repainted trees must have their memberships added to `ChoppingSystem.trees`; runtime code intentionally does not flood-fill neighboring trees. The migration authored 18 groups covering the current 51 tree tiles.

## Input and movement

- E chooses the nearest overlapping NPC/door first, otherwise farming. Dialogue retains the interaction focus until closed.
- F chops in the cat's facing direction.
- Menus, dialogue, and transitions block world input.
- Cat movement uses clamped input and Rigidbody2D velocity; diagonal movement is no faster than cardinal movement.
- Bunny movement uses physics updates and contact normals for grounding, including walking off a ledge.
- Chicken forward movement and flaps use Rigidbody2D velocity; its camera follows in LateUpdate.
- Coins update the HUD through events and persist in session/save data.
- Dialogue lines combine text, speaker, and auto-advance in one record. Legacy arrays are migrated safely. Closing the shared panel cancels the active NPC's coroutine.

## Asset maintenance

`Tools > Wissgame > Apply Gameplay Improvements` is an explicit, repeatable migration. It wires wheat, migrates dialogue records, adds missing player components, preserves configured scene overrides, assigns stable boundary IDs, enables shop buttons, adds home saving, and makes the menu the first build scene. It does not run automatically on import.

The Unity Pipeline package was added to support live Editor validation. The migration and check scripts are in `Assets/Editor` and are excluded from player builds.

## Validation

Run the engine-independent inventory checks:

```sh
dotnet run --project Tests/InventoryModel/InventoryModel.Tests.csproj
```

The test project targets .NET 8 and permits newer major runtimes. It checks capacity, stack distribution, atomic failures, swaps, snapshots, repeated restoration, invalid save entries, overflow, and catalog reordering.

In Unity, `Tools > Wissgame > Run Regression Checks` validates the data model, Unity JSON migration, temporary save/backup files, legacy dialogue migration, and required asset wiring. It never reads or writes the player's save.

`GameplayRegressionChecks.StartPlayChecks()` additionally exercises the lobby in Play Mode: fresh slots, repeated loads, swapping, full-inventory harvesting, shared dialogue cancellation, repeated chopping, and world-state save/load. Run this only with an isolated test save. Automated validation sets the Editor SessionState key `Wissgame.TestSavePath` before entering Play Mode; the key is cleared on return to Edit Mode.

For manual acceptance, start a fresh game, collect and rearrange items, harvest with a full inventory, rapidly press F at a tree, close either NPC's dialogue while typing, travel home and back, restart the game, and verify the same items/crops/tree removals remain.

## Results from this implementation

- 15 engine-independent inventory checks passed.
- Unity-native regression checks passed for JSON migration, backups, dialogue records, and asset wiring.
- Play Mode checks passed for initialization, repeated loading, slot swapping, full-inventory harvesting, shared dialogue cancellation, repeated chopping, and world-state restoration.
- Lobby → home → lobby preserved inventory, crops, and removed trees.
- Bunny grounding cleared in midair; the flying minigame had forward Rigidbody2D velocity; coins survived scene changes.
- Inventory layout and stack counts were visually inspected. Test saves were isolated, and the Editor save-path override was cleared afterward.
- The Linux standalone build succeeded with zero errors at `Build/Linux/wissgame` (215,191,348 bytes). Unity reported 972 warnings: 970 from the installed Sentis/AI Inference shaders, one deprecated TextMeshPro shader pragma, and one notice that Pipeline is disabled in player builds. These package warnings remain.
- A 20-second headless startup check used an isolated configuration directory and logged no errors or exceptions. The check was stopped by its timeout; this verifies startup, not standalone rendering or interactive gameplay.
- Unity automatically updated serialized player/graphics settings and URP shader-prefilter metadata during the build. The performance-test package removed its temporary Resources files afterward. The Editor was left in Edit Mode in the lobby, with no dirty scene or test-save override.
