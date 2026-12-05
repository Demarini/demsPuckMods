# Puck b897 -> b1117 Migration Guide for Modders

This guide compares the `Puck` assembly decompiled from build **897** to build **1117**
and lists the changes that matter to Harmony-patch plugin authors. Cosmetic / token-only
differences are omitted. Diffs were taken with metadata-token / RVA comments stripped, so
everything below is a real source-level change.

---

## TL;DR

- **The plugin loader API is unchanged.** `IPuckPlugin`, `BasePlugin<T>`, `BasePluginState`,
  `Plugin`, `Mod`, `ModConfig`, `ModManager`, `PatchManager` are source-equivalent. No mod
  assemblies need rebuilding for the loader itself.
- **`IGameMode.Initialize` did NOT change this time.** Unlike b323->b897, the 8-argument
  `Initialize(Level, ServerManager, GameManager, PlayerManager, PuckManager, ChatManager,
  ReplayManager, VoteManager)` signature is identical. `IGameMode` and `MatchableGameMode`
  are byte-equivalent. Most game-mode subclasses compile unchanged.
- **The Vote system is stable.** `Vote` / `VoteManager` public surface is unchanged from b897
  (only added logging). No vote migration needed.
- **`ChatManager` is unchanged**, but there is a **new server-side chat-command framework**:
  override `GetChatCommands()` (returns `List<ChatCommandInfo>`) so your commands appear in the
  built-in `/help`, and handle them in `OnChatCommand`. New stock commands: `/help`, `/unban`,
  `/bots`.
- **`GameResult.forefeit` was renamed to `forfeit`** (spelling fixed). BREAKING for anyone
  reading the field or its JSON.
- **`GameModeManager` is now a `NetworkBehaviourSingleton`** (was `MonoBehaviourSingleton`) and
  carries a new networked `ClientConfig` (`GameModeClientConfig`). Patches/casts against the old
  base type break.
- **`PlayerBody.HasFallen` changed from a `bool` field to a `NetworkVariable<bool>`.** Read
  `.Value`; writes are server-only. `InitializeNetworkVariables` gained a trailing
  `bool hasFallen` parameter.
- **`PlayerBody.Stamina` / `Speed` read permission changed `Everyone` -> `Owner`.** Remote
  clients can no longer read another player's stamina/speed.
- **Puck collision layer string `"Boards"` was renamed to `"Barrier"`.** String-matching mods
  break.
- **Big new gameplay systems were added:** a **Crowd** system (renamed from `Spectator`),
  generic **Zone** trigger volumes, **goalie crease protection**, **goal slow-motion + celly-cam
  replays**, a **server-readiness gate**, and **voice level metering**. (A dev/testing **bot**
  system also exists but is unofficial -- see the end of New Systems.)
- **`Spectator*` types were renamed to `Crowd*`; `Beacon`/`Location` were replaced by `Probe`.**
- **Backend/connection plumbing changed:** WebSocket host `puck1` -> `puck2`; env/CLI
  `PUCK_MATCH_ID`/`--matchId` -> `PUCK_DEPLOYMENT_ID`/`--deploymentId`; `ServerManager`
  start flow reworked (`IsServerStartInProgress` field removed); `ConnectionRejectionCode`
  gained `ServerStarting` (ordinal shift).

---

## Renamed / Added / Removed Files

### Removed (10)

| b897                                       | Replacement in b1117                |
|--------------------------------------------|-------------------------------------|
| `Spectator.cs`                             | `CrowdMember.cs`                    |
| `SpectatorController.cs`                   | `CrowdMemberController.cs`          |
| `SpectatorManager.cs`                      | `CrowdManager.cs`                  |
| `SpectatorManagerController.cs`            | `CrowdManagerController.cs`         |
| `SpectatorPosition.cs`                     | `CrowdPosition.cs`                  |
| `SpectatorPositionController.cs`           | `CrowdPositionController.cs`        |
| `Beacon.cs`                                | `Probe.cs`                          |
| `Location.cs`                              | (folded flat into `Probe`)          |
| `PlayerGetLocationsResponse.cs`            | `PlayerGetProbesResponse.cs`        |
| `PlayerGetLocationsSuccessResponseData.cs` | `PlayerGetProbesSuccessResponseData.cs` |

> Note: `SpectatorCamera.cs` / `SpectatorCameraController.cs` (the in-game spectator *camera*)
> were **kept** -- only the stadium-crowd `Spectator*` classes were renamed to `Crowd*`.

### Added (38)

**Bots:** `BotBrain.cs`, `BotContext.cs`, `BotInputDriver.cs`, `BotManager.cs`,
`ChaseBotBrain.cs`, `RookieBotBrain.cs`, `DestroyBotBrain.cs`
**Crowd:** `CrowdManager.cs`, `CrowdManagerController.cs`, `CrowdMember.cs`,
`CrowdMemberController.cs`, `CrowdPosition.cs`, `CrowdPositionController.cs`
**Zone / Crease:** `Zone.cs`, `ZoneController.cs`, `CreaseProtection.cs`,
`CreaseGhostView.cs`, `CreaseGhostViewController.cs`
**Server readiness:** `ServerReadinessManager.cs`, `ServerReadinessManagerController.cs`,
`ServerReadinessPhase.cs`
**Replay extras:** `ReplayCellyCam.cs`, `ReplaySlowMotion.cs`, `ReplayTouchTracker.cs`
**Voice:** `MicTester.cs`, `VoiceLevelMeter.cs`, `VoiceUtils.cs`
**Discovery:** `Probe.cs`, `PlayerGetProbesResponse.cs`, `PlayerGetProbesSuccessResponseData.cs`
**Other:** `ChatCommandInfo.cs`, `GameModeClientConfig.cs`, `MeshGhoster.cs`,
`ShadowQuality.cs`, `TerminalUtils.cs`, `TweenUtils.cs`, `UIDirectConnect.cs`,
`UI/CurvedSlider.cs`

---

## Plugin API Changes

`IPuckPlugin`, `BasePlugin<T>`, `BasePluginState`, `Plugin`, `Mod`, `ModConfig`,
`ModManager`, `PatchManager` -- **no source-level changes**. The plugin contract is the same:
implement `bool OnEnable()` / `bool OnDisable()` on a class named `Plugin`.

### `ModManagerController` (BEHAVIORAL -- important for dedicated-server plugins)

