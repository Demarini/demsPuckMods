# Scenery Loader Public API — Handoff

## TL;DR

Design and implement a stable public API on Dem's Scenery Loader (`SceneryChanger.dll`) so other mods — most concretely Toaster's Reskin Loader — can integrate via a reflection-discoverable contract instead of reflecting on the loader's private internals.

Architecture decision is already settled: **loose coupling via reflection-based discovery + stable public API surface**. See memory `feedback-cross-mod-integration` for the why. This doc covers the *what* and *where*.

## Cleanup TODO (before deleting this handoff)

- [ ] Remove `E:\SteamLibrary\steamapps\common\Puck\Plugins\TrlDiag\` once integration work is solid (it's a leftover diagnostic mod).
- [ ] The diagnostic project at `C:\Users\demar\source\repos\TrlDiag\` is a reusable harness — keep it around for next time the loader misbehaves.

## Why we're doing this

A third-party mod author (Banix) wrote an integration that calls into the SceneryLoader by reflecting on **private** internal types: `SceneryChanger.Services.SceneLoadCoordinator.RequestLoad` (NonPublic+Static) and reflection-set fields on `SceneryChanger.Model.SceneInformation`. That hack worked at one point, then broke / got disabled. A second author (Ponce) gave up entirely and regex-edited `SceneryLoaderConfig.local.json` from outside. Both inactive now — see memory `project-toaster-integration-state` for full archeology.

Both attempts signal real demand for programmatic access from outside this mod. The right answer is to **publish a stable public surface** so future authors don't have to scrape internals.

## Current state of SceneryLoader internals (relevant files)

- `Services/SceneLoadCoordinator.cs` — owns scene loading. Has the private `RequestLoad` method Banix reflects on.
- `Model/SceneInformation.cs` — DTO with `bundleName`, `prefabName`, `useSceneLocally`, `skyboxName`, `contentKey64`. Currently has public fields (Banix sets them directly via reflection).
- `Config/ModConfig.cs` — config persistence; controls `useSceneLocally` (Ponce was hacking this from outside).
- `Services/BundleResolver.cs`, `Services/BundleLoader.cs` — bundle/prefab loading. Worth exposing prefab discovery so external mods don't reinvent the filename-pattern heuristic Banix used.

The deploy target is `E:\SteamLibrary\steamapps\common\Puck\Plugins\SceneryLoader\SceneryChanger.dll`. Build with `dotnet build demsPuckMods/SceneryChanger/SceneryLoader.csproj -c Release` — auto-deploys via the project's `PostBuildMoveDll` target.

## Proposed public API surface (starting point — iterate)

Put it in a new file `PublicAPI/SceneryLoaderAPI.cs` to keep it visually separate from internals:

```csharp
namespace SceneryChanger.PublicAPI;

public static class SceneryLoaderAPI
{
    // Discovery
    public static IReadOnlyList<SceneInfo> ListAvailableScenes();
    public static SceneInfo GetCurrentScene();  // null if default arena

    // Load/unload
    public static bool LoadScene(string bundleName, string prefabName, string workshopId = null);
    public static bool LoadScene(SceneInfo scene);
    public static void UnloadCurrentScene();

    // Settings
    public static bool UseSceneLocally { get; set; }  // replaces Ponce's JSON poke

    // Events
    public static event Action<SceneInfo> OnSceneLoaded;
    public static event Action OnSceneUnloaded;
}

