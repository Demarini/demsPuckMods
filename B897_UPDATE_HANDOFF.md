# Puck b897 Update — Session Handoff (2026-05-23)

Quick dump of what we did when Puck silently shipped b897 (no beta), broke every
chat-command mod, and required updating the Linode servers too. Use this as a
template the next time the dev pushes a non-beta game update.

---

## TL;DR

Three problems stacked on each other:

1. **Mod source breaks** — `ChatManager.Server_SendChatMessage` renamed/extended,
   and `Event_Server_OnChatCommand` moved from `VoteManagerController` →
   `BaseGameMode<TConfig>`. Affected 4 active mods (MOTD, SceneryLoader,
   PuckAIPractice, InputControl) — 10 patches total.
2. **Harmony open-generic detour limit** — patching `typeof(BaseGameMode<>)`
   compiles but throws `"not fully instantiated"` at `PatchAll`. Had to enumerate
   closed-generic instantiations instead.
3. **Linode servers were still on b323** — no auto-update on standalone Linux
   installs. New b897-compiled mods would crash on b323 type-load. Required a
   full server-binary refresh.

End state: all 6 active workshop mods rebuilt + republished; all 3 Linode
servers on b897; mods loading cleanly with no Harmony errors; `/goalieNew blue`
verified live.

Official reference: **`MIGRATION_GUIDE_b323_to_b897.md`** (in user's
`~/Downloads/`). Dev-authored, thorough; read it first next time.

---

## What changed in b897 (parts that bit us)

| Surface | b323 | b897 |
|---|---|---|
| `ChatManager.Server_SendChatMessageToClients(string, ulong[])` | took `(string, ulong[])` | renamed to `Server_SendChatMessage(string content, string color, params ulong[] clientIds)` — color inserted in the middle |
| `Event_Server_OnChatCommand` listener | on `VoteManagerController` / `ChatManagerController` / `ServerManagerController` | removed from all three, lives on `BaseGameMode<TConfig>.Event_Server_OnChatCommand(Dictionary<string, object>)` |
| `VoteType` enum | existed | deleted; votes now string-named |
| `IGameMode.Initialize` | 7 params | 8 params (added `VoteManager`) |
| Many `OnXxxEnded` virtuals | drove state transitions | now split into `OnXxxEnded` (any exit) + `OnXxxTimedOut` (timeout-driven) |
| `UIPlayerUsernames` / `UIPlayerUsernamesController` | existed | renamed to `UIUsernames` / `UIUsernamesController` |

Only the first two affected our active mods. Migration guide §9–§11 lists the rest.

---

## Mod-side fixes

### `Server_SendChatMessage` rename
Both mods used reflection lookups, so only the method name + signature inside
`AccessTools.Method(...)` changed:

- `demsPuckMods/SceneryChanger/Patches/UIChatControllerPatch.cs:74-92` — fixed
  `SendChatToClient` helper. All call sites (`!LoadMap` payload, `/sl help`
  hint, `/sl …` responses from `SceneryCommandPatch.cs`) flow through this.
- `demsPuckMods/TestProject/Patches/UIChatControllerPatch.cs:64-72, 151-153` —
  fixed MOTD wire-frame send + `EnsureChatReflection`.

Pass `null` for the new `color` arg to preserve prior default styling.

### `Event_Server_OnChatCommand` dispatcher move
Eight patches retargeted (`SceneryChanger/Patches/SceneryCommandPatch.cs`,
`demsInputControl/InputControl/ProcessChatCommands.cs`, and six PuckAIPractice
files under `Chaser/`, `Defender/`, `GoalieNew/` ×2, `Scenarios/`, `Patches/`).

The dispatcher signature `(Dictionary<string, object>)` is unchanged, so each
patch body needed zero changes beyond dropping the obsolete
`VoteManagerController __instance` parameter. The `[HarmonyPatch(typeof(...),
"name")]` attribute became `[HarmonyPatch]` + a `TargetMethods()` method (see
next section).

---