Plugin load timing changed. On **clients** plugins still load in `Awake`. On **dedicated
servers** the load is now **deferred until the server actually starts**:

```csharp
// b1117 -- dedicated server path
EventManager.AddEventListener("Event_Server_OnServerStarted", Event_Server_OnServerStarted);
// handler: if (ApplicationManager.IsDedicatedGameServer) ModManager.LoadPlugins();
```

If your server-side plugin assumed it was loaded at process boot, it is now loaded on
`Event_Server_OnServerStarted`. Don't touch server objects in a static constructor expecting
the server to already be up.

---

## Game Mode Changes

### `IGameMode`, `MatchableGameMode<TConfig>` (UNCHANGED)

Both are source-identical to b897. The 8-arg `Initialize(...)` is unchanged. This is the big
relief versus the last migration -- you do **not** need to touch your `Initialize` overrides.

### `GameModeManager` (BREAKING -- base type changed)

```csharp
// b897
public class GameModeManager : MonoBehaviourSingleton<GameModeManager>

// b1117
public class GameModeManager : NetworkBehaviourSingleton<GameModeManager>
```

- Access the singleton via `NetworkBehaviourSingleton<GameModeManager>.Instance`
  (or `GameModeManager.Instance`). Patches referencing `MonoBehaviourSingleton<GameModeManager>`
  will fail to resolve.
- New replicated field:
  ```csharp
  [HideInInspector] public NetworkVariable<GameModeClientConfig> ClientConfig;
  ```
- New Netcode plumbing methods now exist as valid Harmony targets: `OnNetworkPreSpawn`,
  `__initializeVariables`, `__initializeRpcs`, `__getTypeName`.
- The call into the selected game mode is still the unchanged 8-arg `Initialize(...)`.

### `GameModeClientConfig` (NEW networked struct)

```csharp
// b1117 -- NEW
public struct GameModeClientConfig : INetworkSerializable, IEquatable<GameModeClientConfig>
{
    public bool GoalieCreaseProtection;
}
```

Server -> client config pushed via `GameModeManager.ClientConfig`. `StandardGameMode.Initialize`
sets it from `Config.goalieCreaseProtection`. Client-side mods can read
`GameModeManager.Instance.ClientConfig.Value.GoalieCreaseProtection`.

### `GameResult` (BREAKING -- field renamed)

```csharp
// b897
public bool forefeit { get; set; }

// b1117
public bool forfeit { get; set; }
```

Rename every reference `forefeit` -> `forfeit`, including any serialized JSON key.

### `BaseGameMode<TConfig>` (additive)

Class/`Initialize`/`Dispose` signatures unchanged. New behavior:

- **New event subscriptions** added in `Initialize` (and unsubscribed in `Dispose`):
  ```
  Event_Everyone_OnPlayerEnterZone
  Event_Everyone_OnPlayerExitZone
  Event_Server_OnPlayerRequestForfeit
  ```
  If you fully override `Initialize`/`Dispose` without `base` calls, you miss these.

- **New overridable virtuals (empty defaults):**
  ```csharp
  protected virtual void OnPlayerEnterZone(Zone zone, PlayerBody playerBody);
  protected virtual void OnPlayerExitZone(Zone zone, PlayerBody playerBody);
  protected virtual void OnPlayerRequestForfeit(Player player);
  protected virtual List<ChatCommandInfo> GetChatCommands();   // returns just "/help" by default
  ```

- **`/help` is now built in.** `OnChatCommand` intercepts `/help` and prints every
  `ChatCommandInfo` from `GetChatCommands()` whose `RequiredAdminLevel` is `<=` the caller's
  admin level. The previous behavior (empty + "Unknown command") is now the fallback only.

- **Config loading hardened.** `ConfigUtils.LoadConfigFromSerializedString<T>` gained a second
  `source` label argument, and a null parse no longer leaves `Config` null -- it falls back to
  `new TConfig()` with an error log. If you call/patch that helper, see ConfigUtils below.

### `StandardGameMode<TConfig>` (additive, behavioral)

Class signature unchanged. The b897 phase/vote/chat handling is intact; new pieces:

- **`Dispose()` is now overridden** to tear down `creaseProtection`.
- **New field** `protected CreaseProtection creaseProtection;` (created in `Initialize` only when
  `Config.goalieCreaseProtection` is true).
- **Crease-zone overrides** forward to `creaseProtection`:
  ```csharp
  protected override void OnPlayerEnterZone(Zone zone, PlayerBody playerBody);
  protected override void OnPlayerExitZone(Zone zone, PlayerBody playerBody);
  ```
- **New goal slow-motion / replay-cam virtuals** (all gated on `Config.goalSlowMotion`):
  ```csharp
  protected virtual void Server_StartGoalSlowMotion();
  protected virtual void Server_ScheduleReplaySlowMotion(Player goalPlayer, Puck puck);
  protected virtual void Server_ScheduleReplayScorerTouchSlowMotion(float touchTime);
  protected virtual void Server_ScheduleReplayGoalEntrySlowMotion(float goalTime);
  protected virtual float? Server_GetReplaySlowMotionTouchTime(Player goalPlayer, Puck puck);
  ```
  Wired into `OnBlueScoreStarted`/`OnRedScoreStarted`/`OnReplayStarted`/`OnGoalScored`. Override
  these (or set `goalSlowMotion = false`) to customize/disable. They depend on new APIs
  (`GameManager.Server_StartSlowMotion/Server_StopSlowMotion`,
  `ReplayManager.Server_ScheduleSlowMotionAtWorldTime/Server_ScheduleCellyCam`,
  `Puck.ReplayTouchTracker`, `Puck.IsActivelyTouchedBy`).
- **Forfeit logic extracted** to a reusable virtual:
  ```csharp
  protected override void OnPlayerRequestForfeit(Player player);  // -> StartForfeitVote
  protected virtual void StartForfeitVote(Player player);
  ```
  `/ff` and `/forfeit` now just call `StartForfeitVote`. The in-game forfeit button fires
  `Event_Server_OnPlayerRequestForfeit`. Override `StartForfeitVote` instead of patching
  `OnChatCommand`.
