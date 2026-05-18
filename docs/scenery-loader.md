# Scenery Loader

A Puck mod that replaces the vanilla rink hangar with custom Unity asset bundles —
arenas, dance clubs, outdoor settings, whatever a bundle author ships. Bundles
discovered on disk via an `AssetInformation.json` marker file; loads are driven by
config (per-client or per-server) and an optional reflection-discoverable API for
other mods to call into.

This document is split by audience:

- [**Client-side usage**](#client-side-usage) — players running the mod locally
- [**Server-side usage**](#server-side-usage) — server operators pushing scenes to clients
- [**Integration API**](#integration-api) — mod authors integrating with SceneryLoader

---

## Client-side usage

### Install

Subscribe to the **SceneryLoader** mod on the Steam Workshop and enable it in the
in-game mod manager. Subscribe to any scene bundles you want (DanceClub, OutdoorHockey,
etc.) the same way — each is a separate workshop item that drops a folder with an
asset bundle and an `AssetInformation.json` into your `Plugins/` directory.

> Want to build your own scenes?
> See [Authoring your own scene bundles](#authoring-your-own-scene-bundles).

### Config file

```
<game-or-server-root>/Config/SceneryLoader/SceneryLoaderConfig.local.json
```

Shape:

```json
{
  "sceneInformation": {
    "bundleName": "outdoorhockey",
    "prefabName": "OutdoorHockey",
    "skyboxName": "FS013_Rainy",
    "useSceneLocally": true,
    "contentKey64": ""
  }
}
```

| Field | Purpose |
|---|---|
| `bundleName` | File name of the asset bundle (no extension) |
| `prefabName` | Root prefab inside the bundle to instantiate |
| `skyboxName` | Material name in the bundle to apply as the skybox (optional; bundle-baked skybox wins if set) |
| `useSceneLocally` | If `true`, load this scene whenever the server hasn't pushed its own |
| `contentKey64` | Base64 key for `.abx` encrypted bundles; leave empty for raw bundles |

A `SceneryLoaderConfig.path.json` sits next to it and can redirect the config
directory if you want to share configs across multiple game installs:

```json
{ "configDirectory": "C:/Users/me/Documents/PuckConfigs" }
```

Empty/missing = use the default location.

### When the local config takes effect

Each time `level_default` loads, a 3-second window opens. The coordinator waits
for a server-pushed scene during that window:

1. **Multiplayer, server pushes a scene**: server wins, `useSceneLocally` is ignored
2. **Multiplayer, server is silent for 3s**: falls back to local config if `useSceneLocally=true`
3. **Practice mode**: never waits — local config loads immediately if `useSceneLocally=true`

### Chat commands

| Command | What it does |
|---|---|
| `/sl help` | List scenery commands and current volumes |
| `/slMusicVolume <0-100>` | Set music volume |
| `/slAmbientVolume <0-100>` | Set ambient audio volume |
| `/slGoalCrowdNoise <0-100>` | Set goal-crowd-noise volume |

These run server-side and are most useful in practice / hosted-by-player matches
(where you are the server). On dedicated servers, the operator runs them.

---

## Server-side usage

### Pushing a scene to all clients

Set the same `SceneryLoaderConfig.local.json` shape on the dedicated server. When
a client joins, the server broadcasts a `!LoadMap <encoded scene>` chat message to
that client (via the server-only `UIChatControllerPatch.SyncComplete_Postfix`), and
the client's scene loader picks it up automatically.

```
<server-root>/Config/SceneryLoader/SceneryLoaderConfig.local.json
```

The `useSceneLocally` field has no effect server-side — the server always pushes
its `sceneInformation` to joiners. The field controls what *clients* do when no
server directive arrives.

### Server lock guarantee

When the server has pushed a scene, the client cannot override it locally via the
modder API. `SceneryLoaderAPI.LoadScene` and `SceneryLoaderAPI.UnloadCurrentScene`
both refuse and return `false` while `IsServerLocked` is true — this lasts until
the next scene transition (when the coordinator runs again and picks a fresh
source).

Lock states:

| Current scene source | `IsServerLocked` | Client API allowed? |
|---|---|---|
| `Server` (pushed via `!LoadMap`) | `true` | No |
| `LocalConfig` (3s timeout fallback) | `false` | Yes |
| `ClientApi` (loaded by a mod) | `false` | Yes |
| `None` (vanilla rink) | `false` | Yes |

### Dedicated server folder layout

Dedicated servers (running `Puck.exe` under `steamapps/common/Puck`) put configs
under the server install root rather than the user's data folder. The mod
auto-detects this via `NetworkManager.Singleton.IsServer && !IsClient` and picks
the right root. No manual setup needed.

### Audio commands

The audio volume commands (`/slMusicVolume`, etc.) modify state on the host process.
On a dedicated server, the host is the server itself — these commands tune what
plays back through the server, which generally has no audio. Practical effect is
limited to player-hosted matches.

### Authoring your own scene bundles

The companion Unity project provides the editor tooling for building scene
bundles that SceneryLoader can consume:

**https://github.com/Demarini/SceneryLoaderUnityProject**

Open it in Unity, set the `assetBundleName` on your scene's root prefab, then use
the **Tools → Bundles → Build Selected Bundle…** menu (the "Scenery Bundle" window)
to:

- Build and (optionally) encrypt the asset bundle to `.abx`
- Pick which prefab is the scene root
- Configure per-bundle behavior (glass, ambient light, shadows, reflections, lights, music, ambient audio, **skybox material**, goal crowd noise volume) — all baked into `AssetInformation.json` alongside the bundle
- Copy any referenced audio files (mp3) next to the bundle

The output folder (`Build/AssetBundles/` by default) becomes the contents of a
`Plugins/<YourMod>/AssetBundles/` folder when distributed. Ship it via Steam
Workshop and clients/servers can consume it like any other scenery bundle.

---

## Integration API

For other Puck mods that want to programmatically list, load, or unload scenes.
The API is designed for **reflection-only consumption** so caller mods don't need
a hard reference to `SceneryChanger.dll` (they survive version drift better).

### Discovery

```csharp
Type apiType = Type.GetType("SceneryChanger.PublicAPI.SceneryLoaderAPI, SceneryChanger");
if (apiType == null) {
    // SceneryLoader is not installed or hasn't loaded yet.
}
```

If `apiType` is null at startup, try again on-demand later — Puck's mod loader is
alphabetical, so a caller mod whose name sorts before `SceneryLoader` will see a
null bind during its own `OnEnable`.

### Surface

```csharp
namespace SceneryChanger.PublicAPI
{
    public static class SceneryLoaderAPI
    {
        public const int ApiVersion = 1;

        // Discovery
        public static IReadOnlyList<SceneInfo> ListAvailableScenes();
        public static IReadOnlyList<string>    ListPrefabsInBundle(string folderPath);

        // Load / unload
        public static bool LoadScene(string folderPath, string prefabName, string skyboxName = null);
        public static bool UnloadCurrentScene();

        // State
        public static SceneInfo GetCurrentScene();   // null = vanilla rink
        public static bool      IsServerLocked { get; }

        // Events
        public static event Action<SceneInfo> OnSceneLoaded;
        public static event Action            OnSceneUnloaded;
    }

    public sealed class SceneInfo
    {
        public string FolderPath  { get; set; }   // e.g. ".../Plugins/DanceClub/AssetBundles"
        public string BundleName  { get; set; }   // e.g. "danceclub"
        public string DisplayName { get; set; }   // parent folder name, e.g. "DanceClub"
        public bool   IsEncrypted { get; set; }   // true if bundle is .abx
    }
}
```

### Discovery rules

A folder counts as a scenery asset iff:

- It lives under `Plugins/<modname>/AssetBundles/`
- It contains an `AssetInformation.json` marker
- It contains exactly one bundle file (extension is `""`, `.unity3d`, `.abx`, or `.bundle` — `.mp3`/`.png`/`.manifest`/`.json`/the master manifest are excluded)

`ListAvailableScenes` is cheap (folder scan only — no bundles opened).
`ListPrefabsInBundle` opens the bundle synchronously to enumerate `.prefab` assets.
Encrypted (`.abx`) bundles can't be enumerated without a key, so the call returns
an empty list with a warning logged.

### `skyboxName` precedence

Resolution order at load time:

1. `AssetInformation.json`'s `skyboxName` (bundle author baked it in) — **wins**
2. `SceneInformation.skyboxName` from config or the API's `skyboxName` argument
3. Neither — no skybox applied

The third `skyboxName` argument on `LoadScene` exists only as a legacy fallback
for older bundles. Modern bundles bake their skybox via the **Scenery Bundle**
editor window.

### Server-lock awareness

```csharp
bool locked = (bool)apiType.GetProperty("IsServerLocked").GetValue(null, null);
if (locked) {
    // UI hint: scene is server-controlled, don't offer override
}
```

Both `LoadScene` and `UnloadCurrentScene` return `false` and log a warning when
locked. Check `IsServerLocked` before invoking if you want a friendlier UX.

### Events

`OnSceneLoaded` fires for **every** successful load — server-pushed, config-driven,
or API-initiated. Same for `OnSceneUnloaded`. Subscribe via reflection by
binding a delegate whose handler accepts `object` (CLR contravariance lets a
method with `(object)` bind to `Action<SceneInfo>`):

```csharp
EventInfo evt = apiType.GetEvent("OnSceneLoaded");
MethodInfo handler = typeof(MyMod).GetMethod(nameof(HandleSceneLoaded),
    BindingFlags.Static | BindingFlags.NonPublic);
Delegate del = Delegate.CreateDelegate(evt.EventHandlerType, null, handler, throwOnBindFailure: false);
evt.AddEventHandler(null, del);

static void HandleSceneLoaded(object sceneInfo)
{
    // Inspect sceneInfo via reflection on its DisplayName / BundleName / etc.
}
```

### Reference implementation

A complete reflection-based consumer lives at
`C:\Users\demar\source\repos\SceneryApiTester\` (separate solution, sibling to the
main mod repo). It implements chat commands (`/listScenes`, `/listPrefabs`,
`/loadScene`, `/unloadScene`, `/currentScene`) that exercise every API method and
both events. Use it as a copy-paste-able template.

### Versioning

`SceneryLoaderAPI.ApiVersion` is a `public const int`. Breaking changes to the
surface will bump the major version and (most likely) be released as
`SceneryLoaderAPI_v2` rather than mutating v1 — reflection callers will silently
break otherwise. Check `ApiVersion` at bind time if you want to fail loudly when
the loaded version doesn't match what your mod was built against.