## CRITICAL gotcha: Harmony open-generic detour limit

This burned an iteration. Saving it to memory ([[harmony-open-generic-detour-limit]]).

`BaseGameMode<TConfig>.Event_Server_OnChatCommand` is `private void` on the
**open** generic. Tried `AccessTools.Method(typeof(BaseGameMode<>), ...)` —
**compiles fine, fails at runtime**:

```
HarmonyException: IL Compile Error → InvalidOperationException:
Could not execute the method because the containing type
'BaseGameMode`1[TConfig]', is not fully instantiated.
```

MonoMod's `RuntimeDetour` can only patch closed-generic IL bodies. The fix is
to use `TargetMethods()` (plural) and enumerate the closed-generic
instantiations the game actually constructs. Per
`Puck/GameModeManager.cs:18-19` (`RegisterGameModes`), the game only ever
builds two concrete game modes:

```csharp
new PublicGameMode<PublicGameModeConfig>(...)
new CompetitiveGameMode<CompetitiveGameModeConfig>(...)
```

Both inherit `Event_Server_OnChatCommand` from `BaseGameMode<TConfig>`.
Patching the closed parent (`BaseGameMode<PublicGameModeConfig>` and
`BaseGameMode<CompetitiveGameModeConfig>`) intercepts all subclass dispatch.
Standard pattern used in all 8 patches:

```csharp
static IEnumerable<MethodBase> TargetMethods()
{
    yield return AccessTools.Method(typeof(BaseGameMode<PublicGameModeConfig>),
        "Event_Server_OnChatCommand", new[] { typeof(Dictionary<string, object>) });
    yield return AccessTools.Method(typeof(BaseGameMode<CompetitiveGameModeConfig>),
        "Event_Server_OnChatCommand", new[] { typeof(Dictionary<string, object>) });
}
```

If the dev adds a third game mode in a future update, add another `yield return`.

---

## Linode server update path

The Linode boxes don't have any auto-update for Puck — they were stuck on b323.
**Key finding ([[puck-dedicated-server-steamcmd-app]])**: Puck has *two* Steam
app IDs:

- **`2994020`** — the licensed game app. SteamCMD anonymous downloads are
  rejected; even with the `Demarini` login the Linode IP has historically been
  refused. Use for `workshop_build_item` uploads.
- **`3481440`** — the **dedicated server SKU**. Free, anonymously-downloadable
  on the Linode itself. ~135 MB. **This is the right path.**

### Update flow on the Linode (`/usr/games/steamcmd` is preinstalled)

```bash
# Pull fresh build to staging (anonymous, fast — ~135 MB):
nohup /usr/games/steamcmd \
  +force_install_dir /srv/puck-download \
  +login anonymous \
  +app_update 3481440 \
  +quit > /tmp/steamcmd-puck.log 2>&1 &

# Wait for "Success! App '3481440' fully installed." in the log.

# Stop services + snapshot old DLL for rollback:
systemctl stop puck@server1 puck@server2 puck@server3
mkdir -p /tmp/puck-rollback
for s in server1 server2 server3; do
  cp -a /srv/puck/$s/Puck_Data/Managed/Puck.dll \
        /tmp/puck-rollback/Puck.dll.$s.old
done

# Copy only game files (no rsync on Linode — use cp). NEVER overwrite user data:
for s in server1 server2 server3; do
  for f in Puck Puck_Data UnityPlayer.so steamclient.so \
           libdecor-0.so.0 libdecor-cairo.so steam_appid.txt; do
    cp -af /srv/puck-download/$f /srv/puck/$s/
  done
  chown -R puckd:puckd /srv/puck/$s
done

