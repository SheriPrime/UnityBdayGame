# Glowing Cave of Cocoa

Start in EnterLobby. Cross the bridge west of the house. The west fork leads to the cow. Follow the north fork to the forager, talk with E, accept with Enter, then approach the lantern at the cave mouth. Use E at the lantern and at the cave exit. Walk over lit pods and sleeping fireflies. The forager offers Warmer hints and an optional extra glint after 45 seconds in Cave settings.

## Scene and save data

The scene uses a 480 × 270 pixel-perfect camera at 16 PPU. Four connected chambers span 64 × 36 units. The scene contains the authored tilemaps, player prefab, transition, HUD, sound sources and pool of sparkles. The Glowing Cave of Cocoa object references all features. Move the pod or mote transforms to tune placement. Keep array indices stable because each index corresponds to a bit in the save file.

Cocoa Pod has item ID 6 and Chocolate has ID 7. The default delivery exchanges ten pods for two Chocolate. Enable Return Raw Pods on the village forager to return two pods instead. Both rewards use the existing inventory. A full bag keeps new pods pending until space opens. Pods and motes stay collected. A single visit earns a warmer thank-you. Each visit begins with full light. The low chime plays on crossing below 25 percent and the edge tint starts below 15 percent.

## Art and sound

Run `python3 Tools/GenerateCocoaCaveAssets.py` from the project root with Pillow, NumPy and FFmpeg. Keep Unity metadata for slicing, sprite IDs and import settings. Run `python3 Tools/ValidateCocoaCaveAssets.py` with ffprobe available. Exact dimensions, frame counts, palette, sample lengths and import categories are in Manifests/ArtManifest.json and Manifests/AudioManifest.json.

| Art | Use |
| --- | --- |
| cave_wall_tiles | 24 tiles of 16 × 16 covering floor, wall faces, overhangs and rubble |
| glow_mushroom_teal, glow_mushroom_lilac | Each has two rows of three 16 × 24 frames for a beacon and a cluster |
| firefly_mote_dormant, spore_particle | Two 8 × 8 frames and one 4 × 4 particle |
| cocoa_pod_cave, glint_pixel | 16 × 16 shell and an independent 2 × 2 glint at half scale by default |
| cat_light_mask, dark_patch, vignette | Bilinear 128 × 128 alpha falloffs. The moving glow uses the same radius as pod visibility |
| cave_mouth, lantern, forager, forager_portrait | Village entrance and text-only encounter |
| ui_light_bar_frame, ui_light_bar_fill, ui_pod_counter_icon, chocolate | Sliced panel, meter, raw and finished inventory icons |

Pixel sprites use point filtering without compression or mipmaps. Gold glints flash above darker steady mushroom caps. Cluster silhouettes and animation distinguish them without hue. The five 48 kHz stereo Vorbis clips cover air and drips, hint loop, pickup, recharge and low light. The completion flourish, UI font, dialog prefab, sparkle pool, unlit sprite material and fade come from Milk Moon.

## Editor checks

Use Unity Pipeline run_script with Tools/PlayCheckCocoaCave.cs and entry CocoaCave.PlayCheckCocoaCave.Loop in EnterLobby Play Mode. Before entering Play Mode set UnityEditor.SessionState key Wissgame.TestSavePath to a fresh file matching /tmp/cocoa-*.json. The check refuses ordinary save paths. It tests dialogue, collision reachability, light, partial progress, delivery, reload and free exploration, and samples five seconds of editor performance.

Tools/AuthorCocoaCave.cs is the original scene authoring script. Its Author method replaces the cave scene and updates village references. Save any hand-authored changes separately before regenerating. Opening CocoaCave directly in Play Mode uses a temporary preview save.
