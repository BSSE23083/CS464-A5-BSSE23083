# CS464 Assignment 05 · Abdul Samad Sohail · BSSE23083

**Video (90–180 s):** https://drive.google.com/file/d/1zFVgylTyP9UHvu4VZY6bTL_cUI2VBxhU/view?usp=sharing

<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

This is my Assignment 04 game (**Night Shift**, the top down heist one) copied over with its history and then polished. Same seven scenes, same five levels. What's new: every level has its own light and fog, there's a door in each level that swings open on an Animator, the loot spins and bobs with a bit of maths, and there's a FrameStats box in the bottom left of a development build.

Controls are the same as before (WASD / arrows, Esc to pause). **E** opens or closes a door when you're near it ("Press E to open" shows up above a closed door when you're close). The door also opens by itself at the start of each level, and it closes itself 1.5 s after you've walked through.

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | The menu is just UI, so it's flat and plain. Nothing to set a mood for, the buttons just need to be easy to read |
| 1 | dusk | #FFB36B · 1.00 | #5B6A8A | #8C8FA6 · 0.000 | 1 · 6 m | baked | First level, so it's the brightest one (1.00) and has no fog, you're still learning how guards work. Warm low sun for the evening start. One lamp over the exit pad so you know where you're going. Baked because it never moves or changes |
| 2 | evening | #E08A5A · 0.75 | #4A5878 | #6E6A7C · 0.008 | 2 · 5, 4 m | mixed | The sun is going down so it's more orange and dimmer. Fog is very light, 90% fogged at 190 m, it just takes the edge off the far corners. Two lamps: 5 m over the exit and 4 m over the door. Mixed so the player and guards still get the direct light, and only the bounce is baked |
| 3 | midnight | #5A6C9C · 0.30 | #1E2640 | #0C1220 · 0.015 | 1 · 8 m | realtime | The darkest level (0.30, moonlight blue). The ambient is nearly black on purpose, so the orange lamp at the exit is the only warm thing on screen and your eye goes straight to it. It flickers (Perlin noise), and that's why it's realtime. No shadows on it, to save the cost |
| 4 | cold | #A8D8FF · 0.55 | #2E4A66 | #102A40 · 0.020 | 1 · 7 m | baked | Feels like a cold server room: pale blue sun from high up and a cyan lamp at the exit. Fog is 90% at 76 m. Baked with light probes so the player and guards still get the lamp's colour when they walk under it |
| 5 | storm | #C0C8D8 · 0.45 | #4A5462 | #353B44 · 0.028 | 1 · 10 m | realtime | Grey and washed out, with the thickest fog (90% at 54 m). The camera is about 14 m from the floor, so around 14% of the colour is fog. You can feel it but you can still see the guards. The lamp flickers hard, like the power keeps dipping, so it has to be realtime |

The sun goes from 0.30 to 1.00, so the brightest level is 3.3 times the dimmest. Fog is Exponential Squared, and 90% fogged is 1.52 / density.

Shadows: only the sun casts realtime shadows (soft), which is one per level. The baked lamps have baked shadows, so they cost nothing while playing. The mixed and realtime lamps have no shadows, because a point light shadow means drawing everything again six times. Walls and floor are static and Contribute GI. Light probes are only in the levels with something baked (1, 2, 4).

## The door

| | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close (same keys backwards) · 0.6 s · 92° | 0.6 s is quick enough that you don't wait at the door, but slow enough to see it swing. 92° so it opens a little past square and doesn't block the gap |
| The curve | eases out with a small overshoot: 68.7° at 0.15 s, 94.3° at 0.30 s, peak 96.9° at 0.38 s, settles at 92° | Most of the swing happens in the first quarter, then it goes 4.9° too far and comes back. That bounce is what makes it feel heavy and not like a robot |
| Close delay · range | 1.5 s · 3 m | 3 m is about one wall block plus the player, so you have to actually be at the door. 1.5 s after you leave is enough to get fully through before it shuts behind you |
| Blend · exit time | 0.08 s · at a clip's end only | A short blend so changing your mind mid-swing doesn't snap. Exit time only goes from Opening to Open and Closing to Closed, so the clip always finishes |
| Animation Events | Door_Open 0.02 s door-open · Door_Close 0.58 s door-shut | The latch clicks on frame 1, when it lets go. The thud is on frame 35, right when the door hits the frame, and not when the script sets the bool |

## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2, 3.3 (radians), one per loot in the level | the pickup bursts are pooled, 4 made at Start. The loot itself is switched off instead of destroyed | 90°/s is one full turn every 4 s, slow enough to still read it as gold bars. Using Time.deltaTime means it's the same speed at 30 or 120 fps. The phase is there so the bars don't all bob up and down together. A level has at most 4 loot, so 4 bursts is enough |

## The frame, in a development build

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 4.2 ms | 3.8 ms | about the same, the game was already well under 16.7 ms. The fix was for the spikes, not the average |
| Worst frame | 13.4 ms | 31.2 ms | got worse. The Profiler shows 23.8 ms of that frame is Mono.JIT, which is C# being compiled the first time it runs. It's a one time hit, not garbage, so the pool couldn't touch it |
| Batches | 214 | 85 | the 12 laser posts in Level 5 weren't static. Now they're Batching Static, with one material (LaserPost) for all of them |
| GC Allocated In Frame | 74 B every frame | 0 B | the timer string in ScoreText, a new one every frame. Now it uses SetText with numbers. Plus the pool |

All numbers are from Level 5 on the development builds, read off FrameStats. For average, batches and GC I just stood still at the start, so the camera sees the same thing in both builds. Worst frame is from the end of one full run where I didn't get hit. The FrameStats screenshot at the top is from the end of that run too, that's why it says 4.1 ms and 78 batches and not the numbers in the table. The Profiler screenshot of the spike is in Docs/profiler-spike.png.

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** The sun is Realtime in every level, because LevelLighting sets its colour in Awake and the intro fades it up from 0. Its soft shadows are a shadow map pass every frame. Level 1's exit lamp is Baked: it costs nothing while playing, but it's stuck in the lightmap, it can't flicker, the player only gets it through light probes, and I have to re-bake whenever a wall moves.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:** There's one bool, Open. Door.SetOpen is the only thing that writes it, using a hash I make once (OpenId). The E key and the intro both call SetOpen. The controller goes Closed → Opening → Open, then back through Closing. The swing is in the clips because tuning the overshoot curve in the Animation window is way easier than in code, and the sound events sit on exact frames there.

3. **What allocated in my Update, and what the fix was:** ScoreText made a new timer string every single frame (string.Format inside Update). Picking up loot also did Instantiate on the burst effect and Destroy on the loot, which left garbage for the GC. The fix: the timer uses TMP's SetText with numbers, so no new string. BurstPool makes 4 bursts at Start that switch themselves off when they finish, and the loot just gets SetActive(false).

4. **My worst frame before the fix: what it was, what caused it, what it became:** Before, my worst frame in Level 5 was 13.4 ms. I thought it was the pickup (Instantiate, Destroy, then the GC), so I pooled that. After, it went up to 31.2 ms. The Profiler showed 23.8 ms of that frame was Mono.JIT, Mono compiling code the first time it runs, so it only happens once. The pool still worked (GC 74 B a frame to 0), it just wasn't my worst frame. IL2CPP would remove that spike.

5. **What I cut, and why (Part D):** A fade in from black at the start of each level. The sun coming up already does that job. A fade would also hide the door swinging open at 0.9 s, which is the bit I actually want you to see, and it would make the first second feel slower even though you can already move.

## Credits

- Music: "Sneaky Snitch" · Kevin MacLeod · https://incompetech.com · CC BY 4.0 (http://creativecommons.org/licenses/by/4.0/)
- Pickup (confirmation_001), menu click and door latch (click_001), guard alert (question_003) · Kenney, Interface Sounds · https://kenney.nl/assets/interface-sounds · CC0
- Player hit and door thud (impactPunch_heavy_000), guard footsteps (footstep_concrete_000 to 004) · Kenney, Impact Sounds · https://kenney.nl/assets/impact-sounds · CC0
- Win and lose (jingles_PIZZI02, jingles_PIZZI14) · Kenney, Music Jingles · https://kenney.nl/assets/music-jingles · CC0
- Exit hum (spaceEngineLow_000) · Kenney, Sci-fi Sounds · https://kenney.nl/assets/sci-fi-sounds · CC0
- Liberation Sans font · comes with TextMesh Pro · SIL Open Font License
- HealthBar, PauseMenu, LevelLoader, the singleton check, and the door / pickup / FrameStats setup are based on the CS464 lecture code