- **Votekick changes** + new virtual:
  ```csharp
  protected virtual bool RestrictVotekickToSameTeam { get; }   // StandardGameMode: false
  ```
  `/vk` now allows cross-team votekicks by default (the vote targets all teams), admins can no
  longer be votekicked, and same-team restriction only applies when
  `RestrictVotekickToSameTeam` is true.
- **Expanded `GetChatCommands()` + new commands** handled in `OnChatCommand`:
  - `/unban <steamId>` (admin 1) -- NEW. Uses `ServerManager.Server_IsSteamIdBanned` /
    `Server_UnbanSteamId`.
  - `/ban` now also accepts a raw SteamID64 (not just an online player).
  - `/bots [red|blue] <count> | clear | mode <chase|rookie|destroy>` (admin 3 = **developer**
    tier, not reachable by players or regular admins) -- NEW. Uses the bot system (dev/testing;
    see Bots under New Systems).
  - `/help`, `/vk`, `/ff`, `/kick`, `/ban`, `/pause`, `/resume`, `/skip` registered with usage
    strings and admin levels.

  > The decompiled `OnChatCommand` jump table changed (more commands). **Transpilers on it will
  > break;** prefer a clean override or a prefix/postfix.

### `PublicGameMode<TConfig>` / `CompetitiveGameMode<TConfig>` (additive)

- `PublicGameMode` adds `/vs, /votestart` and `/vw, /votewarmup` to `GetChatCommands()`
  (vote handling itself unchanged).
- `CompetitiveGameMode` opts back into team-restricted votekick:
  ```csharp
  protected override bool RestrictVotekickToSameTeam { get { return true; } }
  ```

### `StandardGameModeConfig` (additive)

```csharp
// b1117 -- appended (existing configs deserialize fine; defaults apply)
public bool goalSlowMotion { get; set; } = true;
public bool goalieCreaseProtection { get; set; } = true;
```

---

## Gameplay / Physics / Player Changes

### `PlayerBody` (BREAKING)

1. **`HasFallen` is now a `NetworkVariable<bool>`** (was a plain `bool` field):
   ```csharp
   // b897
   [HideInInspector] public bool HasFallen;
   // b1117
   [HideInInspector] public NetworkVariable<bool> HasFallen;   // read Everyone, write Server
   ```
   Read `playerBody.HasFallen.Value`; only the server may write. Reflection/Traverse now returns
   the wrapper, not a bool.

2. **`InitializeNetworkVariables` gained a trailing `bool hasFallen = false`:**
   ```csharp
   // b897
   public void InitializeNetworkVariables(NetworkObjectReference playerReference = default,
       float stamina = 0f, float speed = 0f, bool isSprinting = false, bool isSliding = false,
       bool isStopping = false, bool isExtendedLeft = false, bool isExtendedRight = false)
   // b1117 (+ hasFallen)
   public void InitializeNetworkVariables(..., bool isExtendedRight = false, bool hasFallen = false)
   ```
   Patches matching by parameter types must add the trailing `bool`; direct callers must pass it.

3. **`Stamina` / `Speed` read permission `Everyone` -> `Owner`** (BREAKING for clients):
   ```csharp
   // b1117
   this.Stamina = CompressedNetworkVariable<float,byte>.CreateFloatToByte(0f, 1f, stamina,
       NetworkVariableReadPermission.Owner, NetworkVariableWritePermission.Server);
   ```
   Non-owner clients now read stale/default values for other players' stamina/speed, and the
   `Event_Everyone_OnPlayerBodyStaminaChanged`/`...SpeedChanged` events only fire on owner+server.

4. **New public method** `public void SetCollisionFilteredWith(PlayerBody other, bool filtered)`
   (toggles `Physics.IgnoreCollision` across body colliders + soft-collider ignore). Backs crease
   protection.

5. **New private fields** `Collider[] bodyColliders`, `SoftCollider softCollider` (cached in `Awake`).

6. **Event gating:** `OnStaminaChanged`/`OnSpeedChanged` early-return when
   `EventManager.HasEventListeners(...)` is false.

7. Audio is muted (wind/ice volumes forced to 0) when `Rigidbody.constraints != None` and not a
   replay. `OnCollisionEnter` switched `GetComponent` -> `TryGetComponent` (transpiler-fragile).

### `Player` (mostly additive)

- **New RPC** `Client_RequestForfeitRpc` -> triggers `Event_Server_OnPlayerRequestForfeit`
  (`{ "player" }`). Invoked from the new pause-menu forfeit flow.
- The `InitializeNetworkVariables` call gained the extra trailing `false` (see above).
- `Awake` initializes `ChatTickets`; `OnNetworkSpawn` resolves `PlayerPosition` eagerly.
- `OnPlayerPingChanged` is now gated on `HasEventListeners("Event_Everyone_OnPlayerPingChanged")`.

### `PlayerController` (additive)

New listener `Event_OnPauseMenuClickForfeit` -> calls `player.Client_RequestForfeitRpc(default)`
for the local player.

### `Puck` (BREAKING)

1. **Collision layer string `"Boards"` -> `"Barrier"`:**
   ```csharp
   // b897
   if (!(LayerMask.LayerToName(collision.gameObject.layer) == "Boards")) { ... }
   // b1117
   if (!(LayerMask.LayerToName(collision.gameObject.layer) == "Barrier")) { ... }
   ```
2. New field `[HideInInspector] public ReplayTouchTracker ReplayTouchTracker;` (cached in `Awake`)
   and method `public bool IsActivelyTouchedBy(Player player)`.
3. Collision handlers refactored: `GetComponent` -> `TryGetComponent`, `collision.contacts[]` ->
   `collision.contactCount` + `GetContact(i)`, with `contactCount == 0` early-returns. Postfix/
   prefix safe; **transpilers break**.
4. Wind audio muted when `Rigidbody.constraints != None && !IsReplay.Value`.

### `PuckManager` (BREAKING accessor)

- `Server_GetLastTouchedPuck` now reads the `NetworkObjectCollisionRecorder.Buffer`
  (`NetworkList`) directly instead of the `.NetworkObjectCollisions` list property.
- New private `nonReplayPucks` cache. **`GetPucks(false)` now returns the live internal list, not
  a copy -- do not mutate the result.**

### `PlayerManager` (behavioral)

- New `nonReplayPlayers` / `localPlayer` caches. **`GetPlayers(false)` returns the cached list
  reference (was `.Where(...).ToList()`) -- don't mutate it.**
