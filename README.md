# Tank Game Assessment AIE 2023

My C# tank game, made in 2023 as a student assessment at the Academy of Interactive Entertainment (AIE). It uses only [Raylib](https://www.raylib.com/) (through [Raylib-cs](https://github.com/ChrisDill/Raylib-cs)) for the window, drawing, input and audio, so the game loop, game objects, components and transforms are part of this project rather than an engine.

It is a small sandbox: drive the tank around, aim the turret separately and fire.

![The tank firing, with tread marks behind it](Screenshots/tank-game.png)

## Controls

| Key | Action |
| --- | --- |
| W / S | Drive forwards / backwards |
| A / D | Turn the tank left / right |
| Q / E | Turn the turret left / right |
| Space | Fire (when you let go of the key) |
| Esc | Quit |

## How to run it

You need the [.NET SDK](https://dotnet.microsoft.com/download), version 7 or newer.

**Command line**

```
git clone https://github.com/AsherFarag/Tank-Game-Assessment-AIE-2023.git
cd Tank-Game-Assessment-AIE-2023
dotnet run --project "Tank Game"
```

**Visual Studio 2022:** open `Tank Game.sln` and press F5.

Raylib-cs is downloaded from NuGet on the first build. The project targets .NET 7 and will also run on a newer .NET if 7 isn't installed.

## What's in it

- **Transform hierarchy** (`Transform.cs`): local and global position, rotation and scale using 3x3 matrices. The turret is a child of the tank and the fire point is a child of the turret, so each one follows its parent. Matrices are only rebuilt when something has changed.
- **Game objects and components** (`GameObject.cs`, `Component.cs`): sprites, movement and player input are components attached to game objects.
- **Game loop** (`EngineAPI.cs`): opens the window, then updates and draws every registered object each frame.
- **Sprites** (`SpriteRenderer.cs`): draws textures around a pivot point, with simple frame animation.
- **Projectiles** (`Projectile.cs`, `RigidBody2D.cs`): shells leave from the end of the barrel and are removed when they go off screen.
- **Particles** (`Particle.cs`, `Particles/`): tread marks behind the tank and an animated puff of smoke when it fires.
- **Audio** (`AudioManager.cs`): engine, turret and firing sounds.

`MathClasses.dll` is a prebuilt maths library that provides `Vector3` and `Matrix3`. Its source isn't in this repo.

## Credits

- Sprites: Top-down Tanks by [Kenney](https://www.kenney.nl), released under CC0. Most of the pack is in `Tank Game/kenney_top-down-tanks`.
- Sounds: simple generated effects made for this project, standing in for the original files, which are no longer available.
