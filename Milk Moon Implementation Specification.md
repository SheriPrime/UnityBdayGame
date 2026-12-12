# Milk Moon: Implementation Specification

Wiss: A Recipe for Friends | Gameplay increment: cow rhythm scene | Hand-off document for an implementation agent

## 1. Purpose and how to use this document

Milk Moon is a self-contained night-time scene in Wiss. The player feeds the cow ripe wheat in the village, then hums her a lullaby by pressing arrow or WASD keys in time with fireflies. A calm meter drives the whole scene's look and sound. Every completed song earns milk; a calmer cow gives a fuller bucket.

Rules for the implementing agent:

- Implement every item marked P0 and P1. P2 items are optional and may be built after the required pass.
- Follow Section 2 (theme) for every asset, string and behaviour. If any choice conflicts with the theme, the theme wins.
- Before coding, inspect the repo (Unity project, C#). Reuse existing code and do not duplicate it: Door.cs, IInteractable.cs, PlayerInteraction.cs, PlayerItemCollector.cs, TilemapFarming.cs, CropDefinition.cs, the scene fade/transition code and the inventory.
- Visual reference: [Milk Moon gameplay.png](<Milk Moon gameplay.png>), supplied locally at **1920x1080**. This image replaces the external artifact link. Section 9 maps it to the 480x270 game frame and records deliberate safe-area adjustments. Its smooth/vector-like edges and typography are composition references, not permission to abandon pixel art. The displayed 62% calm, combo x12, and Perfect feedback are placeholders.
- Revision baseline: reviewed against the current repository on 2026-12-10. This document specifies work; it does not claim that the scene or acceptance tests have been implemented. P0 and P1 are both required for this handoff; P2 is optional.

## 2. Game theme (must be followed)

Theme: a cozy, warm, bakery-inspired 2D village about helping neighbours. No combat. No fail state.

Hard rules:

1. No fail state, no game over, no health, no loss when time runs out. Poor play gives less milk, never a loss. The player can always retry or leave.
2. No violence, scary imagery, blood, harsh sounds or red warning flashes. Misses are soft and quiet.
3. All text is kind, short and encouraging. Address the player directly or gently describe the cow (“Nice and calm”, “She is dozing off”). Never use sarcasm or negative labels such as “Fail” or “Bad”.
4. Pixel art only: author at the native pixel resolution, use PPU 16 and integer screen scaling, and match the existing 16x16 tiles and 48x48 cat cells. Particles and UI sprites may have the smaller dimensions explicitly listed in Section 10; a 16 px tile grid does not require every sprite to be a multiple of 16. No antialiasing or continuous gradients inside ordinary sprites. Only the named sky and glow textures may use soft gradients; the calm bar uses discrete palette-colour bands.
5. Colour palette. Use only these colours for ordinary sprites; alpha and gradient exceptions are defined in Section 10:
   - Wiss base: Chocolate #4A2F27, Butter #F2C14E, Meadow #8DB580, Strawberry #E56B7F, Cream #FFF8EE, Pale butter #F9E3B4, Deep gold #C99A2E, Soft brown #7A5A4E.
   - Outline: Cat purple #5C4E92, sampled from opaque outline pixels in Assets/Sprites/Character/Cat/Basic Charakter Spritesheet.png.
   - Night extensions: Night navy #0F1B3D, Dusk indigo #2A2F6B, Dusk violet #5A3E78, Moon cream #FFF3C4, Firefly #FFF3A0, Night meadow #2F6B5A, Far hill #24485A, Night grass #3E8A6B.
6. Mood: sleepy, magical, mesmerising. Light, soft, slow motion and gentle sound. Nothing flashes faster than 3 times per second.
7. The scene must visibly and audibly become calmer and brighter as the calm meter rises.
8. The cow is friendly and sleepy, never angry. She is restless (fidgets, eyes open) at low calm and dozing at high calm.
9. Typography: one pixel font with an open licence (suggested: Pixelify Sans) or the font already used in the repo. Cream text on dark backgrounds; Chocolate text on cream cards and strawberry buttons for legibility. Butter is allowed for headings and feedback. Record the font source/licence in the asset manifest.

## 3. Feature list

Priority: P0 is the core loop, P1 is the required completeness/accessibility pass, P2 is optional polish. Implement all P0 and P1 items.

### 3.1 Entry from the village

- F1 (P0) The village cow is an IInteractable. Pressing E near her shows a short prompt: “She seems restless. Feed her ripe wheat?”
- F2 (P0) Feeding: the player chooses 1 to 3 ripe wheat from the inventory (stepper UI, cream card, strawberry confirm button). The wheat is consumed. With no wheat the cow says “She is hungry. Bring some ripe wheat.” and the scene does not start.
- F3 (P0) Starting calm = 10 + 5 x wheat fed (so 15, 20 or 25).
- F4 (P0, existing prerequisite to verify) TilemapFarming.TryInteract already awards harvested wheat through InventoryController.AddItem and keeps a mature crop when inventory is full. Reuse Wheat ID 4 and its existing prefab; do not add a second harvesting path or duplicate Wheat. Reuse Milk ID 2. Planks already drop as pickups handled by PlayerItemCollector.
- F5 (P0) Load through the existing LevelLoader fade and add MilkMoon to Build Settings. Pass runId, wheatFed, returnScene and returnSpawnPoint through MilkMoonSession; persist the corresponding run record in the existing save data before travel (Section 12).

### 3.2 Scene presentation

- F6 (P0) Layered night scene: sky gradient, stars, moon with glow and craters, far hill, near hill, grass blades, ambient fireflies, cow, four note rings, HUD (Section 9).
- F7 (P0) Pixel Perfect camera, 480x270 reference resolution, PPU 16.
- F8 (P1) Stars twinkle slowly (3-frame loop, each star offset in time). Grass sways gently.
- F9 (P1) Eight tiny ambient fireflies drift with a soft glow; they are decorative and rise to 16 with calm.

### 3.3 Rhythm gameplay

- F10 (P0) Four directions: Up, Down, Left, Right. Arrow keys and WASD both work.
- F11 (P0) Firefly notes travel along a curved path from a spawn point to a note ring and arrive exactly on the beat.
- F12 (P0) Three head grades: Perfect within ±70 ms, Good within ±150 ms, Miss after +150 ms. Relaxed multiplies both windows by 1.5. Presses outside the active window are ignored; only an unhit note expiring causes a Miss.
- F13 (P0) Wrong-direction presses are ignored with no penalty.
- F14 (P0) Every note and grade has gentle feedback (Section 7).
- F15 (P0) Calm meter and combo counter (Section 6).
- F16 (P1) Long notes: hold through the end for a Perfect tail, or release near the end for a timed tail. An early release gives a Good tail without a deduction. Each tail resolves once; Section 5.3 defines all edge cases.
- F17 (P1) Tutorial: the first 15 seconds use one direction at a time at a slow pace with the on-screen hint “Press the matching key when a firefly reaches its ring.”
- F18 (P0) Difficulty ramp: more simultaneous fireflies and a slightly faster approach later, never abrupt (Section 5.4).
- F19 (P0) Song data lives in a ScriptableObject so new songs need no code.
- F20 (P1) Pause with Esc: dims the scene and offers Resume, Sing again, Back to village. The DSP clock and audio pause correctly.

### 3.4 Calm-driven world

- F21 (P0) Calm 0 to 100 drives sky colour, star count, moon glow, ambient fireflies, grass sway, cow state and music layers (Section 8).
- F22 (P0) First upward crossing of each tier threshold (30, 55, 80) per run plays a soft chime and gentle meadow glow ripple. Downward crossings update the atmosphere/music without a chime; recrossing does not retrigger it. Reduce glow suppresses the ripple.
- F23 (P1) Cow state: Restless below 34, Settled 34 to 66, Sleepy above 66.

### 3.5 Finale and reward

- F24 (P0) SongTime 72–80 is a playable slow final phrase with fewer, larger fireflies. Judging remains active through every note deadline.
- F25 (P0) After the song and all judgements resolve, lock the score and earned reward, then play a separate 4-second celebration: fireflies spiral slowly around the moon, the cow sighs and settles, and milk fills the bucket. No scoring occurs during this celebration. Enter may skip to Result without changing rewards.
- F26 (P0) Rewards use unrounded final calm: [75,100] gives 3 Milk; [45,75) gives 2 Milk; [0,45) gives 1 Milk plus an offer to sing again. Every completed run earns at least 1 Milk. There is no reward for an unfinished song; leaving/restarting is never labelled a failure.
- F27 (P1) Final calm 95 or more also gives 1 Moon Milk (a rare ingredient item for the bakery).
- F28 (P0) Result panel: cream card, cow portrait, milk count, max combo, kind message, and Sing again / Back to village. Completed rewards are secured before either action. Sing again starts a new run with 1 wheat and calm 15; with no wheat, return kindly to the cow. Pause-menu Sing again follows the same cost but abandons the unfinished run without granting milk.
- F29 (P0) Return through the fade, restore the village save, then apply the cow return spawn once and deliver pending milk. Full inventory retains earned items in the save until space is available. Section 12 defines exactly-once delivery, retries and restart recovery.

### 3.6 Settings and accessibility

- F30 (P1) Reduce glow option: removes pulses and spiral flicker, keeps colours.
- F31 (P1) Relaxed timing option: hit windows x1.5.
- F32 (P1) Tap-only option: long notes become taps with their full head-plus-tail scoring budget; successful heads automatically earn a half-weight tail of the same grade. A missed head earns no tail. Accessibility options never reduce reward thresholds or maximum obtainable calm.
- F33 (P2) Latency calibration: tap along 8 beats, store the average offset in PlayerPrefs (mm\_offset\_ms).
- F34 (P1) Volume sliders for music, SFX and ambience (PlayerPrefs).
- F35 (P0) Notes are identified by position and arrow shape, never by colour alone.

## 4. Architecture

Unity 2D, C#, namespace MilkMoon, folder Assets/MilkMoon/ (Scripts, Data, Prefabs, Art, Audio, Scenes). Match the repo's input approach (legacy Input.GetKeyDown) unless the repo has migrated.

- MilkMoonGameManager: Intro → Playing (including the final phrase) → Resolving → Finale → Result, plus Paused retaining the previous state. Starts the conductor, owns references, and finalizes each run once. Resolving lets outstanding windows close without spawning additional notes.
- SongPattern (ScriptableObject): see Section 5.
- RhythmConductor: one DSP-based transport, exposing a single frame-sampled SongTime for movement, input and expiration.
- NoteSpawner: pools and spawns fireflies from the pattern.
- Firefly: moves along a path and holds its judgement state.
- NoteSpot: one per direction. Plays pulse and hit ripple, shows arrow and key label.
- HitJudge: reads input and judges the oldest active firefly per direction.
- CalmMeter: value 0 to 100, events OnCalmChanged(float) and OnTierChanged(int).
- ComboCounter: combo and max combo.
- SceneAtmosphere: maps smoothed calm to visuals.
- CowController: Animator states Restless, Settled, Sleepy, Sigh, Lie.
- MusicLayerMixer: layer volumes by tier with 1.5 s fades.
- HudController: calm bar, percent, combo, hit text, hint, tier captions, bucket.
- BucketController: fill sprites and glow.
- FinaleController: spiral and sigh sequence.
- ResultPanel and MilkMoonRewards: result UI and inventory grants.
- MilkMoonSession (static): in = runId, wheatFed, returnScene, returnSpawnPoint; out = milkEarned, moonMilk, finalCalm, maxCombo. This is a scene handoff cache, not the durable reward authority. The existing SaveData/GameSession owns run and pending-item records (Section 12).
- CowInteractable (village scene): IInteractable implementation and feeding UI.
- MilkMoonSettings: PlayerPrefs for options.
- AudioFeedback: per-direction note SFX with small pitch variation.

## 5. Rhythm system

### 5.1 Clock and pause

- Show “Hum her a lullaby.” for a 3-second Intro. Schedule audio during its last second: songStartDsp = AudioSettings.dspTime + pattern.leadInSeconds (default 1.0). Song time zero is the end of Intro. Spawning may run during negative SongTime so early approaches are visible; do not judge input until Playing.
- TransportTime = dspTime - songStartDsp. SongTime = TransportTime - offsetMs / 1000. Sample once per Update and pass that value to spawning, motion, key processing and expiry. Never use Time.time or coroutines for rhythm timing. Positive offset delays the judged/visual timeline relative to audio. Calibration defaults to zero, is bounded to ±150 ms, and never changes rewards or tempo.
- Schedule all four music layers at the same songStartDsp, including currently silent layers. Layer-volume changes never restart clips. Play the 80-second music once per run; ambience may loop. Keep source and transport precision as double until calculating small local deltas.
- At TransportTime >= durationSeconds, enter Resolving and keep sampling SongTime for any outstanding windows/tails. Enter Finale only when the audio duration has elapsed and every head/tail has resolved; the demo's final timing margin normally makes this immediate. Freeze scoring there, before celebration. A custom song must likewise leave room for its last tail/window or explicitly allow this brief resolving interval.
- Pause stops progression of transport, Intro, notes, holds, atmosphere, feedback and celebration. It pauses all Milk Moon audio, including ambience/SFX, and disables judging. A dim overlay remains interactive using unscaled UI time. Returning from focus loss stays paused until Resume; do not automatically resume.
- If paused before audio starts: cancel pending scheduled playback, retain the remaining pre-roll and Intro time, then schedule every layer together for the remaining delay on Resume. If audio has started: pause sources at their current sample positions, then unpause together and shift songStartDsp by the elapsed DSP pause interval. Track whether the DSP clock itself advanced; never add a wall-clock pause interval when DSP was already frozen. Time.timeScale alone is not an audio pause implementation.
- Resume preserves the pre-pause SongTime; discard key transitions recorded while the overlay was open. Consume the Resume/close key for that frame. For a hold active at pause: if its logical direction is still down on Resume, continue it; otherwise resolve its tail as Good at the frozen song time, without a Miss or combo reset. Pause duration never counts against it.
- Test pre-roll, active playback, holds, final phrase and celebration separately. Returning/retrying must stop old sources and clear their scheduled playback before creating a new run.

### 5.2 SongPattern ScriptableObject

- Fields: songId, displayName, bpm (72), beatsPerBar (4), durationSeconds (80), leadInSeconds (1.0), approachSeconds (1.6), AudioClip\[\] layers (base, pad, bass, chimes), List\<NoteEvent> notes, finaleStartSeconds (72).
- Store the tutorial/phase boundaries and approach ramp points in the SongPattern as serialized configuration as well. Section 5.4's times, counts and limits describe the demo song; another song supplies its own phase data without changing code. Generic validation uses that song's duration and timing windows; exact demo-count/balance checks apply only to the demo asset.
- NoteEvent: float hitTime, Direction dir (Up, Down, Left, Right), float holdSeconds (0 for a tap), float curveBend (-1 to 1), SpawnEdge spawnEdge (Top, Left, Right, Bottom, Moon).
- Add a context menu “Generate demo pattern”. The first song has exactly 64 taps and 6 holds (70 heads) over 80 s, quantised from integer eighth-note indices: hitTime = index * 60 / bpm / 2, rather than repeatedly adding rounded 0.4167 values. Hold durations are also whole eighth notes.
- Generate deterministically with a recorded seed. Phase head counts: 8 tutorial taps, 32 middle heads (4 holds), 22 late heads (2 holds), 8 final-phrase taps. Tutorial hits are at beats 2,4,...,16 (1.6667–13.3333 s), all Up; introduce the other directions after the tutorial. Final taps are beats 87–94 (72.5–78.3333 s), one per beat. Spread middle/late heads across their phases subject to the constraints below. The holds are sorted head indices 12,16,24,30,42,55 (one-based), each lasting one beat; all other heads are taps.
- Validate before play: finite positive BPM/duration/approach, valid enum values, sorted stable note order, nonnegative hit times, curveBend in [-1,1], all head and tail times at or before eighth-note index 191 (79.583333... s) for this song, correct counts, no illegal direction overlap, and the pool/press limits in Section 5.4. Each note has a stable index for exactly-once judgement. A validation error must be reported in the Editor, not consume the player's wheat.

### 5.3 Judging and logical input

- Normal windows: perfectWindow = 0.070 s and goodWindow = 0.150 s. Relaxed: 0.105 s and 0.225 s. Snapshot timing mode, Tap-only and calibration offset when a run starts; changes in Pause apply to the next run and are labelled accordingly.
- At the frame's sampled SongTime, expire heads with now > hitTime + goodWindow. Then, for each new logical-direction press, select the earliest remaining head of that direction satisfying abs(now - hitTime) <= goodWindow. Perfect includes equality at perfectWindow; Good includes equality at goodWindow. If none qualifies, do nothing. A head can resolve only once; a press can resolve at most one head. Expired notes cannot block later valid notes.
- Logical directions combine aliases with OR: Up = W or UpArrow, etc. A press is an up-to-down transition of that logical direction; release is down-to-up. Pressing the second alias while the first is held produces no second press; releasing one alias while the other remains held does not release a hold. Re-arm only when both aliases are up. No key-repeat scoring, input cooldown, wrong-key penalty or anti-mashing deduction.
- A Miss applies only to an unhit head whose window expires. Pressing too early, too late or in another direction does not create another Miss. Continuous holding cannot hit later heads automatically.
- Holds: a successful head opens one tail judgement at endTime = hitTime + holdSeconds. Remaining held through endTime auto-resolves a Perfect tail, so never releasing cannot leave a note stuck. A release before endTime but within perfectWindow earns Perfect; within goodWindow earns Good; an earlier release also earns Good, gently fades the remaining trail and closes the hold. Tail grade is independent of head grade. There is no negative tail score or tail Miss. After a tail resolves, later releases are ignored.
- A missed hold head has no active tail and earns no tail reward. On a frame that passes endTime, an already-held unresolved tail is completed before processing that frame's release. Changing aliases without the logical direction becoming up preserves the hold.
- Tap-only: a successful hold head immediately grants its head grade plus a half-weight tail of the same grade, once; hide the hold instruction and sustained trail. A missed head has no tail. Both modes offer 73 total scoring weights and the same maximum score. Tail results never change combo.
- Input is routed exclusively to the active gameplay or menu context. The E press that opens feeding, confirm that begins a song, and keys that close a menu cannot also hit notes or interact with the village.

### 5.4 Difficulty ramp

- Tutorial (head time < 15 s): one Up tap every 2 beats, approach 1.8 s. Two successive Up approaches briefly overlap, but no other direction is introduced during this phase.
- Middle (15 <= head time < 50 s): at most 2 head onsets in any half-open beat-length interval; nominal approach 1.6 s.
- Late (50 <= head time < 72 s): at most 3 approaching/held gameplay notes visible simultaneously; nominal approach 1.4 s.
- Final phrase (72 <= head time < 80 s): the 8 slow taps defined in Section 5.2; large fireflies; approach 1.8 s. This is still Playing, not the celebration.
- Interpolate approach from 1.8 to 1.6 over head times 15–19, 1.6 to 1.4 over 50–54, and 1.4 to 1.8 over 68–72. Compute and store each note's approach from its hitTime; do not change it in flight. Validate overlap using these actual approaches.
- Never put heads of the same direction less than 0.5 s apart. This exceeds the combined Relaxed head windows (0.45 s) and leaves a release/re-arm gap. A hold occupies its direction until its scheduled end even if the player releases early; the next same-direction head must be at least 0.5 s after that end.
- Never require more than 2 concurrent pressed directions, counting held notes and new heads together. Across the whole chart allow at most 3 approaching/held gameplay notes simultaneously. Miss fade-outs and hit particles are decorative and do not count toward that limit, but do count toward pool sizing.

### 5.5 Firefly movement

- Quadratic Bezier from spawn S to ring centre R: C = midpoint(S,R) + normalizedPerpendicular(R-S) * curveBend * 3 world units. Handle a degenerate S == R without NaNs.
- rawT = (SongTime - (hitTime - approachSeconds)) / approachSeconds. For 0 <= rawT <= 1, use t = clamp01(rawT) and B(t) = (1-t)^2*S + 2*(1-t)*t*C + t^2*R. No easing is necessary. Bob perpendicular to the path by 0.15 * sin(2*pi*1.2*(SongTime-hitTime)) * sin(pi*t); explicitly set position = R at t = 1. Both bob endpoints are zero, so arrival stays on the ring.
- After arrival, use an explicit continuation rather than clamping to R: position = R + 2*(R-C)/approachSeconds * (SongTime-hitTime), with velocity capped to 4 world units/s. Continue through the late-hit window. If missed, fade from the window's expiry for 1 second along this continuation, then return to the pool. A late successful hit absorbs toward R without changing its grade.
- On hit: pooled sparkles absorb into the ring. Hold heads remain anchored at the ring with a shrinking trail until their tail resolves. Spawn points are off-screen top/left/right/bottom, with the moon used for some Up notes. Direction and arrow shape identify the destination regardless of spawn edge.
- Pool 24 gameplay fireflies, plus separate pools for ambient fireflies, particles and up to 4 hit texts. Chart validation and a stress test must establish that no gameplay note can be silently dropped due to exhaustion.

## 6. Scoring, calm and combo

- Calm starts at 10 + 5 * wheatFed (15, 20 or 25). Tunable default head gains: Perfect +1.20, Good +0.50, Miss -0.30. Clamp after each judgement to [0,100]. A successful long-note tail gives half its grade: Perfect +0.60, Good +0.25. Skipped tails give zero and never deduct calm.
- Balance baseline is **1 wheat**. A typical run should finish near 75–80; extra wheat deliberately improves the result by about 5 or 10 points until clamping. The deterministic fixture repeats the ordered head grades [Perfect, Perfect, Good, Perfect, Good, Perfect, Perfect, Good, Perfect, Miss] seven times: 42 Perfect, 21 Good and 7 Miss heads. With Section 5.2's hold indices, hold heads comprise 4 Perfect, 1 Good and 1 Miss; resolve successful tails with matching grades. Gain = 42*1.2 + 21*0.5 - 7*0.3 + 4*0.6 + 1*0.25 = 61.45. Final calm is 76.45 / 81.45 / 86.45 for 1 / 2 / 3 wheat. This ordering never reaches the lower clamp.
- All Perfect earns 70*1.2 + 6*0.6 = 87.6 before clamping: every entry amount can reach 100. With 1 wheat and the authored final phrase, the cap is reached in the final phrase; 2 or 3 wheat can reach it earlier. Do not promise identical cap timing for every starting calm. Tap-only yields the same totals for the fixture and all-Perfect run.
- A no-input run has 70 head Misses and no tail judgements, ending at 0 / 0 / 4 for 1 / 2 / 3 wheat and earning 1 Milk. A missed tail never creates a second deduction.
- Rapid tapping is allowed. Because wrong/early presses are free, there is **no guarantee that random mashing ends below 45**. Replace that target with deterministic robustness tests: unmatched presses do not change calm, simultaneous aliases do not duplicate scores, a held direction does not auto-hit new heads, and each chart event resolves at most once. A dense all-direction tapping trace may earn Good hits and milk; this is acceptable in a cozy game.
- Combo increases once per successful head and resets once per missed head. Tails do not alter it; maximum combo is 70 for the demo song. Combo has no multiplier or extra penalty. Record max combo independently of the current combo.
- HUD percent rounds calm and bar fill eases over 0.3 s; reward and tier decisions always use the unrounded value. Tiers are [0,30), [30,55), [55,80), [80,100]. Cow thresholds remain separate as specified in Section 8.

## 7. Feedback

- Perfect: the ring flares to a 55% Butter fill with a cream outline. Two ripple rings expand to the radii in Section 9 over 0.6 s, floating text “Perfect!” in Butter rises 12 reference pixels over 0.7 s, with 6–10 sparkles and the configured note SFX level. Coalesce rapid ring/tier pulses so no area flashes more than 3 times per second; Reduce glow removes luminance pulses and expanding glow while retaining static rings, text and arrow feedback.
- Good: one smaller ripple, text “Good” in Cream, softer SFX.
- Miss: the firefly fades with a very soft muted pluck; optional “Almost” in Pale butter is quiet but readable. No screen shake and no red. Tail completion uses smaller positive feedback; an early release never shows “Almost”.
- Every hit plays the note assigned to its direction (pentatonic, Section 10.3), so any pattern sounds musical.
- Hit text uses TextMeshPro with the pixel font, pooled, at most 4 visible.

## 8. Calm-driven world mapping

Let c = smoothed calm / 100 (smoothing 1.5 s).

- Sky: low calm top Night navy, bottom Dusk indigo; high calm top Dusk indigo, bottom Dusk violet with a faint Strawberry tint at the horizon. Lerp by c.
- Stars: visible count = round(14 + 26 x c), clamped to 14–40. The initial 14 follow the mockup composition. Twinkle speed rises slightly with c, with a full cycle no shorter than 1 second.
- Moon: glow alpha 0.25 + 0.45 x c, texture scale 0.8 to 1.0 (a 25% increase, radius 3.2 to 4 units). Craters stay constant. Reduce glow keeps the calm-dependent steady colour/opacity but removes pulses and flicker.
- Ambient fireflies: round(8 + 8 x c), clamped to 8–16.
- Grass sway frequency 0.4 Hz to 0.8 Hz. Hill tint lerps from darker to the mockup colours.
- Cow: Restless (c < 0.34), Settled (0.34 <= c <= 0.66), Sleepy (c > 0.66). Use a 0.5-second state transition with discrete pixel animation frames, not a translucent blend of two sprite silhouettes. Eyes open, half closed, closed. The mockup combines closed eyes with a placeholder 62%; runtime uses these thresholds, so 62% is Settled.
- Music layers by tier: tier 0 base only; tier 1 adds pad; tier 2 adds bass; tier 3 adds chimes. Fade 1.5 s. All layers are pre-synced clips with loopable seams, played once during the song.
- Ambience: crickets loop at 0.5 volume and night breeze at 0.3; both drop 30% in tier 3 so the music leads.

## 9. Layout (checked against the supplied mockup)

The supplied PNG is 1920x1080, exactly 4 times the 480x270 game reference. At PPU 16 the camera covers 30 x 16.875 world units, centred at (0,0). For source pixel (x,y), world = ((x-960)/64, (540-y)/64). Use this conversion only for the actual supplied image; the older 960x540 description was a half-size preview.

The reference has the moon upper right, a large friendly cow in the lower centre, rings around her, HUD upper left, hint lower left and bucket lower right. Preserve those relationships. Rebuild rounded shapes as pixel art; do not import the whole mockup as a game background or copy its antialiasing/gradient UI into sprites.

| Element | Approximate mockup measurement | Implementation at PPU 16 |
| --- | --- | --- |
| Up ring | Centre (960,460), outer diameter 144 source px | Centre (0,1.25), 36 px native diameter, radius 1.125 |
| Left ring | Centre (600,700) | Centre (-5.625,-2.5), same ring size |
| Right ring | Centre (1360,700) | Centre (6.25,-2.5), same ring size |
| Down ring | Centre (960,956) | Centre (0,-5.8125); raised about 11 reference px to fit feedback and labels |
| Cow | Rough silhouette x=730–1225, y=600–866 including tail/horn/legs | 128x80 frame, visible silhouette about 124x68 px (7.75x4.25 units), centre (0.25,-2.4375) |
| Moon | Centre (1560,220), diameter 192 source px | Centre (9.375,5), 48 px disc, radius 1.5 |
| Moon glow | Soft halo around the disc | 128 px texture, maximum radius 4 units |

- Cow centre is about 9 reference pixels above the reference silhouette centre so the raised Down ring does not intersect the cow. This deliberately replaces the earlier undersized 3.5x2.7-unit cow. Author consistent frame bounds and pivots; no runtime fractional scaling of pixel sprites.
- Standard hit ripples reach outer radii 1.6875 and 2.25 units (27 and 36 reference pixels). Down uses compact radii 1.375 and 1.625 (22 and 26 px). Its lowest ripple reaches y=-7.4375, leaving the full 16 px bottom margin. Expanding effects may overlap scenery but never hide directional arrows or essential text.
- Keep all four arrows, key labels and ring hit areas within a 16-reference-pixel safe area. Place the Down key label beside its ring, not below it. Place hit text above/alongside rings without covering the cow's face or HUD. Do not enlarge ring sprites to make ripple effects; use a separate pixel outline mesh or pre-rendered ripple sizes.
- Far hill band begins around y=-1 with a gentle wave; near hill around y=-3.5. Scatter grass in the lower 20%, away from ring arrows. Place 14 initial stars in the upper 60% using fixed positions derived from the mockup; add up to 26 extras without covering HUD or moon craters. Decorative sky/glow can bleed beyond the safe area.
- Render the scene at 480x270 with a Pixel Perfect camera and integer scaling. Use letterboxing/pillarboxing for other aspect ratios; do not crop rings or stretch sprites. Fit the UI to the same logical frame. For screens smaller than the reference, preserve the whole frame and document the unavoidable scaling compromise.

HUD (reference pixels, at least 16 px from the logical frame edge):

- Upper left: MILK MOON in Butter, then Calm, a 100x8 px bar and percent, then Combo with a larger Butter number. Match the reference's left-aligned grouping. The bar is adjacent to its label, not a 100 px track including the label.
- Calm fill uses flat Strawberry, Pale butter and Butter bands, with a Cream track at about 18% alpha; no smooth sprite gradient. This is a deliberate pixel-art adaptation of the smooth mockup bar.
- Lower right: bucket sprite and “Milk bucket”. Live fill follows calm during Playing. On entering Finale, briefly reset only the displayed fill to empty, then animate to the locked final calm over 3 seconds; this is visual and never changes score.
- Lower left: “Press the matching key when a firefly reaches its ring.” for the first 20 song seconds, then fade over 1 second. Wrap within the left HUD area so it does not intersect Down or bucket. Key labels W / Up, S / Down, A / Left, D / Right follow the same lifetime. The tutorial's sparse pattern lasts 15 seconds; the extra 5 seconds of labels are intentional.
- Tier captions appear near the meter. Keep text readable at 480x270 and use a single font; “Perfect!” is transient feedback, not a permanent label.

Sorting order: sky, stars, moon glow, moon, far hill, near hill, back grass, cow, note rings, trails, fireflies, particles, front grass, HUD. Foreground grass must not obscure interactive targets. Pause, feeding, settings and result cards are above the HUD.

## 10. Assets to generate

All assets must follow Section 2. Keep a manifest file Assets/MilkMoon/ASSETS.md listing every file and how it was made.

Pixel-art import settings: Sprite Mode Multiple for sheets, Single for individual sprites; PPU 16, Filter Mode Point, Compression None, Mesh Type Full Rect, Read/Write off. Use scale 1 for pixel sprites. Named sky/glow textures may use bilinear filtering and continuous display scaling. Audio source files: OGG Vorbis; music Streaming, SFX Decompress On Load. Verify decoded clip length, seam and scheduling in Unity rather than assuming the encoded container guarantees them.

### 10.1 Method

- Path A (default, reproducible): write Tools/GenerateMilkMoonAssets.py (Python, Pillow, numpy). Draw sprites on the pixel grid with the palette dictionary from Section 2, using hand-authored pixel arrays or simple primitives rendered without anti-aliasing, with a 1 px Cat purple outline for characters/props. Output PNGs to Assets/MilkMoon/Art. Synthesise audio with numpy and export OGG with soundfile.
- Path B (AI-assisted, optional): prompt: “16-bit pixel art sprite sheet, cozy warm bakery-village game, soft rounded shapes, one-pixel purple outline, limited palette \<list the Section 2 hex values>, transparent background, no anti-aliasing, no text, friendly, non-violent.” Post-process every output: nearest-neighbour resize to the target size, snap each pixel to the allowed palette, remove stray pixels, verify frame sizes.
- Validation: Tools/ValidateMilkMoonAssets.py reads a machine-readable manifest emitted by the generator, recording filename, dimensions, frame rectangles/order, pivot, palette class, alpha class, 9-slice borders, PPU and import mode. Fail on missing files, wrong dimensions/frame counts, out-of-palette visible pixels, missing transparency on cutouts, invalid borders or incomplete slicing. Ignore RGB values only when alpha is zero.
- Ordinary sprite RGB must exactly match Section 2, including Cat purple #5C4E92. Character, moon, arrow, icon, grass and hill pixels use binary alpha (0 or 255). Ring/trail/UI overlays may also use alpha 46 (track), 64 (quiet fill), 140 (hit fill) or 192, with no antialiasing fringe. Alpha modulation at runtime is allowed for fades.
- Only sky_gradient.png, sky_gradient_calm.png, moon_glow.png and bucket_glow.png are gradient exceptions. Skies are opaque and may interpolate RGB between the specified palette endpoints; glows keep a fixed Moon cream RGB and vary alpha smoothly to zero. Validate their endpoint colours, dimensions and falloff separately instead of applying ordinary sprite palette checks. All cutout sprites have transparent exterior pixels; skies deliberately do not.
- Sheet dimensions below are exact; rows are read top-to-bottom and frames left-to-right. Store centred pivots unless the manifest explicitly records otherwise. No requirement to outline rings, particles or UI in purple; the 1 px purple outline belongs to character/prop artwork where it matches the cat style. Include source/licence and generation command for every asset in ASSETS.md.

### 10.2 Sprite manifest

- cow\_sheet.png: frames 128x80, 4 columns x 4 rows, total 512x320. Keep the visible silhouette within about 124x68 pixels, including tail/horns/legs, and stable registration in all frames. Row 0 Restless idle (4 frames, eyes open, tail swish). Row 1 Settled idle (4, eyes half closed, slow blink). Row 2 Sleepy idle (4, eyes closed, gentle breathing). Row 3 Sigh (3 frames) and Lie down (1 frame). Cream body, Chocolate patches, Strawberry muzzle, Butter horns and ear tag, facing right, matching the mockup.
- firefly.png: 8x8, 4 frames in a 32x8 sheet (Firefly body, Cream core). firefly\_big.png: 12x12, 4 frames in a 48x12 sheet, for the final phrase and celebration. Complete each glow cycle in at least 1 second; Reduce glow holds brightness steady.
- firefly\_trail.png: 4x4 stepped-alpha dot particle. hold\_trail\_tile.png: 8x16 tileable line segment with discrete palette/alpha bands; no continuous gradient.
- ring\_idle.png: 36x36, outer radius 18 px, Butter 2 px outline, transparent interior; put a separate flat alpha-64 fill behind it at runtime. ring\_hit\_sheet.png: 4 frames of 36x36, horizontal 144x36 sheet, for flare only. ripple\_ring.png: 72x72 with a 1 px Butter ring; use a procedural pixel-snapped outline or pre-rendered intermediate sizes for expansion to Section 9 radii, rather than fractionally scaling this sprite. Record any generated extra frames in the manifest.
- arrow\_up.png, arrow\_down.png, arrow\_left.png, arrow\_right.png: 16x16 transparent sprites containing solid Cream directional triangles. Key labels are rendered with the font, not sprites.
- moon.png: 48x48 Moon cream disc with two Pale butter craters and transparent exterior. moon\_glow.png: 128x128 radial falloff, fixed Moon cream RGB, alpha 1 to 0, generated. Runtime opacity is 0.25 + 0.45*c; scale 0.8 to 1.0 gives a maximum 4-unit radius and a 25% size increase.
- sky\_gradient.png and sky\_gradient\_calm.png: 1x270 vertical gradient textures for the low-calm and high-calm sky, blended by c.
- star\_sheet.png: 3 frames of 4x4 Cream stars, horizontal 12x4 sheet; slow twinkle with per-star phase offsets.
- hill\_far.png (480x120) and hill\_near.png (480x100): horizontally tileable with wave outlines, in Far hill and Night meadow colours.
- grass\_blades.png: 8x8 cells, 6 columns of variants and 3 rows of sway frames, total 48x24, in Night grass.
- bucket\_sheet.png: 48x48, 6 horizontal frames, total 288x48 (empty, 20, 40, 60, 80, full percent), Soft brown body, Deep gold handle, Cream milk. These larger native frames match the reference bucket; draw its visible body within 44x42 px. bucket\_glow.png: 64x64 Moon cream soft glow. Fill frame index = round(clamp01(calm/100)*5); reward thresholds do not use that rounded frame.
- milk\_drop.png: 4x6 particle. sparkle.png: 5x5 four-point star in Butter.
- icon\_milk.png and icon\_moon\_milk.png: 16x16 inventory icons (Cream bottle; Moon milk with a Moon cream glow dot).
- ui\_card\_9slice.png and ui\_button\_9slice.png: each 24x24, 4 px borders on all sides, stepped rounded corners; Cream/Pale butter card and Strawberry button. ui\_calm\_bar\_frame.png and ui\_calm\_bar\_fill.png: each 100x8; the fill contains discrete Strawberry/Pale butter/Butter bands. Stretch 9-sliced centres without resampling corners; clip fill by calm.
- cow\_portrait.png: 32x32 sleepy smiling face for the result card.

### 10.3 Audio manifest

Key C major pentatonic, 72 bpm, 4/4, 24 bars (80 s) per loop. Warm, soft music-box and pad tones. No sharp transients above -12 dBFS and no noise bursts.

- Music layers (OGG, stereo, loopable, all exactly 80.0 s): mm\_lullaby\_base (music-box melody and low drone), mm\_lullaby\_pad (warm pad on I and vi chords, tier 1), mm\_lullaby\_bass (soft plucked bass, tier 2), mm\_lullaby\_chimes (sparse glass chime arpeggios, tier 3).
- Note SFX, one per direction, about 0.6 s, soft plucked music-box: Down C4, Left D4, Up E4, Right G4. Variants \_perfect (full, bell overtone) and \_good (softer, shorter). hold\_loop: warm sustained tone, 1.5 s loop.
- miss\_soft (muted pluck, low volume), tier\_up\_chime (ascending two-note glass chime), ring\_pulse (tiny shimmer).
- cow\_sigh: low, soft, slow breath with a faint moo. cow\_snore\_loop: very faint, optional.
- milk\_fill: gentle liquid trickle, 3 s. bucket\_complete: shimmering ascending chime. ui\_click and ui\_confirm: soft wood-tap tones.
- Ambience: crickets\_loop (20 s) and night\_breeze\_loop (20 s).
- Generation: numpy sine and triangle waves with soft ADSR and light reverb, exported as OGG. Generate music at 48 kHz, exactly 3,840,000 decoded samples per channel; wrap reverb tails for a smooth seam, though gameplay plays the song once. Verify decoded lengths/seams after Unity import. Aim near -18 LUFS for the full four-layer music mix, not each isolated layer; keep the combined mix and SFX peaks at or below -12 dBFS by attenuating as needed. Peak safety takes precedence over the approximate loudness target. Measure the full mix with note SFX and ambience to avoid clipping; no sharp noise bursts.

## 11. Text and messages

- Cow prompts: “She seems restless. Feed her ripe wheat?” and “She is hungry. Bring some ripe wheat.”
- Intro line (3 s): “Hum her a lullaby.”
- Hint: “Press the matching key when a firefly reaches its ring.”
- Tier captions: tier 1 “She is settling down”, tier 2 “Her eyes are getting heavy”, tier 3 “Almost asleep”.
- Results: 3 Milk “Sweet dreams! A full bucket of milk.” 2 Milk “Nice and calm. Plenty of milk.” 1 Milk “She gave a little milk. Want to sing again?” Moon Milk bonus “She left a shimmering gift: Moon Milk.”
- Buttons: Sing again, Back to village, Resume, Settings, Feed and sing, Back.
- Pending rewards: “Your milk is safe. Make a little room in your bag.”
- No-wheat retry: “Let’s bring her some more wheat.”
- Interrupted run recovery: “Your wheat is waiting for another lullaby.”
- Settings deferred until retry: “For your next song.”

## 12. Scene setup, inventory and persistence

### 12.1 Reuse and integration

- Scene MilkMoon: Main Camera (Pixel Perfect), Background (sky, stars, moon, hills), Cow, NoteRings (4), FireflyPool, Atmosphere, Audio (conductor, layers, SFX, ambience), Canvas (HUD, Pause, Settings, Result), GameManager, and the existing LevelLoader fade integration. Add the scene once to Build Settings; preserve existing scene order and entries.
- Village is the existing EnterLobby scene. Add CowInteractable through the existing IInteractable/PlayerInteraction E-key flow, with an authored walkable return anchor next to the cow and a trigger compatible with the player's interaction collider. Reuse GameplayState blocking while the feeding UI is open; closing it restores previous input ownership. A no-wheat prompt is dismissible and never traps the player.
- Reuse InventoryController/InventoryModel, ItemDictionary, GameSession, SaveData, SaveFileStore and LevelLoader; do not create a second inventory, save file or transition framework. Add only the narrow APIs/data needed for atomic count/remove-by-item, run records and pending rewards. Keep new Milk Moon components in the MilkMoon namespace; compatible extensions to existing shared classes remain in their existing namespace.
- Preserve existing item IDs: Egg 1, Milk 2, Wood 3, Wheat 4. Reuse the existing Milk and Wheat prefabs/catalog entries, including save compatibility. Reserve Moon Milk ID 5 only after checking the full catalog for a collision; if occupied, choose the next unused positive ID and record it. Update every relevant catalog and save migration without changing existing IDs. Milk icon replacement must retain item identity.
- Before consuming wheat, verify scene availability, song/chart/assets, return anchor and transition readiness. The stepper is clamped to 1..min(3, availableWheat). Confirm performs one atomic count/remove across stacks, records the run and saves before fade-loading; repeated confirm presses cannot double-charge. A rejected scene load restores the charged wheat exactly once and clears that new run. Cancelling feeding costs nothing.

### 12.2 Durable run and reward records

- Extend the existing versioned SaveData with backwards-compatible defaults for Milk Moon state: active run {runId, wheatFed, returnScene, returnSpawnPoint, status}, completed results keyed by runId with resultAcknowledged, pending-item deliveries {deliveryId, itemId, remainingQuantity, originRunId}, and a one-shot pending return instruction. Use unique run IDs; new retry = new ID. Do not rely on statics or PlayerPrefs for inventory/rewards.
- At normal completion, once audio has ended and all chart heads/tails have resolved, capture finalCalm and maxCombo and calculate Milk/Moon Milk from the unrounded calm. In one saved transaction, mark the run completed and create its uniquely keyed pending deliveries. Only then enter the celebration/result flow. A repeated completion callback for the same run returns the recorded result and never creates another delivery.
- Pending deliveries count as earned items even before they fit in the bag. On village restoration and on later inventory-space changes, transfer as many units as fit using the existing model. Commit the updated inventory snapshot and decremented pending quantities together through the existing atomic save mechanism. Never remove pending quantity before recording the corresponding inventory addition. Retain undispatched units; partial Milk and Moon Milk delivery is allowed, with no deletion or forced item discard.
- Save the inventory and run journal from one authoritative transaction. SaveController.Capture must not overwrite a newer reward/feeding transaction with a stale scene view. If rewards are transferred while an inventory UI exists, update that same model and refresh it. If MilkMoon has no inventory UI, operate on the saved inventory through the same catalog/model rules; do not instantiate a second visible bag just to charge a retry.
- Completed rewards survive Sing again, leaving during the celebration, repeated result callbacks, a full bag, scene reload and application restart. After GameSession loads on startup, an unacknowledged saved completion resumes at Result without replaying the song or charging wheat. Selecting Sing again/Back acknowledges that result in the same transaction as the new run/return instruction. An acknowledged result never reopens on later launches; its pending deliveries remain. Completed-run receipts remain sufficient to reject duplicate callbacks even after delivery.
- If the application closes before completion was saved, the saved active run is treated as interrupted on next launch: return to the cow, refund its wheat through the same durable pending-item mechanism once, and mark it cancelled in that same transaction. No milk is earned for this unfinished run. This recovery does not consume wheat again and cannot repeat refunds on successive launches. An intentional mid-song Leave or Sing again cancels that unfinished run without a refund; feeding has already happened. Show the next-song wheat cost before confirmation and never call cancellation a failure.
- Save failure: preserve the existing corrupt-save/write protection. Keep the in-memory journal consistent, retain earned rewards for the current session and show “Your milk is safe for this visit. Saving is unavailable.” Do not claim restart durability when the write failed, erase the old save, or block Resume/Back to village. Expose a gentle Retry saving action; tests cover failure recovery separately from successful durable commits.

### 12.3 Retry and return order

- On Result Sing again, keep every prior completed reward; charge exactly 1 available inventory wheat atomically and start calm at 15 with fresh combo, notes and sources. Pending rewards are not forfeited. With no wheat, return to the village with “Let’s bring her some more wheat.” The same rule applies to Sing again from Pause, except that unfinished runs grant no milk.
- Back to village during Intro/Playing/Resolving cancels the active run once; during Finale/Result it preserves and acknowledges its completed record. Before loading, save the one-shot return instruction together with that status/acknowledgement change. Always stop old audio and clear gameplay input before transition. ReturnScene and the authored world-space return anchor are captured at entry; MilkMoonSession and the saved record must both include returnSpawnPoint.
- Return sequence: load through LevelLoader → let SaveController restore inventory, crops, pickups, player and camera boundary → apply the pending cow return anchor to both Transform and Rigidbody2D, zero velocity, ensure the appropriate camera boundary → deliver pending items → save the updated village snapshot and clear the return instruction together. Use an explicit restoration-complete hook, not a guessed Start order or one-frame delay. This prevents save restoration overwriting the cow spawn.
- If the saved anchor becomes invalid, use the cow's current authored anchor, then the village's safe default spawn as fallback. Consume the return instruction once; subsequent ordinary village loads use their normal saved position. Direct Editor entry to MilkMoon is a clearly marked preview session with no real wheat charge or reward grant.

### 12.4 Keyboard UI and settings

- Every panel supports keyboard-only operation: Tab/Shift+Tab or Up/Down moves focus, Enter/Space activates, Left/Right changes the selected stepper or slider, Esc closes Settings/feeding or resumes Pause. Esc on Result returns to the village; Esc in Playing, Intro, Resolving or Finale opens Pause. A visible Butter outline indicates focus. Opening a panel sets focus to its primary safe action (Resume in Pause, Feed and sing in feeding, Back to village in Result).
- Feeding and Pause/Result show Settings. In Settings, Enter/Space toggles checkboxes; sliders change by 5 percentage points and display their value. No mouse is required. A disabled action explains why; when wheat is zero, feeding becomes a dismissible message with Back selected.
- PlayerPrefs: mm_reduce_glow (int 0/1, default 0), mm_relaxed_timing (int, default 0), mm_tap_only (int, default 0), mm_music_volume (float 0..1, default 0.7), mm_sfx_volume (float, default 0.7), mm_ambience_volume (float, default 0.5), mm_offset_ms (float -150..150, default 0). Clamp invalid stored values and persist when changed/Settings closes, never per frame.
- Reduce glow and volumes apply immediately. Relaxed timing, Tap-only and calibration changes apply only to the next run; label them “For your next song.” Show the active timing mode in the Pause menu. Music/SFX/ambience gains multiply their authored mix levels; zero is silent. Reduce glow preserves the static moon, arrows, trails and calm colours while removing pulse modulation and spiral flicker; spiral movement can remain slow and steady.
- P2 calibration, if implemented: in a separate non-scoring settings preview, play 8 evenly spaced metronome beats, collect one tap per beat within ±250 ms, and store the mean tap-minus-audio-beat delta clamped to ±150 ms. Fewer than 8 valid taps offers Try again/Back without changing the previous offset. Calibration has no wheat cost or inventory effect.

## 13. Non-functional requirements

- Performance baseline for acceptance: standalone Linux x86_64, 1920x1080 output with the 480x270 integer-scaled viewport, Intel Core i5-1135G7 / Iris Xe-class laptop, 16 GB RAM, plugged in. Record actual CPU/GPU, OS, Unity version, build type and resolution. If that hardware is unavailable, report the measured substitute and leave baseline certification pending rather than claiming it passed.
- After a 10-second warmup, profile an 80-second run and a separate 30-second stress scene with 24 pooled gameplay fireflies (including fades), 40 stars, 16 ambient fireflies, maximum hit particles and 4 hit texts. Target 95th-percentile CPU and GPU frame times <=16.67 ms at 1080p, no sustained stalls and no Milk Moon steady-state managed allocations per frame. Measure uncapped frame times; a VSync counter alone does not prove headroom.
- Pool notes, particles and hit texts; cache labels/references and update numeric UI only when values change. Load/generate assets before gameplay, never synthesize audio or resize textures during a song. Report one-time scene/UI setup allocations separately from the active loop.
- Judge input in Update from the same SongTime sample used for motion. Focus loss pauses automatically. Deterministic chart generation and deterministic injected input traces are required; decorative random motion uses a separate seed and cannot affect scoring.
- No routine gameplay logs in release; warnings/errors for actionable asset/save faults remain allowed. No hard-coded absolute file paths in implementation. Preserve existing scene behavior and the player's real save during validation.

## 14. Acceptance criteria and evidence

Use isolated test saves and deterministic input injection; do not change the player's real inventory to run checks. Mark each criterion pass/fail/not run with evidence; this specification itself is not evidence of passing.

1. **Entry and existing systems:** from EnterLobby, 1/2/3 wheat charges the chosen quantity once and starts calm 15/20/25. Zero wheat, cancel, invalid chart and rejected load are safe and friendly. Recheck existing harvesting with a full bag: mature wheat remains. Preserve Milk ID 2 and Wheat ID 4; no duplicate catalog IDs.
2. **Clock and arrival:** at zero calibration offset, test every ring with a metronome chart. In automated sampling, the path evaluates exactly to R at hitTime; an instrumented standalone capture shows first displayed arrival within 20 ms of the scheduled beat at >=60 fps. Record audio output latency separately; do not infer speaker latency from DSP values alone. Test calibration sign with known ±100 ms offsets. Verify all four music layers remain aligned before/after repeated pauses, including pre-roll and focus loss.
3. **Judgement boundaries:** inject presses at ±70/150 ms and just outside them, plus ±105/225 ms for Relaxed. Verify expected Perfect/Good/ignored-or-expired outcomes, chronological expiration and at-most-one result per head. Wrong keys, extra presses and alternating aliases never duplicate a score; rapid all-direction tapping is allowed to earn valid hits. Verify a held key cannot auto-hit later heads.
4. **Holds/accessibility:** test early release, both release-window boundaries, sustained auto-completion, missed head, release after completion, alias handover, pause with/released keys and frame stalls across the tail end. Each tail resolves once, never deducts calm and never changes combo. Tap-only and held mode both pass the all-Perfect and matched-grade balance fixtures with equal obtainable rewards.
5. **Balance/no fail:** the typical fixture in Section 6 ends at 76.45/81.45/86.45 (float tolerance 0.01); all-Perfect reaches 100 for every entry quantity; no-input ends at 0/0/4 and grants exactly 1 Milk. No fail screen or forced restart exists. Check reward boundaries 44.999/45/74.999/75/94.999/95 using unrounded calm.
6. **World/feedback:** calm changes sky, star count, steady moon glow, cow states and music tiers. Test exact tier/cow boundaries and downward recrossings; no repeated tier chime. Inspect all three cow states, the playable final phrase and the four-second celebration. Reduce glow removes pulses/flicker without hiding notes or changing score. No harsh sounds, negative result wording or flashes above 3 Hz.
7. **Finalization/rewards/recovery:** outstanding late windows and holds resolve before reward lock. Skipping celebration changes no totals. Test repeated completion/return events, retry before village return, multiple completed runs, full/partially full bag, Moon Milk with only one free slot, inventory space freed later, restart at Result, restart with an interrupted run, and failed/retried saves. Successfully committed rewards/refunds are delivered exactly once; pending counts survive restart; intentional cancellation grants no milk/refund and leaves prior rewards intact.
8. **Return integration:** verify explicit restoration order, cow spawn, Rigidbody2D/camera state and one-shot return consumption. Village crops, pickups, coins and existing inventory survive travel/retry. Subsequent normal loads restore the updated village snapshot. Direct Editor preview never affects the real save or inventory.
9. **Keyboard/settings:** complete feeding, gameplay, Pause, Settings, Result and retry/return using only keyboard. Test focus visibility, panel close/confirm input consumption, volume mute/persistence, immediate Reduce glow, next-run timing/Tap-only/offset, and no-wheat retry. Pause works during Intro, pre-roll, active holds, final phrase and celebration.
10. **Assets/layout:** run palette/alpha/dimension/slicing validation, inspect the import manifest and verify decoded audio lengths, seams and mix peaks. Compare screenshots at 480x270 and 1920x1080 to the local mockup's composition, accepting the documented pixel-art/safe-area changes. Check letterboxing on 16:10 and ultrawide; all arrows, key labels, Down feedback and essential HUD remain visible. Inspect overlapping hit texts and the cow's face.
11. **Performance/build:** run the two profiles in Section 13, retain frame-time/GC evidence and state actual hardware. Compile and build with the project's recorded Unity version; check player startup and the full village → song → reward → village loop. Report console errors and test failures separately from pre-existing package warnings. Do not claim baseline 60 fps from a headless startup test.

## 15. Suggested build order

1. Verify existing Wheat/Milk identities and harvesting; add Moon Milk and the backward-compatible run/pending-reward save records with isolated transaction tests.
2. Assets through the generator and validation scripts (Section 10).
3. Scene layout and static visuals from the mockup.
4. Conductor, validated deterministic SongPattern, spawner, fireflies, judging, calm and combo; run boundary and balance fixtures before polish.
5. Atmosphere, cow states, music layers and feedback.
6. Separate final phrase/celebration, bucket, result panel, exactly-once rewards and restoration-ordered village return.
7. Tutorial, hold notes, pause, settings and accessibility.
8. Calibration (P2), polish and the acceptance tests.
