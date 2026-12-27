# Skibidy Monster (Merge Battle: Monster Fight)

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Skibidy-monster/)**

A first-person monster-fight game built in Unity (product name "Merge Battle: Monster Fight"). Players explore 3D levels with mobile FPS controls, fight enemy monsters including the toilet-monster characters, and progress through menu, splash and game scenes.

## Gameplay / Features

- First-person controller with joystick movement, look, jump, crouch, climbing and head-bob
- Gun combat with fire/reload-style controls, aim assist, ammunition and damage/health systems
- Enemy AI controllers with health, damage handling and death management
- Inventory and interactable-item systems (pickups, consumables, equipment)
- Menu, splash/loading and game scenes, plus mobile post-processing
- Multiple ad integrations (AdMob, Unity Ads, AppLovin MAX) and Firebase

## Tech Stack

- Unity 2022.3.11f1
- C#
- Google Mobile Ads (AdMob), Unity Ads, AppLovin MAX
- Firebase
- TextMesh Pro / uGUI, Visual Scripting

## Project Structure

- `Assets/Script/` — FPS controller, weapons, enemies, inventory and game management
- `Assets/Scenes/` — `menu`, `Game`, `Splash` and sample scenes
- `Assets/Model/`, `Assets/Prefab/`, `Assets/UI/`, `Assets/Sprites/` — characters, prefabs and UI
- `Packages/manifest.json` — package dependencies

## Getting Started

1. Clone this repository.
2. Open the project folder in Unity Hub using the Unity version listed above (or a compatible newer 2021/2022 LTS release).
3. Let Unity import the assets and resolve packages from `Packages/manifest.json`.
4. Open the main scene listed in the project structure and press Play in the Editor.
5. For a device build, switch the platform in Build Settings (Android is the primary target for these mobile projects) and build as usual.

## Notes

- AdMob / Unity Ads / Google API identifiers in this repository were replaced with placeholders (for example `YOUR_ADMOB_APP_ID`); add your own IDs before publishing a build.
- Firebase desktop (x86_64) plugin libraries larger than GitHub's 100 MB per-file limit were excluded from this repository; they remain in the original project archive and would need Git LFS or a fresh Firebase SDK import to restore.
