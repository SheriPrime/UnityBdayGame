# Sunrise Nest

The coop uses 16 pixels per unit on a 480 × 270 fixed camera. Dark brown outlines, straw, warm wood and cream match the village. Morning blue, tin and pale glass distinguish the sky and puzzle pieces. The HUD uses the shared Milk Moon card and font. The coop cat prefab uses the village animation controller and movement script.

## Reproduce the assets

From the project root, run `python3 Tools/GenerateSunriseNestAssets.py` with Pillow, NumPy and SoundFile installed. This creates the PNG sheets in Art, 48 kHz stereo Vorbis clips in Audio and the two manifests in Data. The generator uses seeded randomness and stable Ogg stream identifiers. Run `python3 Tools/ValidateSunriseNestAssets.py` to check dimensions, palette, opacity, decoded sample counts and levels. The additive Sunbeam shader and material live alongside the textures.

## Authoring

Open [SunriseNest.unity](Scenes/SunriseNest.unity) and select **Sunrise Nest** in the Hierarchy. Its Inspector has three round buttons. The buttons change the saved Scene view preview. Playing starts at Round 1.

- Under **Rounds**, keep the mirrors and water jars on the shelves above the floor. The player moves them in Play Mode. You can move nests and the hay bale directly. Their child art, interaction triggers and colliders travel with them. Set a mirror’s **Start Step** from 0–23. Click the round button again to retrace the beam from the updated positions.
- Under **Coop**, the window contains the beam origin, sun, sky and frame. The hen and room are separate objects. Move **CoopCat** to change the spawn point.
- **Gameplay HUD** is a world-space canvas aligned to the room at 16 pixels per unit. **Light and effects** holds the beam, dust, feather, assist and shadow renderers. **Music and sounds** holds the audio sources. Play Mode updates these saved objects.
- The three Round assets in Data hold timing, optical parameters, cloud events and warmth rates. Geometry comes from the scene. The original authoring defaults are only used by the one-time migration tool in Tools/AuthorSunriseNest.cs. It skips an already authored scene.

Each 15° turn changes reflection direction by 30°. A single continuous sweep eventually sends the beam beyond the usable mirror angles. The incoming light therefore moves back and forth across a 2° range, with 14°, 20° and 26° of travel budget respectively. Slower sun scales travel to 60 percent. Longer rounds stretch the time over which the sun moves. Each round starts with an empty floor. All eggs need continuous light for one shared three-second exposure. Clouds slow the hold. A partial route resets it.

## Verification

- Run `dotnet run --project Tests/SunriseNest` for the pure beam tests.
- In Edit Mode with EnterLobby active, run `SunriseNest.CheckSunriseNest.Run` from `Tools/CheckSunriseNest.cs`. The test checks the empty floor and limited supply, then uses test placements and searches mirror angles. It verifies simultaneous illumination every 20 ms through all four timing presets.
- Before entering Play Mode, set the Unity Editor session key `Wissgame.TestSavePath` to a new temporary path beginning with `/tmp/wiss-sunrise-`. Run `SunriseNest.PlayCheckSunriseNest.Run` from `Tools/PlayCheckSunriseNest.cs` in EnterLobby. It positions the cat at the hen and mirrors, exercises the actual triggers and turn actions, and checks hatching, replay and inventory on return. Read the `Wissgame.SunriseCheck` SessionState string for the result. The editor clears the temporary save override on leaving Play Mode.
