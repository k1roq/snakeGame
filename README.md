# Console Snake (C#)

A classic console-based Snake game written in C# from scratch. Built to practice core programming concepts, data structures, decomposition, and the game loop.

## Features
- Renders the game field, walls, snake (`O` for head, `o` for body), and food (`A`) in the console.
- Non-blocking arrow key controls (`Console.KeyAvailable`) with anti-reversal logic (prevents turning 180° into yourself).
- Random food spawning that avoids placing food on the snake's body.
- Snake growth and score tracking (`score`).
- Boundary and self-collision detection.
- Compensates for the non-square aspect ratio of console fonts using different frame delays for vertical and horizontal movement (`Thread.Sleep`).

## Controls
- `↑` `↓` `←` `→` — change direction.
