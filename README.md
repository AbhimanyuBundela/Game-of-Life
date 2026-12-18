# Game of Life

A Unity implementation of Conway's Game of Life with configurable grid and cell rules.

## Project details

- **Engine:** Unity 2020.2.0f1
- **Language:** C#
- **Concept:** cellular automaton using live/dead cells and neighbor-count rules.
- **Configuration:** the project scripts expose grid and rule configuration; inspect the scene UI for the available controls.

## Open the project

1. Install Unity **2020.2.0f1** using Unity Hub.
2. Clone or download this repository.
3. Add the repository folder in Unity Hub and open it with the specified Editor version.
4. Wait for Unity to resolve packages and import assets.
5. Open the Game of Life scene from the Project window and press **Play**.

## Core scripts

- `Cell.cs` — represents an individual cell and updates its alive/dead visual state.
- `GameRules.cs` — manages the grid, neighbor counts, generation updates and configurable life rules.

## How the simulation works

The simulation evaluates neighboring cells and applies the configured birth/survival rules to produce successive generations. Change the grid and rule settings in the project UI to experiment with different patterns.

## Repository layout

- `Assets/` — scenes, scripts, prefabs and visual assets.
- `Packages/manifest.json` — Unity package dependencies.
- `ProjectSettings/` — Unity project settings.

## Development

Keep Unity asset `.meta` files and project settings in version control. Generated caches, logs, build output and local IDE files are excluded by `.gitignore`.

Exact UI controls and platform build settings should be confirmed in the Editor before publishing.
