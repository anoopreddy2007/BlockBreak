# Blockbreak — Final Project Report

> Fill in the evaluation sections below after completing playtests and shipping the Windows + WebGL builds (PRD Section 9).

## 1. Project Summary
- **Genre:** Fast-paced room-based low-poly 3D arcade FPS (single-player vs AI bots)
- **Engine:** Unity (3D URP), C#
- **Target Platforms:** Windows (`.zip`) & WebGL

## 2. Implemented Architecture
- **Player Controller:** `CharacterController`-based movement (`PlayerMovement`, `PlayerLook`, `PlayerHealth`, `ScreenShake`) with bunny-hop air strafing, crouch/slide with slope boost, and jump pad impulses.
- **Weapon System:** Data-driven `WeaponData` ScriptableObjects + single hitscan `Weapon` class (`Physics.Raycast`), headshot `Hitbox` multipliers, recoil recovery, and `UnityEngine.Pool` VFX pooling.
- **Bot & Boss AI:** `NavMeshAgent` state machines (`BotController` for Grunt, Rusher, Sniper; `BossController` with 3 attack phases) with reaction delays and limited accuracy.
- **Rooms, Audio & Persistence:** `RoomController`, `WaveSpawner`, `RoomDoor`, `CheckpointManager`, `Pickup`/`LootDropper`, `AudioManager`, and `SaveSystem` (JSON + `PlayerPrefs`).

## 3. What Worked
- *(Document what felt great during playtests and what architectural decisions paid off.)*

## 4. What Failed / Challenges
- *(Document tuning pitfalls, WebGL/NavMesh issues, or scope cuts.)*

## 5. What I Learned
- *(Document key takeaways on FPS game feel, AI fairness, and solo project scoping.)*
