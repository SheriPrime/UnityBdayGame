# Milk Moon implementation

Milk Moon is a cozy, no-fail rhythm visit integrated into the existing village. The implementation follows `Milk Moon Implementation Specification.md` and uses the supplied gameplay mockup's composition with native pixel sprites and the project's existing pixel font.

## Play

In `Assets/Scenes/EnterLobby.unity`, approach the cow at `(5, -1)` and press **E**. Choose 1–3 harvested wheat, then **Feed and sing**. Match **WASD** or **arrow keys** to the four rings. Hold long notes, or enable Tap-only in Settings. **Esc** pauses; **Enter** can skip the four-second celebration. Every completed song gives at least one Milk. Calm 95 or higher also earns Moon Milk.

Menus support Tab/Shift+Tab or Up/Down, Enter/Space, Left/Right for values, and Esc. Music, soft-note and ambience sliders also support pointer dragging. Relaxed timing and Tap-only apply to the next song; volume and Reduce glow apply immediately.

Open `Assets/MilkMoon/Scenes/MilkMoon.unity` directly for an unpaid Editor preview. Direct previews use a temporary save, including when returning to the village. Regular village entry uses the existing save. Tests also select their own isolated saves.

## Included features

| Area | Implementation |
| --- | --- |
| Entry | Existing Wheat ID 4 and Milk ID 2; atomic payment; 1–3 wheat stepper; friendly zero-wheat prompt; existing LevelLoader fade; cow return anchor. |
| Rhythm | Deterministic 80-second, 70-head chart with six holds; DSP scheduling; rising-edge logical directions; calibrated clock adapter; normal/relaxed windows; independent half-weight tails; Tap-only equivalent scoring. |
| Feedback | Pooled curved fireflies, arrow shapes, hit text, particles and ring ripples; calm/combos; larger final-phrase notes; no negative wrong-key penalties. |
| Meadow | 480×270, 16 PPU pixel-perfect camera; layered sky/hills, twinkling stars, swaying grass, glowing ambient fireflies, animated cow, moon and bucket. |
| Audio | Four aligned 80-second layers, direction chimes, soft Miss, hold loop, ambience and celebration cues; separate volume controls; paused DSP transport and sources. |
| Accessibility | Keyboard menus, gold focus border, Reduce glow, Relaxed timing, Tap-only, persistent preferences and focus-loss pause. |
| Rewards | Unrounded thresholds; Milk and Moon Milk ID 5; idempotent completion; durable pending-item queue; partial delivery; interrupted-run refund; restart/result recovery; paid retry. |
| Save integration | Save schema v3 retains legacy/v2 migration, existing world snapshots, atomic writes and backups; return applied after village restoration; inventory space changes retry queued delivery. |

P2 metronome calibration UI is not included. The persisted clamped offset and clock sign are supported and tested.

## Reproduction

Run Unity tools against this project with the installed Unity CLI and Unity **6000.6.0f1**. The following are explicit Editor commands, not runtime dependencies:

```sh
unity command run_script --file Tools/CheckMilkMoon.cs --entry CheckMilkMoon.Core --caller plugin --skill unity-pipeline
unity command run_script --file Tools/CheckMilkMoon.cs --entry CheckMilkMoon.Persistence --caller plugin --skill unity-pipeline
dotnet run --project Tests/InventoryModel/InventoryModel.Tests.csproj
python3 Tools/ValidateMilkMoonAssets.py
```

The asset validator requires Pillow, NumPy and SoundFile. `Tools/GenerateMilkMoonAssets.py` regenerates the authored art/audio; `Tools/BuildMilkMoon.cs` imports, slices and wires the scene through Unity APIs. Run its `BuildMilkMoon.Build` entry from the saved village scene outside Play Mode. It deliberately replaces only the authored Milk Moon scene/menu assets and updates the existing village cow and catalogs.

For the integration test, start Play Mode in EnterLobby with an explicit `Wissgame.TestSavePath` SessionState override containing `milkmoon`, then run `Tools/PlayCheckMilkMoon.cs`, entry `PlayCheckMilkMoon.Loop`. It advances the transport to exercise finalization without waiting through two songs; it is not the real-time audio/performance test. `GameplayRegressionChecks.StartPlayChecks()` separately verifies harvesting, dialogue, chopping and world save restoration in an isolated village.