# Verify Puck.dll size matches local b<NNN> reference, then restart:
systemctl start puck@server1 puck@server2 puck@server3
```

**Verification:** the only file that ever changes between Puck builds is
`Puck_Data/Managed/Puck.dll`. All other game binaries (`Puck` stub,
`libsteam_api.so`, `lib_burst_generated.so`, `Assembly-CSharp-firstpass.dll`,
`UnityPlayer.so`, `steamclient.so`, `libdecor-*.so`) were byte-identical across
b323→b897. Confirming `Puck.dll` size matches your Windows local b897 reference
(737,792 bytes for b897) is sufficient.

### What NOT to touch on `/srv/puck/serverN/`

The `cp` list above intentionally **excludes** these — they hold per-server
state and must be preserved:

- `server_config.json` — mod list, port, name, password, gameMode
- `public_game_mode_config.json`, `admin_steam_ids.json`, `banned_*.json`,
  `whitelisted_steam_ids.json`, `motd.txt`
- `Config/` (sub-mod configs like `Config/SceneryLoader/`)
- `Logs/`
- `Plugins/` (intentionally empty in b897 — see next section)
- `steamapps/` (workshop content cache — `ModManager` reads mods from here)
- `start_server.sh` (yours works; the downloaded one is functionally similar
  but no need to risk replacing it)

---

## Operational findings (worth remembering)

### `Plugins/` is intentionally empty
In b897, `ModManager` reads mods from
`steamapps/workshop/content/2994020/<modId>/` directly. The "Loading plugins
from /srv/puck/serverN/Plugins" log line is misleading — it's the *additional*
local-override path, not the primary source. **Don't fix the empty Plugins by
copying DLLs in** — let Steam Workshop sync populate `steamapps/workshop/`.

### `libs/.bak` discipline ([[libs-bak-convention]])
When we ran the first build after dropping the new `libs/Puck.dll`, MSBuild's
`..\libs\*.dll` glob resolved to the stale `Puck_Modded.dll` (Jul 2025) instead
of the new `Puck.dll`. **Stale Puck DLLs in `libs/` MUST keep `.bak`
extension** or MSBuild silently picks the wrong assembly. We deleted the two
stale non-`.bak` copies during this session; the `.bak` siblings remain as
reference.

### `puck2.nasejevs.com` master backend
Was TCP-refused on port 443 throughout the entire session. Affects:
- Server browser visibility (servers don't register/list)
- Anything dependent on the dev's stats/matchmaking backend

Does **NOT** affect mod loading, workshop sync, or in-game gameplay. If
servers don't appear in browser after an update, **check this first** before
suspecting the deploy:
```bash
curl -sSf --max-time 5 https://puck2.nasejevs.com/  # connection refused → backend down
```

### Workshop sync queues serially per server
We saw server3 hang for 90+ seconds with `Downloading item` calls but no
`Adding mod` follow-ups. Symptom: 5 items queued (server3 has DanceClub map
extra), one of them stalled, blocked the whole chain. Cure was disabling the
problem mod (`3725545635 = B897ServerSideFixes`) and restarting. If you see
this pattern again, suspect one specific workshop item and try toggling
`isEnabled: false` in `server_config.json` to bypass.

---

## Mod state at end of session

### Active (in `workshop.json`, published in b897)
- **ModifyMinimapIcons** — initial republish was a no-op; **later hotfix** for
  `PlayerBody.Player` regression + `transform.scale` deprecation (see Addendum below)
- **PuckAIPractice** — 7 dispatcher retargets + goalie auto-spawn revert
- **SceneryLoader** — chat fix + 1 dispatcher retarget
- **InputControl** — 1 dispatcher retarget
- **RotateMinimap** — initial republish was a no-op; **later hotfix** for
  `PlayerBody.Player` regression (see Addendum below)
- **MOTD** — chat fix

### Disabled at the server config level (still subscribed to workshop, just not loaded)
- **B897ServerSideFixes** (`3725545635`) — flagged `isEnabled: false`,
  `isClientRequired: false` on all 3 servers per request. Belt+suspenders;
  `isEnabled: false` alone is sufficient.

### Inactive in `workshop.json` (broken from earlier updates, not addressed)
BanIdiots, FixChat, FixScoreboard, DelayInputs, ServerBrowserInGame,
ServerFavorites, PlayerStickRadius. Compile errors against new `Puck.dll`
(`PlayerBodyV2` doesn't exist, `UIScoreboard.UpdatePlayer` gone,
`SpectatorManager.SpawnSpectators` gone, `Hide()` overload changed,
`ServerBrowserServer`/`UIManagerInputs` types gone). Decide retire vs revive
when convenient. `publish all` already skips these (`active: false`).

### Goalie AI state
Currently using the **legacy auto-spawn** path (`DetectOpenGoalAndSpawnBot`
loop in `DetectPositions.Update`). The `BotSpawning.SuppressAutoGoalieSpawn`
pin in `InitializePuckAI.cs` was removed during this session — the flag now
defaults to `false` so the legacy loop runs at server boot. The new AI
(`/goalieNew`, `/chaser`, `/defender`, `/scenario`) coexists as opt-in
overrides. To switch fully to the new AI later, re-pin the flag to `true` at
init.

---

## Session-saved memories (auto-loaded next session)

- `b897_migration_state.md` — overall what-was-done, deploy state
- `harmony_open_generic_detour_limit.md` — the patching gotcha
- `puck_dedicated_server_steamcmd_app.md` — app 3481440 details + deploy commands

---

## Cleanup (when comfortable)

```bash
# On Linode:
sudo rm -rf /srv/puck-download         # 135 MB staging — keep as known-good source for a few days
sudo rm -rf /tmp/puck-b323-rollback    # 2.2 MB pre-update Puck.dll snapshots
```

Local repo:
- `full-build.log` at repo root — diagnostic artifact from one of the builds; delete anytime

---

## Playbook for next non-beta Puck update

1. **Diff decompiled source** — replace `demsPuckMods/Puck/*.cs` with new dnSpy
   output. Read any official migration guide if dev publishes one.
2. **Clean `libs/`** — ensure only the current `Puck.dll` lacks a `.bak`
   sibling.
3. **Build solution** — compile errors are the strongest signal of API breaks.
   Source-name `[HarmonyPatch(typeof(X), "name")]` attrs **won't** show as
   compile errors though — grep them and verify each name exists in the new
   source.
4. **Fix mods, rebuild, smoke-test locally** before publishing. Drop the DLLs
   to `E:\SteamLibrary\steamapps\common\Puck\Plugins\<ModFolder>\` and launch
   the game.
5. **`publish.ps1 all "Compat: b<NNN> migration"`** — gives binary parity
   across all active mods.
6. **Update Linode server binaries** — `steamcmd +app_update 3481440` flow
   above. **Only `Puck_Data/Managed/Puck.dll` actually changes between
   builds** in practice, but copy the full game set for safety.
7. **Restart `puck@server{1,2,3}`** — let workshop sync pull the freshly
   published mods. Verify `[ModName] Enabled` + no `Harmony patch failed` lines
   in `Logs/Puck.log`.
8. **Backend visibility** — if `puck2.nasejevs.com` is down, servers won't
   appear in browser. Direct-IP connect still works. Not your problem to fix.

---

## Addendum (2026-05-23 PM) — RotateMinimap & ModifyMinimapIcons hotfix

After the morning migration, the user noticed the two client-side minimap mods
weren't actually working in-game despite loading cleanly. Original handoff said
both were "no API touch, republished for binary parity." That was wrong — there
was a silent semantic regression that didn't break compilation.

### Root cause: `PlayerBody.Player` went from field → property

**b323**: `public Player Player;` — a public field, directly assigned by the
game when `PlayerBody` spawns. Always populated.

**b897**: now a property that lazily resolves via a `NetworkObjectReference`:

```csharp
public Player Player {
    get {
        NetworkObject networkObject;
        if (!this.PlayerReference.Value.TryGet(out networkObject, null))
            return null;
        return networkObject.GetComponent<Player>();
    }
}
```

Returns `null` whenever the referenced `NetworkObject` isn't currently spawned
on the local client — including:
- A few frames after `PlayerBody` is added to `playerBodyVisualElementMap`
  before the `NetworkVariable<NetworkObjectReference>` syncs from the server.
- **Permanently** for AI-bot `PlayerBody`s that have no real `Player`
  NetworkObject behind them (`PuckAIPractice` spawns bots this way).

Both minimap mods iterated `playerBodyVisualElementMap` via
`Traverse.Create(playerBody).Property("Player").GetValue<Player>()` and used
the result to identify the local player and read team color. Post-b897 the
property call returned `null` for every iteration → `FindLocalPlayer` returned
`null` → all per-icon styling and the map-rotate write were silently skipped.

This wasn't caught by `MIGRATION_GUIDE_b323_to_b897.md` (which is otherwise
thorough). Field-to-property converters compile fine on the `.Property()`
reflection path, so there's no signal at build time; only a runtime null.

### The diagnostic methodology that surfaced it

The OnEnable handlers had `catch (Exception e) { return false; }` swallowing
all exceptions silently. First diagnostic pass was to **stop swallowing**
(`Debug.LogError(...)` in the catch) and add one-shot `Debug.Log` markers
through the Postfix to find where execution actually bailed. First log told us
patches were installed but Postfix exited at "no local player." Second log
(after fixing one-shot flags so they didn't burn on pre-spawn calls) dumped
the actual clientIds in the map vs the local clientId, showing every entry's
`Player` was null while `OwnerClientId` was valid.

### Fix

Use `PlayerBody.OwnerClientId` directly — `PlayerBody : NetworkBehaviour`, so
`OwnerClientId` is valid from spawn with no `NetworkObjectReference` race. For
the cases where the actual `Player` object is genuinely needed (team color
lookup), fall back through:

1. `Traverse.Create(pb).Property("Player").GetValue<Player>()` (b897 path)
2. `Traverse.Create(pb).Field("Player").GetValue<Player>()` (b323 fallback)
3. `MonoBehaviourSingleton<PlayerManager>.Instance.GetPlayerByClientId(nb.OwnerClientId)`
   (final fallback, also handles cases where the property exists but is
   transiently null)

For AI-bot icons where the third fallback also fails (no real Player exists),
team-color styling is skipped — the icon keeps whatever the game's
`UIUtils.SetTeamClass` set in `StylePlayer`, which is fine.

See the `ResolvePlayer` helper in `ModifyMinimapIcons.cs:62-75` for the
fallback chain. RotateMinimap doesn't need the helper — it only needed local
identification, so just `OwnerClientId` comparison suffices.

### Bonus fix: `VisualElement.transform.scale` is obsolete

The build warned `'ITransform.scale' is obsolete: When writing the value, use
VisualElement.style.scale instead`. In this Unity version the old API likely
no-ops entirely — explains why icon *scaling* didn't visibly change even when
tint *would* have (tint already used the modern `body.style.unityBackground
ImageTintColor`). Swapped to:

```csharp
body.style.scale = new StyleScale(new Scale(new Vector3(sx, sy, 1f)));
```

Same change for the puck icon. Build is now 0-warning, 0-error.

### Lessons captured as new memories

- `playerbody_player_property_change_b897.md` — the field→property regression
  pattern and the OwnerClientId workaround
- `harness_silent_catch_anti_pattern.md` — `catch (Exception e) { return false; }`
  in OnEnable hid this bug for an entire game build; **always log the exception**

### Files touched
- `demsPuckMods/RotateMinimap/RotateMinimap.cs` — switched both local-detection
  loops from `.Player.IsLocalPlayer` to `OwnerClientId` comparison; surfaced
  OnEnable exceptions
- `demsPuckMods/ModifyMinimapIcons/ModifyMinimapIcons.cs` — same plus the
  `ResolvePlayer` helper for team color, plus `style.scale` migration

### Published
- `publish.ps1 RotateMinimap "Compat: fix for Puck b897 — minimap rotation works again …"`
- `publish.ps1 ModifyMinimapIcons "Compat: fix for Puck b897 — player icon colors and scaling work again …"`

Both uploads succeeded via cached SteamCMD credentials.
