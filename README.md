# Hill Climb 2D Unity

A 2D endless hill-climb racing game built with Unity and C#.

**▶ Play it in your browser:** https://abdul-hanan-games.itch.io/hill-climb-2d

The player drives across procedurally generated hills, collects coins, manages fuel, and tries to beat the saved High Score. The game includes four terrain modes, touch and keyboard controls, sound, a start menu with settings, a pause menu, and permanent saving for High Score and total coins.

## Features

- Endless procedurally generated 2D terrain using Perlin noise
- Easy, Medium, Hard, and Mix terrain modes
- Car physics with `Rigidbody2D` and `WheelJoint2D` suspension
- Keyboard and on-screen GAS / BRAKE controls
- Coin collection with a permanent total-coins counter
- Fuel canisters, fuel management, and a low-fuel warning
- Distance tracking and distance sign boards every 100 m
- A red flag marking the previous High Score on the track
- Permanent High Score saved between sessions
- Start menu with Settings (sound on/off, controls) built in Unity Canvas
- Pause menu with Resume, Restart, and Home
- HUD with score, distance, High Score, and fuel bar
- Game-over screen with Restart and Home
- Engine, coin, and fuel sound effects

## Controls

- **D / Right Arrow:** Gas
- **A / Left Arrow:** Brake / Reverse
- **On-screen buttons:** GAS and BRAKE for touch devices
- **R:** Restart after game over
- **Esc / Android Back:** Pause, or close the open screen

## Built With

- Unity
- C#
- Unity 2D Physics
- TextMeshPro
- PlayerPrefs for local saving

## What I Learned

- Building a complete game loop: menu, gameplay, pause, game over, and restart
- Generating terrain chunks ahead of the player and removing old chunks behind
- Using 2D physics joints for vehicle suspension and wheel motors
- Building and wiring UI in the Unity editor
- Saving player progress between sessions
- Organizing gameplay systems such as terrain, coins, fuel, sound, and UI
- Building and publishing a WebGL game on itch.io

## Project Status

Published and playable in the browser on itch.io:
https://abdul-hanan-games.itch.io/hill-climb-2d
