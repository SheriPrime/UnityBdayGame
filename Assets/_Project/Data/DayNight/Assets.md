# Day and night assets

[GenerateDayNightAssets.py](../../../../Tools/GenerateDayNightAssets.py) draws the sprites from geometric primitives and synthesizes stereo 48 kHz Ogg Vorbis audio from oscillators and seeded noise. No external recordings or sprite downloads are required. The village also reuses the project's Milk Moon awake cow and sparkle sprites, Fern dialogue, modal UI and scene wipe.

The [art manifest](Manifests/ArtManifest.json) records the eight palette colors, dimensions, frames and alpha modes. Sprites use point filtering and 16 pixels per unit. The sleeping cow has two 64 × 40 poses. The window strip has three 16 × 16 panes. The remaining textures are the crescent sign, bulb and radial light cookie. The [audio manifest](Manifests/AudioManifest.json) lists sample counts and loop flags for the day and night beds, cow hum, arrival and rest sounds.

## Recreate and check

With Pillow, NumPy and SoundFile installed, run these from the repository root.

```sh
python3 Tools/GenerateDayNightAssets.py
python3 Tools/ValidateDayNightAssets.py
```

Save any scene edits first. With only EnterLobby open in Unity Edit Mode, run the following through the Unity Pipeline CLI. Authoring saves both EnterLobby and home. The second command checks scene wiring and samples the normal and brighter lighting curves.

```sh
unity command run_script --file Tools/AuthorDayNight.cs --entry AuthorDayNight.Run --timeout_ms 60000
unity command run_script --file Tools/CheckDayNight.cs --entry CheckDayNight.Run --timeout_ms 60000
```
