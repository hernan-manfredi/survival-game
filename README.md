# Dino Factions Survival

A Unity multiplayer survival-crafting prototype where player factions compete against each other while surviving hunger, thirst, resource scarcity, and roaming dinosaurs.

## What is implemented

- Unity project scaffold using Netcode for GameObjects and Unity Transport.
- Host, client, and server buttons available immediately in Play Mode.
- Server-authoritative players with faction assignment.
- Survival stats: health, hunger, thirst, and stamina.
- Harvestable world resources with rarity tiers: common, rare, epic, legendary, and divine.
- Runtime item database with tools, weapons, food, and materials.
- Crafting UI for escalating gear from Stone Axe to Divine Sun Hammer.
- Dinosaur AI for Raptors, Triceratops, Stegosaurus, and Tyrannosaurus.
- PvP damage between opposing factions and PvE combat against dinosaurs.
- Procedural arena, resource nodes, and dinosaur spawning from an empty scene.

## Run it

1. Open this folder in Unity 2022.3 LTS or newer.
2. Let Unity restore packages from `Packages/manifest.json`.
3. Create or open any empty scene.
4. Press Play.
5. Click `Host` for a local host, or run a second Unity/editor build and click `Client`.

## Controls

- `WASD`: move
- Mouse: look
- `Left Shift`: sprint
- `Left Click` or `E`: harvest resources or attack a target
- `Esc`: unlock cursor

## Current prototype notes

This is a code-first prototype: the world, prefabs, item definitions, recipes, UI, and network manager are created at runtime by `GameBootstrapper`. That keeps the project easy to open from a fresh folder, but the next production step would be converting the generated actors into real prefabs and a designed scene.