- `GetLocalPlayer()` caches; the needle lookup now also falls back to `GetPlayerBySteamId(needle)`
  when `Utils.IsValidSteamId64(needle)`.

### `PlayerManagerController` (behavioral -- custom items)

New `ValidateOwnedItem(itemId, defaultItemId, playerData)`. On approved connect, every
customization ID is now validated against `ItemManager.IsItemOwned` and reset to a hardcoded
default when not owned. **If your mod injects custom item IDs, they may be reset to defaults** --
patch `ItemManager.IsItemOwned` or `ValidateOwnedItem`.

### `GameManager` / `GameManagerController` (additive -- slow-motion + celly cam)

New server API:
```csharp
public void Server_StartSlowMotion(float scale, float rampInSeconds, float holdSeconds,
    float rampOutSeconds, float audioPitchFloor = 1f, float cameraFovPunch = 0f);
public void Server_StopSlowMotion(bool notifyClients = true);
public void Server_NotifyReplayCellyCamRpc(ulong scorerClientId);
```
New events: `Event_Everyone_OnSlowMotionStarted`, `Event_Everyone_OnSlowMotionStopped`,
`Event_Everyone_OnReplayCellyCam`. The controller drives audio lowpass/pitch and a camera FOV
punch client-side. Purely additive.

### `Stick` (additive)

New read-only props `Quaternion BladeHandleRotation` and `float BladeAngle` (reads
`PlayerInput.BladeAngleInput.ServerValue`). Collision handler refactored to `TryGetComponent` /
`contactCount` / `CompareTag` (transpiler-fragile, behavior identical).

### `Goal` (minor reflection break)

```csharp
// b897
[SerializeField] private PlayerTeam Team;
// b1117
public PlayerTeam Team;
```
Reflection matching it as a private field fails; read `goal.Team` directly now.

### Smaller gameplay changes

- **`SoftCollider`** -- new `SetSoftCollisionIgnored(Rigidbody, bool)` + `ignoredRigidbodies`
  set; ray directions cached.
- **`NetworkObjectCollisionRecorder`** -- `NetworkObjectCollisions` now returns a cached list
  (invalidated on buffer change); prefer the raw `Buffer` `NetworkList` accessor.
- **`PlayerMesh`** -- new `SetTransparency(float)` (forwards to a cached `MeshGhoster`).
- **`StickMesh`** -- material assignment switched to `Utils.SwapMaterial(renderer, mat, 0)` in
  `SetSkinID`/`SetShaftTapeID`/`SetBladeTapeID`. Retarget material-injection patches there.
- **`PlayerTorso` / `PuckElevationIndicator`** -- now short-circuit on
  `ApplicationManager.IsDedicatedGameServer` (username/number text + elevation visuals are
  inactive on dedicated servers).
- **`PlayerVoiceRecorder`** -- new `float TransmitLevel { get; }` and
  `event Action<float> OnTransmitLevelChanged` for mic-level UI.
- **`Item`** gained `string code`; **`ItemManager`** gained
  `static bool IsItemOwned(int itemId, PlayerData playerData)`.

### Cross-cutting patterns

1. `GetComponent` -> `TryGetComponent` in many collision handlers (Puck, Stick, PlayerBody,
   PuckCollisionDetectionModeSwitcher) -- transpilers break, postfix/prefix safe.
2. `collision.contacts[]` -> `collision.contactCount` + `GetContact(i)`.
3. Several `On*Changed` handlers early-return on `!EventManager.HasEventListeners(name)`.
4. Constrained-rigidbody audio muting (Puck, PlayerBody, StickPositioner).
5. Manager `Get*(false)` accessors return live cached lists -- never mutate them.
6. Dedicated-server guards via `ApplicationManager.IsDedicatedGameServer`.

---

## Vote / Chat / Event Changes

### Vote system (NO API change)

`Vote` and `VoteManager` are unchanged from b897 (only added `Logger.Info` calls). The
constructor, `Server_AddVote`, `Server_RemoveVote`, `Server_GetVoteByName`,
`Server_GetVotesByName`, and the `Event_Server_OnVoteAdded/Progressed/Removed` events all behave
identically. **No vote migration needed.**

### `ChatManager` (UNCHANGED) + new command framework

`ChatManager.cs` is source-identical. A message starting with `/` still fires
`Event_Server_OnChatCommand` (`{ "clientId", "command" (lowercased), "args" }`). If your mod is
not a game-mode subclass, listening to that event directly still works exactly as before.

The new convenience layer lives on `BaseGameMode` (see Game Mode section):

```csharp
// b1117 -- ChatCommandInfo.cs (NEW)
public readonly struct ChatCommandInfo
{
    public ChatCommandInfo(string usage, string description, int requiredAdminLevel = 0);
    public readonly string Usage;
    public readonly string Description;
    public readonly int RequiredAdminLevel;
}
```

To register a command in `/help`, override `GetChatCommands()` (call `base`), then handle it in
`OnChatCommand` (call `base` so `/help` + built-ins survive).

### `ChatManagerController` (additive)

New listener `Event_OnQuickChatCancel` -> `chatManager.SetQuickChatEnabled(false, null)` (UI
dismiss of the quick-chat wheel; no payload).

### `EventManager` (BREAKING dispatch semantics; signatures unchanged)

`AddEventListener` / `RemoveEventListener` / `TriggerEvent` signatures are unchanged, but
internals were rewritten:

- **Listeners are stored per-listener (`List<Action<...>>`) and each is wrapped in try/catch.**
  A throwing listener no longer aborts the others. You can no longer rely on an exception to halt
  downstream handlers.
- **`TriggerEvent` early-outs when nobody is listening** (no payload built, no network warning).
- **New API:** `public static bool HasEventListeners(string eventName)` -- use it to skip building
  expensive payloads (the game now does this itself).

---

## Networking & Manager Changes

### `ConnectionRejectionCode` (BREAKING ordinal shift)

```csharp
// b1117 -- ServerStarting inserted before Unknown
MissingPassword, InvalidPassword, MissingMods, ServerStarting, Unknown
```
`Unknown` shifted by one. **Reference by name, never by cast-to-int.**

### `ConnectionApprovalManager` (behavioral)

- New reject path: non-host clients are rejected with `ServerStarting` until
  `ServerReadinessManager.IsReady`.
