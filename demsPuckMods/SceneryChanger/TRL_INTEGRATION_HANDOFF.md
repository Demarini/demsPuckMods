# TRL Integration via the Public Scenery API — Handoff

## TL;DR

Replace Toaster's Reskin Loader's broken `FullArenaSwapper` (reflects on
SceneryChanger's *private* `SceneLoadCoordinator.RequestLoad` + `SceneInformation`
internals) with a clean integration against `SceneryChanger.PublicAPI.SceneryLoaderAPI`
(the public API we just published). Ship as a PR to ckhawks/ToastersReskinLoader.

## Prerequisite work (done)

- **Public API** is live in SceneryChanger.dll. See `SCENERY_API_HANDOFF.md` (this
  folder) for the original brief — that work is now complete.
- **Docs**: `docs/scenery-loader.md` in this repo. Send PR reviewers there for
  the full API surface and semantics.
- **Reference consumer**: `C:\Users\demar\source\repos\SceneryApiTester\` — a
  sibling project that consumes the API via reflection. Mirrors exactly how TRL
  should call in (chat commands → `LoadScene` / `UnloadCurrentScene`, event
  subscription, `IsServerLocked` checks). **Copy-paste this as the starting
  point for the TRL integration.**

## Existing TRL surfaces we'll build on

TRL already has most of the structure we need — the "arena" reskin type is
plumbed end-to-end, just disabled because the integration is broken.

| File | What it does | Action |
|---|---|---|
| `src/swappers/FullArenaSwapper.cs` | Banix's reflection-on-private-internals. Reflects on `SceneLoadCoordinator.RequestLoad` (NonPublic, Static) and constructs `SceneryChanger.Model.SceneInformation` via reflected fields. | **Rewrite internals** against the public API. Keep the public surface (`Initialize`, `LoadArena`, `ScanAvailableArenas`) so callers don't change. |
| `src/ui/sections/FullArenaSection.cs` | The UI section — already has the "SceneryChanger missing" banner, the "no arenas in packs" empty state, and reads from `ReskinRegistry.GetReskinEntriesByType("arena")`. | Mostly leave alone. May want to add `IsServerLocked` indicator and disable Load buttons when locked. |
| `src/ReskinRegistry.cs` | Parses `reskinpack.json` files. `ReskinPack.Entry` already has `Type` and `PrefabName`. The string `"arena"` is currently commented out of `validTypes` (line ~18). | Re-enable `"arena"` in `validTypes`. Add new fields to `Entry` for bundle resolution (see "Pack entry shape" below). |
| `src/swappers/ArenaSwapper.cs` | Separate from FullArena — handles arena reskinning (textures, materials). Unrelated to scenery loading. | Don't touch. |

## What changes inside `FullArenaSwapper`

Replace the entire reflection block with a thin wrapper over the public API.

**Old (~lines 56–110 of FullArenaSwapper.cs):**

```csharp
var assembly = Assembly.LoadFrom(sceneryChangerPath);
sceneLoadCoordinatorType = assembly.GetType("SceneryChanger.Services.SceneLoadCoordinator");
sceneInformationType = assembly.GetType("SceneryChanger.Model.SceneInformation");
requestLoadMethod = sceneLoadCoordinatorType.GetMethod("RequestLoad",
    BindingFlags.NonPublic | BindingFlags.Static);
// ... constructs SceneInformation via reflected fields ...
```

**New:**

```csharp
apiType = Type.GetType("SceneryChanger.PublicAPI.SceneryLoaderAPI, SceneryChanger");
if (apiType == null) { isInitialized = false; return; }

loadSceneMethod   = apiType.GetMethod("LoadScene",          BindingFlags.Public | BindingFlags.Static);
unloadMethod      = apiType.GetMethod("UnloadCurrentScene", BindingFlags.Public | BindingFlags.Static);
getCurrentMethod  = apiType.GetMethod("GetCurrentScene",    BindingFlags.Public | BindingFlags.Static);
isLockedProp      = apiType.GetProperty("IsServerLocked",   BindingFlags.Public | BindingFlags.Static);
onSceneLoaded     = apiType.GetEvent("OnSceneLoaded",       BindingFlags.Public | BindingFlags.Static);
onSceneUnloaded   = apiType.GetEvent("OnSceneUnloaded",     BindingFlags.Public | BindingFlags.Static);

