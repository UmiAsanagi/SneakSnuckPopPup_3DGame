# Sneak Snuck Pop Pup — 3D Stealth-Action Game

A 3D stealth-action game built in Unity. Sneak past patrolling guards, collect keycards, weapons and supplies, and reach the exit without being spotted.

![Sneak Snuck Pop Pup gameplay](https://umiasanagi.github.io/hasif-portfolio/images/sneak-1.png)

## ▶ Play it

- **Download (Windows):** [latest release](../../releases/latest). Unzip the file, then run `SNEAK SNUCK POP PUP.exe`.
- **itch.io:** [shibo-momotaro.itch.io/sneak-snuck-pop-pup](https://shibo-momotaro.itch.io/sneak-snuck-pop-pup)

## What I built

- **Third-person movement:** camera-relative controls with smooth camera tracking and player rotation.
- **Guard AI:** NavMesh patrol routes with line-of-sight raycasting to detect the player.
- **Inventory & pickups:** keycards, pistol, bullets and medkits.
- **Combat:** animator state machine for aiming and shooting, enemy health and ammo UI.
- **Game flow:** main menu, pause menu and win/lose endings.

## Screenshots

| | |
|---|---|
| ![Level layout](https://umiasanagi.github.io/hasif-portfolio/images/sneak-2.png) | ![Gameplay](https://umiasanagi.github.io/hasif-portfolio/images/sneak-3.png) |

## Code

The C# gameplay scripts are in [`Script/`](Script). Art, models and animations came from the Unity Asset Store and Mixamo, so they aren't included here because of their licences.

## Tech

- Unity 2022.3.62f3
- C#
- NavMesh, Animator, Physics

## Author

**Muhammad Hasif Fikri**: [Portfolio](https://umiasanagi.github.io/hasif-portfolio/) · Solo developer
