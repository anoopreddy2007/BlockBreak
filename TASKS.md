# Blockbreak — Task Board & Daily Log

## MVP Feature Checklist

- [ ] **F1** FPS controller (`PlayerMovement`, `PlayerLook` — mouse look, WASD, jump, sprint, crouch/slide, adjustable sensitivity)
- [ ] **F2** Hitscan weapons x3 (`WeaponData` SO + `Weapon` — SMG/Pistol, Shotgun, Sniper)
- [ ] **F3** Weapon switching (`WeaponHolder` — number keys / scroll, viewmodel swap)
- [ ] **F4** Bot AI x3 (Grunt, Rusher, Sniper — `NavMeshAgent`, LoS check, state machine)
- [ ] **F5** Health/damage system (`Health`, `PlayerHealth`, `Hitbox` headshot multiplier, damage flash)
- [ ] **F6** Room system (wave spawner, door lock/unlock, checkpoints)
- [ ] **F7** 3 rooms + 1 boss room (ProBuilder blocky levels, cover, jump pads)
- [ ] **F8** HUD + menus (crosshair, hit marker, HP, ammo, timer, kill feed, main/pause/results)
- [ ] **F9** Feedback ("juice" — muzzle flash, tracers, hit sparks, screen shake, damage direction)
- [ ] **F10** Audio (gun SFX, footsteps, bot SFX, music loop, volume settings)
- [ ] **F11** Save data (best time and score per room via JSON/PlayerPrefs)

## Milestones

### Week 0: Setup
- [x] Save `PRD.md` in repository root
- [x] Initialize Git repository with Unity `.gitignore`
- [x] Create `README.md` and `TASKS.md`
- [x] Create `Assets/_Project/` folder structure
- [ ] Install Unity (Unity 6 / 2022 LTS), attach `Packages/` + `ProjectSettings/`, push to GitHub
- [ ] Collect 2-3 Krunker/Ultrakill reference clips for movement & gun feel

### Week 1: Movement + Shooting in Test Room (Milestone v0.1)
- [x] Implement `GameEvents`, `GameManager`, `IDamageable`, `Health`
- [x] Implement `PlayerLook` & `PlayerMovement` (WASD, jump/bunny-hop, sprint, crouch/slide)
- [x] Implement `WeaponData` (ScriptableObject), `Weapon` (hitscan raycast), `WeaponHolder`, `Hitbox`
- [x] Implement `SimpleObjectPool` & `PooledEffect` for tracers/impacts
- [x] Implement `TargetDummy` and `Week1CrosshairHUD` for greybox testing
- [ ] Build Greybox Test Room scene in Unity, create SMG `WeaponData` asset, tune feel in Play Mode

### Week 2: Bots + Combat Loop (Milestone v0.2)
- [x] Grunt, Rusher, and Sniper bot AI scripts (`BotData` SO + `BotController` NavMesh state machine)
- [x] Single-room wave spawner (`WaveSpawner`) + win/lose loop
- [ ] Create `BotData` assets & bot prefabs in Unity, bake NavMesh, playtest with 2-3 friends

### Week 3: Rooms + Weapons (Milestone v0.3)
- [x] Room/door/checkpoint/jump pad scripts (`RoomController`, `RoomDoor`, `JumpPad`)
- [ ] Build Rooms 1-3 + Boss Room in ProBuilder (`F7`)
- [ ] Create SMG, Shotgun & Sniper `WeaponData` assets + tune difficulty + first WebGL test build

### Week 4: Game Feel + UI (Milestone v0.5)
- [x] HUD, Main Menu, Pause, Results scripts (`GameHUD`, `MenuController`)
- [x] Juice scripts (`ScreenShake`, `DamageDirectionIndicator`, pooled tracers/sparks)
- [x] Audio manager (`AudioManager`) & JSON/PlayerPrefs save system (`SaveSystem`)
- [ ] Wire UI Canvas, audio clips, and VFX prefabs in Unity

### Week 5: Boss + Polish (Milestone v0.9 — Feature Freeze)
- [x] 3-phase Boss AI (`BossController`), boss health bar (`BossHealthBarUI`), pickups (`Pickup`, `LootDropper`), and `CheckpointManager`
- [x] Unity Editor asset generator (`BlockbreakEditorSetup`) for SMG/Shotgun/Sniper & Grunt/Rusher/SniperBot
- [ ] Build Boss Room in ProBuilder, balance pass + art/lighting pass

### Week 6: Ship (Tag v1.0)
- [x] EditMode logic tests (`BlockbreakLogicTests`), `CREDITS.md`, and `REPORT.md` template
- [ ] Run Unity Test Runner, profile (60 FPS target), Windows + WebGL builds, test on another machine
- [ ] itch.io page, gameplay video, complete `REPORT.md`

## Next Session Task
> Open the project in Unity 6 / 2022 LTS (3D URP), attach `Packages/` + `ProjectSettings/`, run **Blockbreak > Generate Default ScriptableObjects** in the Unity menu bar, assemble Player/Bot/Boss/Door/HUD prefabs, build Rooms 1–3 + Boss Room in ProBuilder, bake NavMesh, and run EditMode tests + Play Mode playtesting.