The development-player `--milkmoon-verify` option runs a real-time deterministic input trace targeting Perfect hits after a 10-second warmup, then a 30-second stress case with all 24 gameplay fireflies, 40 stars, 16 ambient fireflies, 80 particles and four hit texts. It writes `milkmoon-performance.json` under its persistent-data directory and exits. Launch with an isolated `XDG_CONFIG_HOME`; never use a real player profile for automation. Without that argument the runner is dormant.

## Acceptance record — 2026-12-13

Evidence and final measurements are recorded in `Exports/MilkMoon/`. An exported screenshot may be scaled by the capture tool; output dimensions alone are not proof of the actual rendering resolution. Dedicated viewport checks record the live dimensions separately.

| Criterion | Status and evidence |
| --- | --- |
| Scoring, holds, balance, boundaries | Pass: 136 deterministic core assertions, including normal/relaxed boundaries, holds, pause release, Tap-only, 1/2/3 wheat balance, no-input, reward thresholds and exact Bezier arrival. |
| Persistence and recovery | Pass: 10 isolated assertions, including duplicate completion, result/pending reload, interrupted refund, intentional cancellation and failed/retried save. The deliberate failed-save test emits one expected `Save failed; previous save was retained` error. |
| Inventory and existing world | Pass: 15 inventory checks; existing Play Mode regression checks pass, including full-bag wheat retention, harvesting, chopping, dialogue and save/load restoration. |
| Paid scene loop | Pass (rerun December 13): zero-wheat prompt, paid entry, pre-roll pause/resume, accelerated no-input finale/result, paid retry, retained rewards, no-wheat retry, return anchor, full bag and partial Moon Milk delivery. |
| Assets | Pass: 33 textures plus 24 decoded audio clips validated for dimensions, palette, alpha, slicing, duration and peaks. |
| Visual review | Native 480×270, 1920×1080, 1920×1200 and 2560×1080 viewports inspected; letterboxing and integer canvas scales confirmed. Village cow visibility and placement verified. Two review passes completed; text spacing, grass/HUD overlap, button tint, focus border and ambient glow corrected. Final viewport captures are retained with the evidence. |
| Standalone build/performance | Linux development build succeeds; full standalone song/stress and return run completed. Measurements appear below. Intel/Iris Xe baseline certification remains pending on that specified hardware. |
| Settings/clock | Pass: slider callbacks, immediate mute, deferred timing/Tap-only, ±100 ms offset sign, pre-roll plus three active pauses and visible focus. Audio pause checks allow the audio thread to process its next buffer before checking the frozen sample cursor. |
| Physical input/output latency | Not certified: deterministic timing tests do not measure keyboard hardware, display scanout or speaker latency. A physical keyboard-only end-to-end audit and external audio/display timing capture remain manual acceptance work. |

Generated audio/visual source and provenance are in `Assets/MilkMoon/ASSETS.md` and the two manifests under `Assets/MilkMoon/Data/`.

## Final standalone evidence

The Linux x86_64 development build completed with zero errors. Its 1,252 warnings comprise 1,251 warnings from existing shader packages and one warning that Pipeline remote control is disabled in player builds; none names Milk Moon source. The complete report is `Exports/MilkMoon/build-report.json`.

The final 1920×1080 Vulkan run used an AMD Ryzen 5 7430U / Radeon RADV RENOIR laptop with 15,380 MB reported RAM, Arch Linux and Unity 6000.6.0f1. VSync was disabled and frame rate uncapped. After ten seconds of warmup, the song's CPU/GPU 95th-percentile frame times were **7.18 / 1.00 ms**; the maximum-pool stress case measured **3.07 / 0.66 ms**. Scoped gameplay updates and the stress loop recorded **zero managed allocation bytes**. Whole-player counters still recorded small allocations outside those scopes.

The real-time trace resolved all 70 heads: 69 Perfect and one Miss, reaching 100 calm, 3 Milk and 1 Moon Milk, then returning to EnterLobby. This is not an all-Perfect live-play claim; deterministic core fixtures separately pass all-Perfect scoring. Worst observed frames were approximately 244 ms, and sampled audio-source cursor skew reached one 1,024-sample buffer (21.33 ms). These observations prevent certification of stall-free playback or physical audiovisual latency. Intel/Iris Xe baseline testing, physical keyboard-only auditing and an external timing capture remain pending. See `performance.json`, `standalone-final.log`, `control-checks.json` and `integration-checks.json` in the evidence folder.
