# Project Hero Rewired – Custom Stage Fix

A small **fix plugin** for **Sonic Project Hero Rewired** (BepInEx 6, IL2CPP) for custom mod stages.

## The bug

On a custom stage such as **Ghost Test**, after a quick restart (Q + R) or after re-entering the stage later in the same session, the player spawns stuck in place: animation and the stage timer run, but Sonic never moves and cannot complete the stage. Relaunching the game makes the stage work again until the next restart.

Cause: the custom stage loader disables `Physics.autoSimulation` while loading and normally turns it back on when loading finishes. On later entries/restarts the re-enable is skipped, so the game keeps running while Unity's physics simulation stays off. Rigidbody velocity builds up, but positions and trigger collisions never advance.

## What it does

- Watches active custom bundle stages after they finish loading.
- If gameplay is active (not paused/frozen, stage loaded) but `Physics.autoSimulation` is still off, it turns simulation back on, dismisses the loading-screen overlay, and resets the black screen fader (so death respawns aren't left on a black screen). Logs `Restored Physics.autoSimulation on '<scene>'`.
- Does nothing on built-in stages, hubs, or while a stage is loading/frozen.

## Installation

1. Install **BepInEx 6 (Unity IL2CPP x64)** and launch the game once.
2. Copy `PHR_CustomStageFix.dll` into `<Game Root>\BepInEx\plugins\`.
3. Launch the game.

Works alongside **PHR Consistent Start** and **PHR Time Attack Ghosts**.

## Configuration

In `BepInEx\config\com.phr.customstagefix.cfg`:

- `[Diagnostics] Debug Logging = false` — enables periodic player/physics diagnostics in `BepInEx\LogOutput.log`.

## Building from Source

```powershell
# Edit <GameDir> in PHR_CustomStageFix.csproj if your game path differs
dotnet build PHR_CustomStageFix.csproj -c Release
```

The compiled plugin is output to `bin\Release\net6.0\PHR_CustomStageFix.dll`.
