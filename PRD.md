# PRD + Workflow: "Blockbreak" — Room-Based 3D Arcade FPS (Krunker-style, Unity)

## 1. Overview

- **Genre:** Fast-paced low-poly 3D first-person shooter, played room by room against AI bots
- **Engine:** Unity 6 / 2022 LTS (3D URP template), C#
- **Platform:** Windows build + WebGL build (WebGL fits the Krunker browser feel and is easy to share)
- **Timeline:** 6 weeks, solo, ~10-12 hrs/week
- **Reference feel:** Krunker.io: snappy movement, bunny-hop/slide, blocky low-poly maps, hitscan guns, very short rounds

### Brutally honest scope note

Krunker is a multiplayer game built by a team on a custom engine. If you try to clone that, you will not finish. This PRD deliberately delivers the feel (movement, guns, blocky maps, fast rounds) as a single-player vs AI bots game. Multiplayer is an explicit non-goal. A working single-player FPS with great game feel is a strong mini project; a half-working netcode demo is not.

Also: 3D FPS is harder than the 2D option. FPS controllers, enemy AI and weapon feel each take real tuning time. Expect week 1-2 to feel slow. That's normal.

## 2. Goals & Success Criteria

- Tight, responsive FPS controller that feels good (this is the main thing evaluators and players notice)
- 3 handcrafted rooms/arenas + 1 boss room, each playable in 1-3 minutes
- 3 weapons, 3 bot types, working score/timer/health systems
- 60 FPS on a mid-range laptop; WebGL build runs in browser
- Deliverables: build, itch.io page, gameplay video, GitHub repo with README, report

## 3. Target Users

- **Evaluators:** want visible systems (controller, AI, weapon system, UI) and clean code
- **Casual players:** want instant action, 2-minute sessions, no tutorial needed

## 4. Core Gameplay Loop

1. Spawn in a room. Doors locked. Timer starts
2. Bots spawn in waves; clear all to unlock the door to the next room
3. Kill bots for points and occasional health/ammo drops
4. Finish all rooms (or die). Score = kills + speed bonus + accuracy
5. Results screen with stats, best time saved, restart in one click

## 5. Features

### MVP (must ship)

| ID | Feature | Acceptance criteria |
| --- | --- | --- |
| F1 | FPS controller | Mouse look, WASD, jump, sprint, crouch/slide; no jitter on slopes/edges; adjustable sensitivity |
| F2 | Hitscan weapons x3 | Pistol/SMG (auto), shotgun (spread), sniper (scoped, slow). Fire rate, damage, ammo, reload, recoil, crosshair spread defined in ScriptableObjects |
| F3 | Weapon switching | Number keys / scroll, simple viewmodel animation |
| F4 | Bot AI x3 | Grunt (chase + shoot), Rusher (melee dash), Sniper (holds position). NavMesh navigation, line-of-sight check, simple state machine (Idle, Chase, Attack, Dead) |
| F5 | Health/damage system | Player + bot health, damage flash, death, headshot multiplier |
| F6 | Room system | Wave spawner per room, door locks/unlocks on clear, checkpoint at each room |
| F7 | 3 rooms + 1 boss room | Blocky greybox-style levels built with ProBuilder; cover, height variation, 1-2 jump pads |
| F8 | HUD + menus | Crosshair, hit marker, HP, ammo, timer, kill feed, main menu, pause, results |
| F9 | Feedback ("juice") | Muzzle flash, tracer, hit sparks, hit sounds, screen shake, damage direction indicator |
| F10 | Audio | Gun sounds, footsteps, bot sounds, music loop, volume settings |
| F11 | Save data | Best time and score per room via JSON/PlayerPrefs |

### Stretch (only after MVP is complete)

