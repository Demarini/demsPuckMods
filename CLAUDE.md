# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a C# mod collection for the Unity game **Puck** (a multiplayer hockey game). Mods are distributed via Steam Workshop and loaded at runtime by the game's built-in mod manager. The `Puck` project contains the decompiled `Puck.dll` and serves as the reference for patching targets. Since B1494 the game is split into several assemblies; their decompiles sit beside it as reference-only folders (not in the solution): `Puck.Core/` (EventManager, singleton bases, utils), `Puck.UI/` (every `UI*` class), `Puck.Bootstrap/`, `Puck.SocketIO/`. Current reference build: **B1692** (Dec 2026; see `MIGRATION_GUIDE_b1551.md` for the B1494/B1551 rewrite notes that still apply). `PuckNew/` is an older b897 tree kept for history.

## Build & Deploy

Build the solution with MSBuild or Visual Studio — there are no custom build scripts:

```bash
dotnet build demsPuckMods.sln
# or open demsPuckMods.sln in Visual Studio and build normally
```

Target framework: **.NET Framework 4.8**. All projects produce class library `.dll` outputs.

**Deployment:** Every mod's `.csproj` has a `PostBuildMoveDll` target that copies the compiled DLL to `$(PuckInstallDir)\Plugins\<ModName>\$(PuckBuildVersion)\`. Both properties are defined once in `demsPuckMods/Directory.Build.props` (`PuckInstallDir` currently `E:\SteamLibrary\steamapps\common\Puck`, `PuckBuildVersion` currently `B1692`). The versioned subfolder is mandatory: since B1494 the loader only enables a mod whose DLL sits in the newest `B<version>` folder not newer than the game, otherwise it is auto-disabled as incompatible. Bump `PuckBuildVersion` on every game update. When publishing to Steam Workshop, `publish.ps1` overrides `PuckInstallDir` to a staging folder so the live game install isn't touched; the staged `Plugins\<ModName>` folder (including its `B<version>` subfolder) is the workshop content root.

**Updating to a new game build:** refresh `libs/` from `Puck_Data/Managed` (keep old `Puck.dll` as `Puck.dll.<build>.bak`, never as `.dll`), re-decompile `Puck.dll` into `Puck/` and the satellites with `ilspycmd` (installed as a dotnet global tool), bump `PuckBuildVersion`, rebuild, then audit string patch targets, which fail at `PatchAll()` rather than at compile time.

**Steam Workshop publishing:** Use `publish.ps1` at the repo root. It reads `workshop.json` (the mod registry) and invokes SteamCMD. Common commands: `.\publish.ps1 list`, `.\publish.ps1 all "<changenote>"`, `.\publish.ps1 <ModName> "<changenote>"`. See `UPDATE_PLAYBOOK.md` for full workflow.

There are no tests or linting tools configured.

## Architecture

### Mod Lifecycle — `IPuckPlugin`

Every mod implements the `IPuckPlugin` interface (renamed from `IPuckMod` in b323) with two methods:

```csharp
public bool OnEnable();   // called when the mod loads; return false or throw → mod stays disabled
public bool OnDisable();  // called when the mod unloads
```

The game's static `ModManager` + `BasePlugin<T>` load the **first `*.dll`** (alphabetical, top level) in `Plugins/<Mod>/B<version>/`, find the first concrete class implementing `IPuckPlugin`, and invoke these methods. Keep dependency DLLs out of that folder or named to sort after the plugin DLL. Always `Debug.LogError` exceptions in `OnEnable` instead of swallowing them.

### Typed Event System (B1494+)

String events and the `*Controller` classes are gone. Game events are `readonly struct`s implementing `IServerEvent`, `IClientEvent` or `IEveryoneEvent`, dispatched through the static `EventManager` in `Puck.Core`:

```csharp
EventManager.Subscribe<PlayerSpawned>(OnPlayerSpawned);     // or hold an EventListener and Dispose() it in OnDisable
EventManager.Unsubscribe<PlayerSpawned>(OnPlayerSpawned);
```

Manager singletons (`MonoBehaviourSingleton<T>` / `NetworkBehaviourSingleton<T>`) no longer expose a public `Instance`; reach them via the reflection helper in `PuckUtilities` or `Object.FindFirstObjectByType<T>()`. Player lookups live on the static `PlayerRegistry`. Chat commands are `ChatCommand` records added to the active game mode's `ChatCommandRouter`; unregistered commands produce an "Unknown command" error for the player.

### Runtime Patching — HarmonyLib

Mods modify game behavior by monkey-patching Unity/game methods at runtime using HarmonyLib. The standard pattern across all mods:

```csharp
// OnEnable
private Harmony _harmony = new Harmony("com.author.ModName");
_harmony.PatchAll();

// OnDisable
_harmony.UnpatchSelf();
```

Patch classes use `[HarmonyPatch(typeof(TargetClass), "MethodName")]` attributes with `Prefix`, `Postfix`, or `Transpiler` inner methods. The decompiled `Puck` project is the source of truth for class/method names to target.

### Configuration

Mods that need persistence follow a consistent JSON config pattern:

- Config lives at `<GameInstallDir>/config/<ModName>Config.json`
- A `ModConfig` static class handles directory creation, file read/write, and deserialization via `Newtonsoft.Json`
- A `ConfigData` singleton holds typed properties with baked-in defaults — if the file is missing, defaults are used and the file is written on first save
- Some mods support a `.local.json` variant for settings that should survive workshop updates (e.g. `BannedWordsConfig.local.json`)

### Shared Library — `PuckUtilities`

`PuckUtilities` is a shared helper library referenced by other mods. Put cross-mod utilities here rather than duplicating them.

### Key Dependencies

| Library | Purpose |
|---|---|
| `0Harmony.dll` | Runtime method patching (core of all mods) |
| `Newtonsoft.Json` | Config serialization |
| `Unity.Netcode.Runtime` | Game's multiplayer networking layer |
| `Steamworks.NET` | Steam platform/workshop integration |
| `Puck.Core.dll` / `Puck.UI.dll` | Game satellite assemblies (events, singleton bases, all UI classes) |
| `Puck.SocketIO.dll` | Backend socket transport (replaced the SocketIOClient package in B1494) |
| `MonoMod.RuntimeDetour` | Low-level detour support (used by Harmony) |

All dependency DLLs live in the `libs/` folder and are referenced via wildcard in each `.csproj` (excluding `System.*` assemblies). Stale game DLLs kept for rollback must carry a `.bak` extension or the wildcard picks them up.

### Networking Patterns

The game uses **Netcode for GameObjects** (Unity Multiplayer). When patching networked behavior, be aware of:
- RPC naming convention: `Client_*Rpc()` for client-targeted, `Server_*Rpc()` for server-targeted
- `NetworkVariable<T>` for synced state — requires `NetworkVariableSerializationHelper` for custom types
- `PlayerInput` is the central hub for all player input state and is a frequent patch target
