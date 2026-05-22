# Scenery Loader + TRL Integration — Post-Integration Handoff

## TL;DR

The work spec'd in `SCENERY_API_HANDOFF.md` and `TRL_INTEGRATION_HANDOFF.md` is **done**. SceneryLoader has a stable public API (ApiVersion 1), TRL is integrated against it, the user-facing docs are at `docs/scenery-loader.md`, and both have been exercised in practice + multiplayer + disconnect flows.

End-user/integrator docs: **`docs/scenery-loader.md`** — that's the source of truth for API surface, manifest formats, overlay behavior, etc. This file is process/state-focused, not API-focused.

## State of the world

| Component | Repo | Where it lives | Publish state |
|---|---|---|---|
| SceneryLoader DLL | this repo | `demsPuckMods/SceneryChanger/` | **Published** to Workshop `3566470321` |
| DanceClub scenery bundle | this repo | `demsPuckMods/SceneryMaps/DanceClub/` | **Published** to Workshop `3724541004` |
| ToasterReskinLoader DLL | `C:\Users\demar\source\repos\ToastersReskinLoader\` | sibling repo, local branch | **Not pushed / not PR'd** (per user direction — keep local until ready to upstream) |
| Reference API consumer | `C:\Users\demar\source\repos\SceneryApiTester\` | sibling repo | Local only, kept as reusable harness |

Workshop subscriptions already carry the bundled `reskinpack.json` files (so subscribers get TRL integration automatically when TRL is installed). The DLL behaviors and the static API surface are in sync between local source and workshop.

## What shipped

### SceneryLoader (public API, ApiVersion 1)

Methods on `SceneryChanger.PublicAPI.SceneryLoaderAPI`:

- `ListAvailableScenes()`, `ListPrefabsInBundle(folderPath)`
- `LoadScene(folderPath, prefabName, skyboxName)`, `UnloadCurrentScene()`
- `GetCurrentScene()`, `IsServerLocked` property
- `OnSceneLoaded`, `OnSceneUnloaded` events
- Live mutators: `SetMusicVolume`, `SetAmbientAudioVolume`, `SetGoalCrowdNoiseVolume`, `SetMusicEnabled`, `SetAmbientAudioEnabled`, `SetGlassEnabled`

`SceneInfo` DTO: `FolderPath`, `BundleName`, `DisplayName`, `IsEncrypted`.

### SceneryLoader bug fixes / behavior changes

- **`AssetInformation.local.json` overlay** — sparse sidecar merges on top of base in `BundleResolver.TryLoadAssetInformation`. Survives workshop updates.
- **`RinkSceneState` resets on any scene transition** — was previously stale after server disconnect → locker_room, making `IsServerLocked` report `true` indefinitely. Fixed in `SceneLoadCoordinator.ClearActiveSceneState` called from `RinkOnlyPruner.OnSceneLoaded`.
- **`PopulateGameObjectLists` includes inactive GameObjects** — `FindObjectsInactive.Include`. Without this, hidden glass (or any other hidden vanilla element) was dropped from tracking, breaking subsequent show-toggles.
- **Music/ambient clips always pre-load if path is valid**, regardless of `*Enabled` defaults. Lets `SetMusicEnabled` / `SetAmbientAudioEnabled` toggle via `Play`/`Stop` instead of having to lazily kick off the clip-load coroutine on first enable.
- **`ListPrefabsInBundle` reuses already-loaded bundles** via `AssetBundle.GetAllLoadedAssetBundles()`. Previously failed (returned empty) when asked about the currently-active bundle because Unity refuses `LoadFromFile` on something already in memory.
- **`LoadScene` mirrors choice into `SceneryLoaderConfig.local.json`** — keeps API-driven loads and the practice/local-fallback config-driven loads in sync. Without this, entering practice could overwrite the API's choice with the stale config.
- **`UnloadCurrentScene` flips `useSceneLocally` to false** in the config so practice-mode auto-load skips after an explicit unload.

### TRL changes (local only)

- Re-enabled `"arena"` in `ReskinRegistry.ReskinTypes`.
- Migrated `fullArenaBundle/Prefab/WorkshopId` profile fields → single `fullArena` `ReskinEntry` (matches the `ReskinReference` pattern every other reskin type uses).
- Rewrote `FullArenaSwapper.cs` to bind via `Type.GetType("SceneryChanger.PublicAPI.SceneryLoaderAPI, SceneryChanger")` and all the public API methods. Deleted Banix's private-internals reflection (`SceneLoadCoordinator.RequestLoad`, `SceneInformation` field-poking, the filename-heuristic `DeterminePrefabName`, the `ScanWorkshopArenas`/`ScanStandardPaths` scaffolding).
- New arena pack entry shape — `{ "type": "arena", "name": "...", "bundleName": "...", "prefabName": "..." }`. Resolved at load time via `ListAvailableScenes` (not via `path`). `path` is unused for arena entries; `ReskinRegistry.LoadPackDirectory` skips path resolution for them.
- `FullArenaSection` — typed `PopupField<ReskinEntry>` dropdown, "Edit Current Scene" panel that reads merged `AssetInformation.json` + `AssetInformation.local.json` and renders live toggles/sliders with debounced auto-save.
- `LoadArena` returns a `LoadArenaResult` (success bool + error message), surfaced in the UI as red status with auto-clear after 5s. Reverts dropdown selection on failure.
- Pre-validates prefab existence via `ListPrefabsInBundle` before calling `LoadScene` (catches typo'd `prefabName` upfront).
- `PathManager.ResolveWorkshopRoot` derives the workshop path dynamically from the install location (was hardcoded to `C:\Program Files (x86)\Steam\...` which doesn't work cross-drive).
- Auto-reapply on `OnSceneUnloaded` so the user's TRL selection follows them through scene transitions (e.g. disconnect → main menu, the saved arena auto-loads).

### Source-side reskinpack.json files

Two pack manifests now ship with their respective workshop items:

- `demsPuckMods/SceneryChanger/reskinpack.json` → exposes the bundled OutdoorHockey arena via TRL. Copied alongside the DLL via `PostBuildMoveDll` in `SceneryLoader.csproj`.
- `demsPuckMods/SceneryMaps/DanceClub/reskinpack.json` → exposes DanceClub. Picked up automatically by `publish.ps1 map DanceClub` (the whole source folder is the workshop contentfolder).

Subscribers to either workshop item get TRL integration automatically when TRL is installed; without TRL, the file is inert.

## Decisions worth knowing about (so future-you doesn't relitigate)

- **`AssetInformation.local.json` is sparse, not a full copy.** Author updates to `AssetInformation.json` flow through for any field the user hasn't customized. `JsonConvert.PopulateObject` semantics — only fields present in the local file override.
- **Arena entries don't bundle their own bundle.** Pack authors reference a SceneryLoader bundle by `bundleName`; TRL resolves at load time via `ListAvailableScenes`. Avoids the "redistribute someone else's bundle" awkwardness and keeps TRL packs tiny.
- **`reskinpack.json` lives at the workshop item ROOT**, not inside `AssetBundles/`. TRL only scans the immediate workshop child folder. Tried scanning `AssetBundles/` too at one point and reverted on user direction — kept TRL's scanning behavior unchanged.
- **`LoadScene` persists the chosen scene to `SceneryLoaderConfig.local.json` (`useSceneLocally=true`).** This was decided over adding a separate `SetLocalSceneInformation` API method — the API consumer is implicitly the user's "current local preference" so it should always be in sync with the config. Any future API consumer gets this behavior for free. If a manual-config workflow ever needs to coexist, this is the first thing to reconsider.
- **Encrypted bundle support (`contentKey64` in API) was prototyped then shelved.** Reverted in Task #18. The plumbing is straightforward (4th param to `LoadScene`, `ContentKey64` field on `ReskinEntry`) but the UX story for "user pastes their patron-gated key" requires real UI work we didn't want to do speculatively. SceneryLoader's existing config-file path (`SceneryLoaderConfig.local.json.contentKey64`) still works for the niche case.
- **TRL `useGlass`, `musicEnabled`, `ambientAudioEnabled` are all live-toggleable.** Audio clips pre-load on scene setup so `SetMusicEnabled` is just `Play()`/`Stop()` on the existing source. There's a "Reload Scene" button in the editor as an escape hatch — currently nothing actually requires a reload, but kept for re-reading `AssetInformation.local.json` after external edits.

## Known loose ends

1. **TRL has not been pushed or PR'd.** User wants to land it locally first. When ready, target `ckhawks/ToastersReskinLoader`. The branch has all of our changes — file structure, dropdowns, scene editor, profile migration. Worth a clean rebase / commit-squashing pass before PR.
2. **Stale `E:/SteamLibrary/steamapps/common/Puck/Temp/SceneryLoader/SceneryChanger.dll`** — 2025-09 era, pre-PublicAPI. Not currently in load path but a footgun if anything ever scans `Temp/`. Should just delete that whole `Temp/SceneryLoader/` folder.
3. **Things the PR description should also flag to ckhawks** (carryover from `TRL_INTEGRATION_HANDOFF.md`):
   - Stale libs in TRL: `Unity.InputSystem.dll` 1.16 vs game's 1.19, `System.Text.Json.dll` 8.0 vs 10.0
   - `SharpConfig` PackageReference is unused but ships with the build; sorts alphabetically before `ToasterReskinLoader.dll` and causes "IPuckPlugin missing" loader errors. Fix: `PrivateAssets="all"` or drop the package.
   - `Unity.InternalAPIEngineBridge.003.dll` was renamed to `.004.dll` upstream.
4. **API versioning policy isn't tested in anger yet.** `ApiVersion = 1` constant is there. We bumped to 2 once (contentKey64) then reverted before publish. First real version bump will exercise whether reflection consumers actually check it (TRL doesn't currently; should we add an early-bind check?).
5. **`docs/scenery-loader.md`'s "Reference implementation" pointer is `C:\Users\demar\source\repos\SceneryApiTester\` (machine-local path).** Fine for a personal handoff but probably wants to be a public URL before this doc gets shared.
6. **No formal test suite for any of this.** All testing has been manual. The flows are well-trodden by now (load/unload/disconnect/server-push/practice/scene-edit) but a regression-test harness would help on future game updates.

## Files to look at first when picking back up

| Concern | Start here |
|---|---|
| Public API surface | `demsPuckMods/SceneryChanger/PublicAPI/SceneryLoaderAPI.cs` |
| Scene load coordinator (server vs local vs practice logic) | `demsPuckMods/SceneryChanger/Services/SceneLoadCoordinator.cs` |
| Bundle resolution + AssetInformation overlay merge | `demsPuckMods/SceneryChanger/Services/BundleResolver.cs` |
| Scene discovery rules | `demsPuckMods/SceneryChanger/Services/SceneAssetDiscovery.cs` |
| Asset hiding/showing (glass etc.) | `demsPuckMods/SceneryChanger/Services/RemoveArena.cs` |
| TRL's API binding + LoadArena flow | `ToastersReskinLoader/src/swappers/FullArenaSwapper.cs` |
| TRL's editor UI | `ToastersReskinLoader/src/ui/sections/FullArenaSection.cs` |
| TRL's reskinpack arena entry shape | `ToastersReskinLoader/src/ReskinRegistry.cs` (look at the comment block above `ReskinEntry`) |

## Superseded handoffs (safe to delete)

- `SCENERY_API_HANDOFF.md` — the "build a public API" brief. Done.
- `TRL_INTEGRATION_HANDOFF.md` — the "rewrite FullArenaSwapper against the public API" brief. Done.

Both have served their purpose; keeping them around is now misleading because they describe TODO state. Recommend deleting once this handoff is acknowledged.

## How to re-publish (cheatsheet)

```powershell
# Re-publish SceneryLoader DLL + bundled OutdoorHockey + reskinpack.json:
.\publish.ps1 SceneryLoader "<changenote>"

# Re-publish a scenery map (e.g. DanceClub) — no build, just folder upload:
.\publish.ps1 map DanceClub "<changenote>"

# Publish everything active in workshop.json (mods only):
.\publish.ps1 all "<changenote>"
```

The build target paths are isolated to `E:\SteamCMD\staging\` during publish, so your live game install isn't touched. After publishing, Steam syncs the user-facing workshop folder.