// Subscribe handlers via Delegate.CreateDelegate (see SceneryApiTester/ApiReflection.cs
// — the (object) handler binds to Action<SceneInfo> via reference-input contravariance).
```

`LoadArena(bundleName, prefabName, workshopId)` becomes:

```csharp
public static void LoadArena(string folderPath, string prefabName, string skyboxName = null)
{
    if (!isInitialized) { /* log */ return; }
    if ((bool)isLockedProp.GetValue(null, null)) {
        Plugin.LogWarning("[FullArena] Server has locked the current scene; load refused.");
        return;
    }
    bool ok = (bool)loadSceneMethod.Invoke(null, new object[] { folderPath, prefabName, skyboxName });
    if (!ok) Plugin.LogWarning("[FullArena] LoadScene returned false (validation failed).");
}
```

Add `UnloadArena()` paralleling it. Delete `ScanAvailableArenas` (and the local
`availableArenas` cache) — discovery comes from `ReskinRegistry` (TRL's pack
system), not from the API.

## Pack entry shape — `reskinpack.json`

Today `ReskinPack.Entry` has `Type` and `PrefabName`. For arena entries it needs
enough to resolve to an absolute `folderPath` (the `AssetBundles` dir the public
API expects).

**Proposed shape (additive — non-arena entries unaffected):**

```json
{
  "name": "My Custom Arena Pack",
  "entries": [
    {
      "type": "arena",
      "displayName": "Outdoor Hockey",
      "prefabName": "OutdoorHockey",
      "assetBundleFolder": "AssetBundles",
      "skyboxName": ""
    }
  ]
}
```

| Field | Meaning |
|---|---|
| `type` | Must be `"arena"`. Re-enable it in `validTypes`. |
| `displayName` | What shows in the TRL UI list (optional; fall back to prefab name). |
| `prefabName` | Root prefab inside the bundle. |
| `assetBundleFolder` | Path **relative to the pack folder** that contains the bundle + `AssetInformation.json`. TRL resolves this to an absolute path at load time. |
| `skyboxName` | Optional legacy override; bundle-baked skybox in `AssetInformation.json` wins. |

At load time `FullArenaSwapper.LoadArena` receives the absolute resolved folder:

```csharp
string absFolder = Path.Combine(pack.PackFolder, entry.AssetBundleFolder);
FullArenaSwapper.LoadArena(absFolder, entry.PrefabName, entry.SkyboxName);
```

This sidesteps the API's `ListAvailableScenes` entirely — TRL stays in charge of
its own discovery via the reskinpack ecosystem.

## Wiring events into the UI

Subscribe once during `FullArenaSwapper.Initialize` and update UI state when
either event fires. The events fire for **every** load source (server directive,
local config fallback, or our own API call), so the UI can stay in sync even when
the scene was loaded by something other than TRL.

```csharp
static void HandleOnSceneLoaded(object sceneInfo) {
    // GetCurrentScene() returns this same object — TRL can read DisplayName/BundleName via reflection.
    FullArenaSection.OnSceneStateChanged?.Invoke();
}
static void HandleOnSceneUnloaded() {
    FullArenaSection.OnSceneStateChanged?.Invoke();
}
```

Then `FullArenaSection` can highlight the currently-active arena in its list, and
gray out controls when `IsServerLocked == true`.

## Stretch goal: edit AssetInformation per-arena

Once load/unload works end-to-end, the per-bundle `AssetInformation.json` settings
(skybox, music, ambient, custom ambient, glass, etc.) become editable in the TRL
UI. Pattern:

- The arena list shows entries; click to expand
- Expanded view reads `AssetInformation.json` next to the bundle, lets the user
  tweak fields, writes back to disk
- A "Reload" button calls `UnloadCurrentScene` + `LoadScene` to apply
- Document this as user-mutable client-side overlays — not a server concept

Not in scope for the initial PR. Mention it in the PR description as a follow-up
so reviewers see the roadmap.

## Things to flag to Toaster in the PR description

These are real issues we found while building/diagnosing the integration. Worth
flagging even though they're separate from the integration itself:

1. **Stale libs.** `ToastersReskinLoader/libs/Unity.InputSystem.dll` is 1.16,
   current game ships 1.19. `System.Text.Json.dll` is 8.0, game ships 10.0.
   Anyone cloning + building gets a DLL that fails to type-load at runtime.
   Fix: commit refreshed libs, or document that they need to be pulled from
   `Puck_Data/Managed/`.
2. **`SharpConfig` PackageReference is unused** but ships with the build (default
   `<Private>true</Private>`). The resulting `SharpConfig.dll` lands in the
   plugin folder, sorts alphabetically before `ToasterReskinLoader.dll`, and
   makes Puck's loader pick the wrong DLL with the misleading error
   "IPuckPlugin missing from assembly". Fix:
   `<PackageReference Include="SharpConfig" ... PrivateAssets="all" />`, or
   just drop the dependency. (See memory `reference-puck-plugin-loader-behavior`.)
3. **`Unity.InternalAPIEngineBridge.003.dll`** in libs was renamed to `.004.dll`
   upstream. We swapped this locally.

## Open questions to resolve during the PR

- Does the existing `ReskinRegistry` parse logic gracefully ignore unknown
  optional fields in `Entry`? (If yes, adding `AssetBundleFolder`/`SkyboxName`
  is purely additive. If it strict-mode rejects unknown fields, packs without
  them break — need migration plan.)
- Is there an established TRL pattern for "subscribe to an external mod's event"?
  (FullArenaSwapper today does one-shot reflection invocation; this'd be a new
  pattern for them.)
- Does TRL need to coordinate with the practice/multiplayer modes? Our
  `IsServerLocked` covers multiplayer; practice mode just always returns false.
- Should TRL's UI show *which* source loaded the current scene (Server / Config
  / Client)? Adds clarity but a new visual element.

## Reference points

- **API docs**: `docs/scenery-loader.md` in this repo
- **Reference consumer**: `C:\Users\demar\source\repos\SceneryApiTester\`
- **Original integration brief**: `SCENERY_API_HANDOFF.md` (this folder) —
  context on why we built the public API in the first place
- **Memory `project-toaster-integration-state`**: archeology on Banix's
  abandoned integration, Toaster's "leg pads only" mode, etc.
- **Memory `feedback-cross-mod-integration`**: why we went loose-coupling

## Carryover cleanup from the original handoff

- [ ] Remove `E:\SteamLibrary\steamapps\common\Puck\Plugins\TrlDiag\` once
  integration work is solid (leftover diagnostic mod).
- [ ] Keep `C:\Users\demar\source\repos\TrlDiag\` around as a harness for the
  next "TRL won't load" mystery.