- Null-safety hardened (null `ConnectionData`/`SteamId`/`EnabledModIds` -> `Unknown`).
- **Admins bypass the "server full" check** (`AdminManager.IsSteamIdAdmin`).

### `ConnectionManagerController` (additive)

- New `Event_OnDirectConnectClickConnect` (`{ "ipAddress", "port" }`) -> `Client_StartClient`.
- Network metrics / RNSM force-disabled on dedicated servers even when `SettingsManager.Debug`.

### `ServerManager` / `ServerManagerController` (BREAKING)

- **Removed field** `public bool IsServerStartInProgress;` (`IsHostStartInProgress` remains).
- Server start is now synchronous with a failure path:
  ```csharp
  if (!NetworkManager.Singleton.StartServer()) { this.HandleStartFailure(); return; }
  this.Authenticate();
  ```
  New `public void HandleStartFailure()` + new event `Event_OnServerStartFailed` (`{ "port" }`).
- New helper `public bool Server_IsSteamIdBanned(string steamId)`.
- **Auth env/CLI/payload renamed** (BREAKING for backend integrations):
  - `PUCK_MATCH_ID` -> `PUCK_DEPLOYMENT_ID`
  - `--matchId` -> `--deploymentId`
  - emit payload key `matchId` -> `deploymentId`; the Edgegap `requestId` branch was removed.
- `serverRegister` payload now includes `GameMode = ServerConfig.gameMode`.

### `BackendManagerController` (BREAKING renames)

- WebSocket message `playerBeaconRttRequest` -> `playerProbeRttRequest`.
- Type `Beacon` -> `Probe`; `beacon.tcp_port` -> `probe.port`.
- `playerDeployServerRequest` payload key `locationId` -> `probeId` (and the inbound
  `Event_OnNewServerClickStart` reads `"probeId"`).
- New `Event_OnServerStateChanged` watchdog (logs if the server stays unlisted > 30s).

### `WebSocketManager` / `WebSocketManagerController`

- **Backend host changed `wss://puck1.nasejevs.com` -> `wss://puck2.nasejevs.com`.** Hardcoded
  old URLs hit the wrong backend.
- Socket now auto-reconnects (`ReconnectionAttempts = 100000`, `ReconnectionDelayMax = 30000`).
  Public `Emit`/`Connect`/`IsConnected`/listener API unchanged.

### `AdminManager` / `BanManager` / `WhitelistManager` (behavioral)

All three now load their JSON via `ConfigUtils.TryLoadFromFile<List<string>>(...)`. **A malformed
config no longer throws -- the previous in-memory list is retained and an error is logged.**

### `ConfigUtils` (API additions)

```csharp
// b1117
public static T LoadConfigFromSerializedString<T>(string serializedString,
                                                   string source = "serialized string");  // + source arg
public static bool TryLoadFromFile<T>(string filePath, out T result);
public static bool TryDeserialize<T>(string serializedString, string source, out T result);
```
`LoadConfigFromFile`/`LoadConfigFromSerializedString` now return `default(T)` on failure instead of
throwing. If you call/patch the single-arg `LoadConfigFromSerializedString`, add the `source` arg.

### Networking serialization internals (transpiler-fragile)

- **`SynchronizedObjectManager`** -- new `public static event Action<float> OnSynchronizeObjects`
  (allocation-free per-tick callback; prefer it over the legacy `Event_OnSynchronizeObjects`
  string event, which still fires only when listeners exist).
  `EncodeSynchronizedObject` return type changed `ValueTuple<ushort,short[],short[]>` ->
  `SynchronizedObjectData`. Internal pooling/dictionary caches added -- patches on these private
  methods break.
- **`SynchronizedObjectsSnapshot.Interpolate`** -- rewritten to index-based matching (same
  signature/behavior).
- **`CompressedNetworkVariable<TRaw,TNetwork>`** -- equality now uses
  `EqualityComparer<TRaw>.Default` (no boxing); no API change.
- **`NetworkedInput<T>`** -- token-only; no migration.
- **`BaseCameraController`** -- switched from the `Event_OnSynchronizeObjects` string event to the
  new `SynchronizedObjectManager.OnSynchronizeObjects` C# event.
- **`Server` (ServerData)** -- new field `FixedString64Bytes GameMode` (now serialized and part
  of equality).

---

## New Systems (b1117)

### Crowd (renamed from Spectator)

1:1 rename of the stadium-crowd system; client-side only. `Spectator*` -> `Crowd*`,
`Register/UnregisterSpectatorPosition` -> `Register/UnregisterCrowdPosition`,
`SetSpectatorLookTarget/Animation` -> `SetCrowdLookTarget/Animation`. Events
`Event_OnSpectatorPositionSpawned/Despawned` -> `Event_OnCrowdPositionSpawned/Despawned`;
payload key `"spectatorPosition"` -> `"crowdPosition"`. Animation names (`Seated`, `Cheering`,
`Standing`) and density/batch fields are unchanged.

### Zone (generic trigger volumes)

- **`Zone`** (MonoBehaviour, `[RequireComponent(typeof(Collider))]`): tracks `PlayerBody`
  occupants. `string ZoneId`, `Vector3 Origin`, `IEnumerable<PlayerBody> Occupants`,
  `ClearOccupant(PlayerBody)`. Fires `Event_Everyone_OnPlayerEnterZone` /
  `Event_Everyone_OnPlayerExitZone` (`{ "zone", "playerBody" }`).
- **`ZoneController`** clears occupants on `Event_Everyone_OnPlayerBodyDespawned`.

### Goalie Crease Protection (built on Zone)

Lets the defending goalie phase through enemy skaters inside the crease (Zone with
`ZoneId == "Crease"`), with a client-side ghost view. `CreaseProtection` (server logic, plain
class) calls `PlayerBody.SetCollisionFilteredWith`. `CreaseGhostView` + `CreaseGhostViewController`
fade enemies via `PlayerBody.PlayerMesh.SetTransparency` / `MeshGhoster`. Gated on
`GameModeManager.ClientConfig.Value.GoalieCreaseProtection` and the config flag
`goalieCreaseProtection`.

### Goal Slow-Motion + Celly Cam (replays)