public sealed class SceneInfo
{
    public string BundleName { get; init; }
    public string PrefabName { get; init; }
    public string WorkshopId { get; init; }
    public string FolderPath { get; init; }
    public string DisplayName { get; init; }  // optional, from manifest if available
}
```

**Guiding principles:**
- Public `static` so reflection-based discovery from outside is one `Type.GetType("SceneryChanger.PublicAPI.SceneryLoaderAPI")` call.
- DTOs (`SceneInfo`) are pure data classes — no behavior, no methods that reference internal types. Keep them stable.
- Internal types (`SceneLoadCoordinator`, `SceneInformation`, etc.) stay private. The API is the contract; everything else is free to refactor.
- Version the API explicitly if you ever need to break it (`LoadScene_v1`, etc.) — reflection-based callers will break silently otherwise.

**Two things Banix's hack revealed are needed:**
1. **Prefab discovery from bundles.** His `DeterminePrefabName` filename heuristic ("contains 'outdoor' AND 'hockey' → 'OutdoorHockey'; else 'Arena'") is fragile. SceneryLoader knows how to enumerate prefabs in a bundle — expose that as `ListPrefabsInBundle(bundleName) : IReadOnlyList<string>`.
2. **Workshop-aware scene discovery.** Banix's code scans workshop folders directly because SceneryLoader didn't expose its own discovery. `ListAvailableScenes()` should already include workshop scenes so callers don't reinvent the scan.

## Where to start

1. Read `Services/SceneLoadCoordinator.cs` end-to-end — that's the engine the API wraps. Specifically `RequestLoad` (currently private) is the closest existing equivalent to `LoadScene`.
2. Read `Services/BundleResolver.cs` to understand how scenes/prefabs/bundles relate. The API DTOs should match the model already in use.
3. Build a minimal first cut: `ListAvailableScenes()` + `LoadScene(bundle, prefab)`. Skip events and `UseSceneLocally` until those two work end-to-end.
4. Write a tiny test mod that calls the API via reflection (mirroring how Toaster would call it). Put it in `C:\Users\demar\source\repos\` as a sibling — keep it out of the main solution. Drop in `Plugins/<TestMod>/`, launch game, see if it can load a scene.

## Things to flag to Toaster (optional — separate from API work)

If you decide to send an issue or PR to ckhawks's repo, these are real problems we found:

1. **Stale libs.** `ToastersReskinLoader/libs/Unity.InputSystem.dll` is version 1.16, current game ships 1.19. `System.Text.Json.dll` is 8.0, game ships 10.0. Anyone cloning + building today gets a DLL that fails to type-load at runtime. Fix: he should commit refreshed libs or document that they need to be pulled from `Puck_Data/Managed/`.
2. **SharpConfig PackageReference is unused.** `dotnet add package` was probably called once and the import never happened. Grep confirms zero `using SharpConfig` anywhere in `src/`. The resulting `SharpConfig.dll` ships in his output via the default `Private=true`, lands in the plugin folder, and sorts alphabetically before `ToasterReskinLoader.dll` — which makes the game's loader pick the wrong DLL and fail with "IPuckPlugin missing from assembly". (We hit this exact bug; see memory `reference-puck-plugin-loader-behavior`.) Fix: `<PackageReference Include="SharpConfig" ... PrivateAssets="all" />`, or just drop the dependency entirely.
3. **`Unity.InternalAPIEngineBridge.003.dll`** in his libs was renamed to `.004.dll` upstream. We already swapped this locally.

## Notes for next session

- The TrlDiag mod (at `C:\Users\demar\source\repos\TrlDiag\`) is your friend for any future "mod won't load" mystery — it dumps the game's `Plugin` class internals + invokes `Initialize()`/`Enable()` directly. Edit the hardcoded `TrlDllPath` in `Initialization.cs` for the target you want to debug, rebuild, redeploy.
- The user's decompiled `Puck/` and `PuckNew/` reference sources are at least one rename behind reality (they say `IPuckMod` and reference `Mod.cs`, but the running game uses `IPuckPlugin` via `BasePlugin<BasePluginState>` / `Plugin`). Don't rely on those sources for current loader behavior — read the live `Puck.dll` via reflection if anything looks off.
- User wants to retain ownership of SceneryLoader and keep it lightweight for server operators. Don't propose anything that bloats it or requires Toaster (or anyone) to merge SceneryLoader code into their mod. See memory `feedback-cross-mod-integration`.
