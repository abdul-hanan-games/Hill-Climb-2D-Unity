Hill Climb 2D Unity
A 2D endless hill-climb racing game built with Unity and C#.
The player drives across procedurally generated hills, collects coins, manages fuel, and tries to beat the saved High Score. The game includes four terrain modes, touch and keyboard controls, sound, a start menu, and permanent saving for High Score and total coins.
Features
Endless procedurally generated 2D terrain using Perlin noise
Easy, Medium, Hard, and Mix terrain modes
Car physics with Rigidbody2D and WheelJoint2D
Keyboard and on-screen GAS / BRAKE controls
Coin collection with a permanent total-coins counter
Fuel canisters and fuel management
Distance tracking and distance sign boards every 100 m
Permanent High Score saved between sessions
Start menu built in Unity Canvas
HUD with score, distance, High Score, and fuel bar
Game-over screen with restart
Engine, coin, and fuel sound effects
Controls
D / Right Arrow: Gas
A / Left Arrow: Brake / Reverse
On-screen buttons: GAS and BRAKE for touch devices
R: Restart after game over
Built With
Unity
C#
Unity 2D Physics
TextMeshPro
PlayerPrefs for local saving
What I Learned
Building a complete game loop: menu, gameplay, game over, and restart
Generating terrain chunks ahead of the player and removing old chunks behind
Using 2D physics joints for vehicle suspension and wheel motors
Building and wiring UI in the Unity editor
Saving player progress between sessions
Organizing gameplay systems such as terrain, coins, fuel, sound, and UI
Project Status
Playable learning project. Android build and gameplay video are in progress.