`GameManager.Server_StartSlowMotion/Server_StopSlowMotion`,
`ReplayManager.Server_ScheduleSlowMotionAtWorldTime`/`Server_ScheduleCellyCam`,
`ReplayRecorder.Server_AddReplayEventAtTick`, `ReplayCamera.IsCellyCam`. Config-gated on
`goalSlowMotion`. New structs `ReplayCellyCam`, `ReplaySlowMotion`, server-side
`ReplayTouchTracker` (`LastContactTimeByPlayer`, `IsActivelyTouching`). `TweenUtils.RampHoldRamp`
drives the ramps; `AudioManager.SetSlowMotionLowpassCutoff/SetSlowMotionPitch` the audio.

### ServerReadiness (dedicated-server startup gate)

```csharp
public static class ServerReadinessManager
{
    public static ServerReadinessPhase Phase { get; }   // NotReady, Starting, Ready
    public static bool IsReady { get; }
    public static void BeginTracking(ServerConfig config);
    // Evaluate / Reset / AnnounceReady
}
public enum ServerReadinessPhase { NotReady, Starting, Ready }
```
Holds the server closed until backend auth + required workshop mods download (300s timeout).
Events `Event_Server_OnReady` (`{ "serverConfig" }`) and `Event_Server_OnReadinessChanged`
(`{ "oldPhase", "newPhase" }`). Wired into `LifecycleManager`.

### Voice metering

`MicTester` (MonoBehaviour: `IsActive`, `event Action<float> OnLevelChanged`, `SetActive`),
`VoiceLevelMeter` (`float Level`, `Update(...)`), `VoiceUtils.ComputeLevel(...)`. Surfaced via
`PlayerVoiceRecorder.TransmitLevel` / `OnTransmitLevelChanged` and the HUD voice indicator.

### Probe (replaces Beacon/Location)

`Probe` DTO (`id, providerId, host, port, latitude, longitude, continent, country, city,
priority, freeCpuUnits?, freeMemoryMb?`), `PlayerGetProbesResponse`,
`PlayerGetProbesSuccessResponseData` (`Probe[] probes`). Backend endpoint `GetLocations` ->
`GetProbes`.

### Misc new types

`MeshGhoster` (`SetTransparency(float)`), `ShadowQuality` enum (`Low/Medium/High/Ultra`),
`TerminalUtils` (ANSI/UTF-8 console for dedicated logs), `TweenUtils`, `UIDirectConnect`
(direct-IP connect UI; events `Event_OnDirectConnectClickClose/Connect`), `UI.CurvedSlider`
(`[UxmlElement]` non-linear slider).

### Bots (dev/testing -- unofficial)

A server-side bot system exists in the assembly. It was added for **internal dev testing**, isn't
a supported/advertised feature, and may change or disappear without notice. The stock `/bots`
command is gated at admin-level 3, which is the **developer** tier -- it is not available to
players or even regular admins, so in practice no normal user can trigger it. It's only reachable
by patching the code yourself. Treat it as undocumented plumbing, not a stable API.

The surface, briefly: `BotManager` (static -- `Server_SpawnBots(int, PlayerTeam)`,
`Server_DespawnBots()`, `Server_SetBotBehavior(BotBehavior)`, nested
`enum BotBehavior { Chase, Rookie, Destroy }`, `const ulong BotClientIdBase = 100000`); bots are
real `Player` network objects with `OwnerClientId >= 100000`, driven by a `BotInputDriver`
MonoBehaviour that pumps `Player.PlayerInput.*.ServerValue` in the server `FixedUpdate`. AI lives
in `BotBrain` (abstract `Tick(in BotContext, BotInputDriver)`) with stock `ChaseBotBrain`,
`RookieBotBrain`, `DestroyBotBrain`. If you want custom behavior, subclass `BotBrain` and pass it
to `BotInputDriver.SetBrain`, or patch `BotManager.CreateBrain`/`Server_SpawnBots`.

---

## UI Changes

### `VisualElementHarmonyPatch` (the UI patch helper -- review your hooks)

Added null/bounds guards to the patched methods:

```csharp
// b1117 -- new guards
if (visualElement == null) return;                                            // Add/insert path
if (visualElement == null || index < 0 || index >= visualElement.childCount)  // indexed path
    return true;
```

Behavior is more defensive; if you relied on the old (unguarded) call throwing or running with a
null element, that path now short-circuits.

### `UIManager` / `UIManagerController`

- New `public UIDirectConnect DirectConnect;` field and helpers `GetTopmostBlockingInteractingView`,
  `TryCloseSecondaryView`, `GetChatOpenCharacter`.
- Server-browser "filters" handlers replaced by direct-connect handlers
  (`Event_OnServerBrowserClickDirectConnect`, `Event_OnDirectConnectClickClose/Connect`).

### `UIChat` (signature change)

```csharp
// b897
public void StartInput(bool isTeamChat = false)
// b1117
public void StartInput(bool isTeamChat = false, string openCharacter = null)
```
Plus new `bool IsQuickChatVisible { get; }`, internal scroll/layout rework
(`RefreshContentAndScroll`, `PinLabelHeight`), and an `inputPrefix` label. Patches calling
`StartInput` still compile (defaulted arg); patches matching it by exact parameter list must add
the `string`.

### `UIHUD` / `UIHUDController` (additive -- team bar + voice indicator)

New `UIHUD` API: `SetVoiceTransmitting(bool)`, `SetVoiceLevel(float)`, `SetTeam(PlayerTeam)`,
`SetPosition(string)`, plus team-color-bar and voice-indicator visual elements. The controller
now subscribes to the local player body / voice recorder and the new
`Event_OnShowTeamColorBarChanged` setting. Note: it now reads stamina/speed via the local
player-body subscription (consistent with the `Owner` read-permission change above).

### `UIPauseMenu` / `UIPauseMenuController` (additive -- forfeit + voice/tick)

New `UIPauseMenu` API: `SetVoiceEnabled`, `SetTickRate`, `SetSelectTeamEnabled`,
`SetSelectPositionEnabled`, `SetForfeitEnabled`, `SetForfeitVoted`, plus a forfeit `Button` and a
return-to-game `Button`. The controller fires `Event_OnPauseMenuClickForfeit` (the new forfeit
flow) and `Event_OnPauseMenuClickReturnToGame`.

### `UIMinimap` / `UIMinimapController` (reworked)