- Boss with 2-3 attack phases
- Pickups (health, ammo, speed boost), grenade or grapple hook
- Skins/colors unlocked by score; leaderboard of local best runs
- Gamepad support
- Endless "survival" mode in the biggest room
- Local-only bot deathmatch mode (this is the closest honest approximation of Krunker's main mode)

### Non-goals

Online multiplayer, matchmaking, accounts, map editor, realistic graphics, voice chat, procedural maps.

## 6. Technical Design

### Architecture

- `PlayerController` with `CharacterController` (not `Rigidbody`; far easier to tune for FPS feel). Separate `PlayerLook`, `PlayerMovement`, `PlayerHealth`, `WeaponHolder`
- **Weapons:** `WeaponData` `ScriptableObject` + one `Weapon` class using raycasts (`Physics.Raycast`) with layer masks. Do not use physical bullets for MVP
- **Bots:** `NavMeshAgent` + state machine; bots shoot with an accuracy value and reaction delay so they feel fair, not aimbot-like
- **GameManager:** state machine (`Menu`, `Playing`, `Paused`, `RoomCleared`, `GameOver`, `Victory`)
- **Events:** `OnEnemyKilled`, `OnRoomCleared`, `OnPlayerDied` for decoupling UI/audio from logic
- Object pooling for tracers, hit effects and impact decals (`UnityEngine.Pool`)
- Input System package with rebindable actions

### Art direction (cheap but good-looking)

- Flat-color low-poly/blocky look: ProBuilder for levels, simple cubes/capsules for bots, one bright palette per room
- Unlit/simple lit URP materials, fog, one directional light, bloom for pop
- Free assets: Kenney.nl (models, UI), freesound.org / jsfxr (audio). Credit everything in the README

### Packages

Input System, ProBuilder, AI Navigation (NavMesh), Cinemachine (optional for screen shake), TextMeshPro, Post-processing (URP volume)

### Performance targets

- 60 FPS with 15+ active bots; use NavMesh with limited path recalculation, simple colliders, baked lighting where possible
- Profile every week; keep draw calls low (static batching, few materials)

### Folder structure

```text
Assets/_Project/
  Scripts/ (Player, Weapons, AI, Rooms, UI, Core, Utils)
  Prefabs/  ScriptableObjects/  Scenes/  Materials/  Audio/  UI/
```

## 7. Workflow (Week by Week)

### Week 0: Setup (1-2 days)

- Install Unity, create 3D URP project, init Git (Unity `.gitignore`), push to GitHub
- Task board (GitHub Projects/Trello); folder structure; install packages
- Find 2-3 Krunker/Pistol Whip/Ultrakill-style clips to define the target feel

### Week 1: Movement + shooting in a test room

- F1 controller (look, walk, jump, sprint, crouch/slide), tuned until it feels good
- F2 first weapon (hitscan, ammo, reload) + crosshair + target dummies
- **Milestone v0.1:** you can run around a grey box and shoot dummies and it feels good

### Week 2: Bots + combat loop

- F4 Grunt bot with NavMesh, line-of-sight and shooting
- F5 health/damage, death, headshots
- Add Rusher bot; wave spawner in one room
- **Milestone v0.2:** a fight you can win or lose. Playtest with 2-3 friends

### Week 3: Rooms + weapons

- F6 room/door/checkpoint system, F7 build rooms 1-3 in ProBuilder
- Weapons 2 and 3 (shotgun, sniper), F3 switching
- Sniper bot; difficulty tuning (bot accuracy, spawn counts)
- **Milestone v0.3:** full playthrough of 3 rooms

### Week 4: Game feel + UI

- F8 HUD/menus/results, F9 juice (muzzle flash, tracers, hit markers, shake)
- F10 audio, F11 save system
- **Milestone v0.5:** looks and sounds like a real game

### Week 5: Boss + polish (or buffer)

- Boss room (stretch items only if everything above is solid)
- Balance pass using playtest notes, fix bugs, art/lighting pass for each room
- **Milestone v0.9:** feature freeze

### Week 6: Ship

- Profiling and optimization, WebGL + Windows builds, test on another machine
- itch.io page, gameplay video, README, report/slides
- Tag `v1.0`

### Daily workflow

- One task from the board (1-2 hr scope), on a feature branch
- Test in editor, commit with clear messages, merge when it runs
- End each session by writing down the next task

### Testing approach

- Playtest every milestone with a short checklist (does movement feel good? is it fair? is it clear what to do?)
- Debug tools: god mode, kill-all key, skip-room key, FPS counter
- Optional Unity Test Framework tests for pure logic (damage calc, score)

## 8. Risks & Mitigations

| Risk | Likelihood | Mitigation |
| --- | --- | --- |
| Trying to build multiplayer | High if tempted | Non-goal. Single-player only; offer "bot deathmatch" as stretch |
| FPS controller feels bad (floaty, jittery) | High | Use `CharacterController`, copy proven tuning values, spend all of week 1 here |
| Bot AI too dumb or too perfect | High | Reaction delay, limited accuracy, telegraphed attacks; tune with playtests |
| WebGL performance/compat issues | Medium | Test WebGL builds from week 3, not week 6; Windows build is the fallback |
| Level design takes too long | Medium | Greybox with ProBuilder; 3 rooms + boss is the ceiling |
| Art burnout | Medium | Flat colors and fog; no custom models |
| Scope creep | High | MVP list is law |

## 9. Deliverables Checklist

- [ ] Source on GitHub with README and credits
- [ ] Windows build (`.zip`) and WebGL build
- [ ] itch.io page with screenshots/GIFs and controls
- [ ] 60-90 second gameplay video
- [ ] This PRD and a final report (what worked, what failed, what you learned)

## 10. Final Honest Take

Game feel is everything in a Krunker-style game. If movement and shooting aren't satisfying by the end of week 1-2, no amount of rooms or bots will save it. Spend the time there first, keep the maps ugly until the guns feel good, and resist the pull of multiplayer. If you finish early, add the bot deathmatch mode rather than anything online.
