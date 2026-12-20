# Blockbreak

Fast-paced low-poly 3D arcade FPS played room by room against AI bots, built in Unity (3D URP).

See [PRD.md](./PRD.md) for the full product requirements, scope, and 6-week roadmap, and [TASKS.md](./TASKS.md) for the active milestone checklist.

## Project Setup (Unity 6 / 2022 LTS)

1. Install **Unity Hub** and **Unity 6** (or **Unity 2022 LTS**).
2. Create a temporary **3D (URP)** project in Unity Hub, then copy its `Packages/` and `ProjectSettings/` folders into this repository root (or copy `Assets/_Project/` into your Unity project).
3. Open this project in Unity and install/verify the required packages in **Window > Package Manager**:
   - `Input System` (`com.unity.inputsystem`)
   - `ProBuilder` (`com.unity.probuilder`)
   - `AI Navigation` (`com.unity.ai.navigation`)
   - `TextMeshPro` (`com.unity.textmeshpro`)
   - `Universal RP` (`com.unity.render-pipelines.universal`)
   - *(Optional)* `Cinemachine` (`com.unity.cinemachine`)
4. In **Project Settings > Player > Other Settings**, set **Active Input Handling** to **Input System Package (New)** (or **Both**).

## Folder Structure

```text
Assets/_Project/
  Scripts/
    Player/          # CharacterController movement, mouse look, player health
    Weapons/         # WeaponData ScriptableObjects, hitscan Weapon, WeaponHolder, Hitbox
    AI/              # Bot state machine, Grunt / Rusher / Sniper behaviors (Week 2+)
    Rooms/           # Wave spawners, doors, jump pads, checkpoints (Week 3+)
    UI/              # Crosshair, HUD, menus, results screen
    Core/            # GameManager, GameEvents, Health / IDamageable
    Utils/           # Object pooling, debug helpers
  Prefabs/
  ScriptableObjects/
  Scenes/
  Materials/
  Audio/
  UI/
```

## Controls (Default)

- **Move:** `W A S D`
- **Look:** Mouse
- **Jump:** `Space`
- **Sprint:** `Left Shift`
- **Crouch / Slide:** `Left Ctrl` or `C`
- **Fire:** `Left Mouse Button`
- **Aim / Scope:** `Right Mouse Button`
- **Reload:** `R`
- **Throw Grenade:** `G`
- **Grapple Hook:** `E`
- **Switch Weapon:** `1` / `2` / `3` or Mouse Scroll
- **Pause:** `Escape`

### Debug Shortcuts (In-Editor / Development)

- **God Mode:** `F1`
- **Kill All Active Bots:** `F2`
- **Skip Current Room:** `F3`
- **Toggle FPS / Frame-Time Overlay:** `F4`
- **Restart Scene:** `F5`

## Credits

- *To be populated as third-party assets (Kenney.nl, freesound.org, jsfxr) are imported.*