Now renders **sticks** and puck-elevation/fallen indicators. New `AddStick(Stick)` /
`RemoveStick(Stick)`, `updateRate` 30 -> 120, the player map value type changed to a
`(VisualElement, VisualElement)` tuple, and a `stickVisualElementMap`. Controller subscribes to
`Event_Everyone_OnStickSpawned/Despawned`. Driven by the new minimap settings (below).

### `UITeamSelect` / `UITeamSelectController` (additive)

New `Show()` override + `StyleTeamCounts(int blueCount, int redCount)` and blue/red count labels.

### `UIScoreboard`

New `UpdatePlayerPing(Player player)`. (The `<SortPlayers>g__GetTeamOrder` local-function index
shifted -- only relevant to brittle name-based reflection.)

---

## Settings, Constants, Utils

### `SettingsManager` (new settings)

New static fields + `Update*` methods + change events:

```csharp
public static bool ShowTeamColorBar;
public static bool ShowMinimapSticks;
public static bool ShowMinimapPuckElevation;
public static bool ShowMinimapFallenIndicator;
public static ShadowQuality ShadowQuality;

public static void UpdateShowTeamColorBar(bool value);            // Event_OnShowTeamColorBarChanged
public static void UpdateShowMinimapSticks(bool value);           // Event_OnShowMinimapSticksChanged
public static void UpdateShowMinimapPuckElevation(bool value);    // Event_OnShowMinimapPuckElevationChanged
public static void UpdateShowMinimapFallenIndicator(bool value);  // Event_OnShowMinimapFallenIndicatorChanged
public static void UpdateShadowQuality(ShadowQuality value);      // Event_OnShadowQualityChanged
```
Save keys: `showTeamColorBar`, `showMinimapSticks`, `showMinimapPuckElevation`,
`showMinimapFallenIndicator`, `shadowQuality`. The controller maps the `Event_OnSettings*Changed`
UI events to these. `ApplicationManager.SetShadowQuality(ShadowQuality)` applies the quality.

### `InputManager` (additive)

New: controller auto-disable plumbing (`OnInputDeviceChange`, `DisableControllers`,
`IsController`, `TryDisableController`), `MigrateChatOpenInteractionToPress()` (one-time keybind
migration, key `keyBindMigration_chatOpenInteractionReleaseToPress_v1`), and
`GetKeyBindDisplayString(KeyBind)`.

### `AudioManager` (additive)

`SetSlowMotionLowpassCutoff(float)`, `SetSlowMotionPitch(float)` (drive slow-mo audio).

### `MeshRendererTexturer` (BREAKING for texture-swap mods)

Reworked from per-instance `Material` to a `MaterialPropertyBlock`:

```csharp
// b897: instantiated a Material, set its texture, restored in OnDestroy
// b1117: writes texturePropertyName ("_BaseMap") into a MaterialPropertyBlock at materialIndex
private string texturePropertyName = "_BaseMap";
private int materialIndex;
private MaterialPropertyBlock propertyBlock;
public void SetTexture(Texture texture);   // now goes through the property block
```
Mods that read/replaced the instantiated material (or patched `OnDestroy`) must retarget the
property-block path and the `_BaseMap` property.

### `Constants` (additions only -- nothing removed)

```csharp
// Networking / readiness
public const int   WEB_SOCKET_RECONNECTION_ATTEMPTS = 100000;
public const int   WEB_SOCKET_RECONNECTION_DELAY_MAX = 30000;
public const float SERVER_MOD_READINESS_TIMEOUT = 300f;
public const float SERVER_MOD_PROGRESS_LOG_INTERVAL = 2f;
public const string SERVER_BIND_ADDRESS = "0.0.0.0";

// Settings defaults
public const bool DEFAULT_SETTINGS_SHOW_TEAM_COLOR_BAR = true;
public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_STICKS = true;
public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_PUCK_ELEVATION = true;
public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_FALLEN_INDICATOR = true;
public const ShadowQuality DEFAULT_SETTINGS_SHADOW_QUALITY = ShadowQuality.High;

// Minimap
public const float MINIMAP_STICK_MAX_HEIGHT = 3f;
public const float MINIMAP_STICK_MIN_SCALE = 0.5f;
public const float MINIMAP_PUCK_MAX_HEIGHT = 8f;
public const float MINIMAP_PUCK_MIN_SCALE = 0.6f;
public const float MINIMAP_FALLEN_OPACITY = 0.4f;

// Shadows
public const int SHADOW_CASCADE_COUNT = 4;
public static readonly Vector3 SHADOW_CASCADE_RANGES = new Vector3(4.5f, 9f, 16.5f);

// Voice
public const float VOICE_TRANSMIT_LEVEL_GAIN = 14f;
public const float VOICE_LEVEL_SMOOTHING_RATE = 15f;
public const float VOICE_LEVEL_HOLD_SECONDS = 0.1f;

// Slow-motion / replay (selected)
public const float GOAL_SLOW_MOTION_SCALE = 0.35f;
public const float GOAL_SLOW_MOTION_RAMP_IN_SECONDS = 0.08f;
public const float GOAL_SLOW_MOTION_HOLD_SECONDS = 0.28f;
public const float GOAL_SLOW_MOTION_RAMP_OUT_SECONDS = 0.42f;
public const float SLOW_MOTION_AUDIO_LOWPASS_MIN_HZ = 900f;
public const float SLOW_MOTION_AUDIO_LOWPASS_MAX_HZ = 22000f;
public const float SLOW_MOTION_AUDIO_PITCH_FLOOR = 0.95f;
public const float REPLAY_TOUCH_SLOW_MOTION_SCALE = 0.3f;
public const float REPLAY_GOAL_SLOW_MOTION_SCALE = 0.3f;
public const float REPLAY_CELLY_CAM_DELAY_SECONDS = 0.75f;
public const float REPLAY_OWN_GOAL_TOUCH_THRESHOLD_SECONDS = 3f;
public const float GOAL_FLASH_PEAK_OPACITY = 0.4f;
// (plus the full REPLAY_TOUCH_*/REPLAY_GOAL_* ramp timing set and FOV-punch constants)
```
The b897 color constants (`SERVER_COLOR`, `VOTE_COLOR`, `GAME_COLOR`, `ERROR_COLOR`,
`DEVELOPER_COLOR`) are unchanged.

### `Utils` (additions)

```csharp
public static string GetReadableTypeName(Type type);
public static Color GetTeamColor(PlayerTeam team);
public static List<string> GetShadowQualityNames();
public static ShadowQuality GetShadowQualityFromName(string name);
public static string GetNameFromShadowQuality(ShadowQuality shadowQuality);
public static bool IsValidSteamId64(string value);
public static bool IsGameInProgress(GamePhase phase);
public static void SwapMaterial(MeshRenderer meshRenderer, Material material, int index = 0);
```

### `StringUtils` (behavioral)

`StripColors`/`StripRichText` (the rich-text stripper) was hardened: it now also strips bare
`<#hex>` color tags, handles `a` / `margin-left` / `margin-right` tags, uses a tighter regex
(`</?(#[0-9a-fA-F]*|\w+(?:-\w+)?)(?:[\s=][^>]*)?>`), and loops until the string stops changing
(handles nested/overlapping tags). Output is stricter -- relevant if you compared its result
byte-for-byte.

### Data model

- `MatchData`, `PlayerData`, `ChatMessage`, `Mod`, and the enums `GamePhase`, `PlayerRole`,
  `PlayerTeam`, `PlayerPhase` are **unchanged**.
- `ConnectionRejectionCode` gained `ServerStarting` (ordinal shift -- see Networking).
- `ShadowQuality` is a **new** enum (`Low/Medium/High/Ultra`).

---

## Migration Checklist for Plugin Authors

Search-and-replace / audit across your plugin:

- [ ] **`forefeit` -> `forfeit`** (`GameResult`), including any serialized JSON key.
- [ ] **`MonoBehaviourSingleton<GameModeManager>` -> `NetworkBehaviourSingleton<GameModeManager>`**
      (or just `GameModeManager.Instance`).
- [ ] **`PlayerBody.HasFallen`** is now `NetworkVariable<bool>` -- read `.Value`, write
      server-only.
- [ ] **`PlayerBody.InitializeNetworkVariables`** -- add the trailing `bool hasFallen = false` to
      patches/calls matching the full parameter list.
- [ ] **`PlayerBody.Stamina` / `Speed`** are now `Owner`-read -- remote clients can't read other
      players' values; subscribe on the owner or read server-side.
- [ ] **Puck layer string `"Boards"` -> `"Barrier"`** in any collision/layer-name comparison.
- [ ] **`Goal.Team`** is now public (was `[SerializeField] private`) -- update reflection.
- [ ] **`PuckManager.Server_GetLastTouchedPuck`** reads `NetworkObjectCollisionRecorder.Buffer`
      now; mirror that if you replicate last-touch logic.
- [ ] **Don't mutate** the lists returned by `PlayerManager.GetPlayers(false)` /
      `PuckManager.GetPucks(false)` / `NetworkObjectCollisionRecorder.NetworkObjectCollisions` --
      they're live caches now.
- [ ] **`ServerManager.IsServerStartInProgress`** removed -- use `IsHostStartInProgress` /
      `Event_OnServerStartFailed` / `HandleStartFailure` as appropriate.
- [ ] **Backend env/CLI:** `PUCK_MATCH_ID`/`--matchId`/`matchId` ->
      `PUCK_DEPLOYMENT_ID`/`--deploymentId`/`deploymentId`; `requestId` removed.
- [ ] **Backend renames:** `Beacon` -> `Probe`, `playerBeaconRttRequest` ->
      `playerProbeRttRequest`, deploy `locationId` -> `probeId`,
      `PlayerGetLocationsResponse` -> `PlayerGetProbesResponse`.
- [ ] **WebSocket host** `puck1.nasejevs.com` -> `puck2.nasejevs.com`.
- [ ] **`ConnectionRejectionCode`** -- reference by name (new `ServerStarting` shifts `Unknown`).
- [ ] **Dedicated-server plugins** now load on `Event_Server_OnServerStarted`, not at boot.
- [ ] **`Spectator*` -> `Crowd*`** (types, `Event_OnSpectatorPosition*` ->
      `Event_OnCrowdPosition*`, payload key `"spectatorPosition"` -> `"crowdPosition"`).
- [ ] **`MeshRendererTexturer`** -- texture swaps now go through a `MaterialPropertyBlock`
      (`_BaseMap`); retarget material-replacement patches.
- [ ] **`StickMesh`** material injection -> retarget `Utils.SwapMaterial`.
- [ ] **`ConfigUtils.LoadConfigFromSerializedString`** gained a `source` arg; failures return
      `null` instead of throwing. New `TryLoadFromFile<T>` / `TryDeserialize<T>` available.
- [ ] **`UIChat.StartInput`** gained `string openCharacter = null` (only affects full-signature
      patches).
- [ ] **Chat commands:** to appear in `/help`, override `BaseGameMode.GetChatCommands()` (call
      `base`); handle commands in `OnChatCommand` (call `base` so `/help` + built-ins survive).
      Non-gamemode mods can still listen to `Event_Server_OnChatCommand` directly.
- [ ] **New override points** (prefer these over patching `OnChatCommand`/score handlers):
      `OnPlayerEnterZone`, `OnPlayerExitZone`, `OnPlayerRequestForfeit`, `StartForfeitVote`,
      `RestrictVotekickToSameTeam`, `Server_StartGoalSlowMotion` and the other `Server_*SlowMotion`
      virtuals. Set `goalSlowMotion`/`goalieCreaseProtection` to `false` to disable the new
      systems.
- [ ] **Transpilers** on `StandardGameMode.OnChatCommand`, the collision handlers
      (Puck/Stick/PlayerBody), and `SynchronizedObjectManager` internals will break -- rewrite or
      switch to prefix/postfix/override.
- [ ] **`EventManager`** -- listeners are now crash-isolated and `TriggerEvent` early-outs with no
      listeners; use `HasEventListeners(name)` before building expensive payloads.

### No migration needed

Plugin loader API (`IPuckPlugin`/`BasePlugin`/`Plugin`/`ModConfig`/`PatchManager`),
`IGameMode.Initialize` (8-arg, unchanged), `MatchableGameMode`, the **Vote** system,
`ChatManager`, `NetworkedInput`, and the `AddEventListener`/`RemoveEventListener`/`TriggerEvent`
signatures.

---

*Document generated from a structural diff of the two decompiled trees with metadata-token / RVA
comments stripped. Implementation-level diffs that don't change public/protected surface area,
event names, or behavior are omitted. Headline breaking changes were individually verified
against the source.*
