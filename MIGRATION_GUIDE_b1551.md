# Migration guide: Puck b24731491 (Aug 2026) → B1551 pre-release (2026-12-03)

Dev notes: B1494 (2025-11-30, "pretty much every code mod will break") and B1551 (2026-12-03).
The pre-release runs on a **separate backend**; accounts, MMR and stats are not shared with live.

## What was done on 2026-12-03

| Item | State |
|---|---|
| `demsPuckMods/Puck/` | Replaced with the B1551 decompile of `Puck.dll` (dnSpy output the user produced; folder was named `PuckB1494` but contains B1551: leaderboard + polling-rate classes present, `Application.version` = `1551`). 1175 files. |
| `demsPuckMods/Puck.Core/`, `Puck.UI/`, `Puck.Bootstrap/`, `Puck.SocketIO/` | New reference-only decompiles (ilspycmd 10.1, `~/.dotnet/tools/ilspycmd`) of the satellite assemblies the game was split into. Not in the solution. |
| `demsPuckMods/libs/` | All 148 DLLs with a counterpart in `Puck_Data/Managed` refreshed (Unity 6.6). Added `Puck.Core.dll`, `Puck.UI.dll`, `Puck.Bootstrap.dll`, `Puck.SocketIO.dll`, `Unity.Scripting.dll`, `Unity.Networking.Transport.NetcodeInterop.dll` and 8 missing `UnityEngine.*Module.dll` (incl. `ScriptingModule`, which `PreserveAttribute` moved to). Old `Puck.dll` kept as `Puck.dll.b24731491.bak`, old Netcode as `Unity.Netcode.Runtime.dll.b24731491.bak`. `.bak` convention intact. |
| `Directory.Build.props` | New `<PuckBuildVersion>B1551</PuckBuildVersion>`. |
| All 18 `.csproj` | `PostBuildMoveDll` now deploys to `$(PuckInstallDir)\Plugins\<Mod>\$(PuckBuildVersion)\`. Verified with SceneryLoader → `Plugins/SceneryLoader/B1551/SceneryChanger.dll` + content. |
| `publish.ps1` | Unchanged and still correct: the staging `Plugins/<plugin_folder>` now contains the `B1551/` subfolder, and that whole folder is the workshop content root. |

Stale third-party DLLs in `libs/` with no Managed counterpart (SocketIOClient.*, Microsoft.Extensions.*, Unity.Multiplayer.Tools.*) were left in place; no mod references them.

## New mod loader rules (BasePlugin / ModManager)

- A mod folder is `Plugins/<Mod>/`. The loader enumerates subfolders named `B<ushort>` and picks the **newest one not newer than the game** (`ApplicationManager.Version` = leading digits of `Application.version`, so hotfix `1551.1` still matches `B1551`).
- Content path = that subfolder; the assembly is the **first `*.dll`** in it (alphabetical, top level only). Keep dependency DLLs out of it or named to sort after the plugin DLL.
- No `B*` subfolder, or only ones newer than the game → `IsCompatible == false` → the mod is **switched off automatically** with a warning; the player can force-enable it for exactly that game version (`ModSettings.ForceEnabledVersion`).
- `IPuckPlugin { bool OnEnable(); bool OnDisable(); }` is unchanged (still in `Puck.dll`). `OnEnable` returning false or throwing → `OnEnableFailed`, mod stays off. `ModManagerV2` no longer exists; it is `ModManager` (static) + `Plugin : BasePlugin<PluginState>`.
- **Path-walking config code must account for the extra directory level.** `Assembly.Location` is now `.../Plugins/<Mod>/B1551/<Mod>.dll`:
  - `RotateMinimap/ModConfig.cs:60` uses `..\..\..` from the DLL → off by one.
  - `BanIdiots/Config/ModPaths.cs:78` "up two levels, parent must be `Plugins`" → off by one.
  - `ModifyMinimapIcons/ModConfig.cs:115-123` and `SceneryChanger/Config/ModConfig.cs:99` (`FindParentOfDirectoryNamed("Plugins")`) are robust.
  - PuckAIPractice / InputControl / MOTD / BanIdiots `ModConfig` resolve the game dir from the assembly path: verify each.
- Server side: same `Plugins/` layout relative to the server cwd. Workshop-downloaded mods therefore must also carry the `B1551/` folder (publish.ps1 does this now).

## Assembly split

| Assembly | Contents relevant to us |
|---|---|
| `Puck.dll` | Gameplay, managers, `IPuckPlugin`, `ModManager`, `BaseGameMode<T>`, `PlayerRegistry`, `ReplayRecorder`, `ChatManager`, `VoteManager`, all gameplay event structs |
| `Puck.Core.dll` | `EventManager`, `EventListener`, `IServerEvent/IClientEvent/IEveryoneEvent`, `MonoBehaviourSingleton<T>`, `NetworkBehaviourSingleton<T>`, `NetworkedInput<T>`, `NetworkUtils`, `Logger`, `ConfigUtils`, `SaveManager`, `ProfanityMatcher` |
| `Puck.UI.dll` | Every `UI*` class (`UIManager`, `UIMinimap`, `UIChat`, `UIScoreboard`, `UIPauseMenu`, `UIMainMenu`, `UIServerBrowser`, `UIVotes`, ...), `UIView` (static `LocalTeam`, `LocalPlayerPhase`), `KeyedElementList<TKey,TRow>`, `Toast`, `Popup`, UI click events |
| `Puck.Bootstrap.dll` | `LifecycleManager` only |
| `Puck.SocketIO.dll` | Backend socket transport (replaces the SocketIOClient package) |

All types are still in the global namespace, so `using` directives don't change; only the assembly reference does (the `..\libs\*.dll` wildcard already covers it).

## API changes that hit every mod

### 1. Typed event system replaces string events and `*Controller` classes
Every `XxxController` class (`ReplayRecorderController`, `ServerManagerController`, `ConnectionManagerController`, `SettingsManagerController`, `UIChatController`, `GameManagerController`, ...) and every `Event_Server_On*/Event_Client_On*/Event_Everyone_On*` method is gone. There is no string-keyed `EventManager.AddEventListener` anymore.

```csharp
// Puck.Core
EventManager.Subscribe<T>(Action<T> listener);
EventManager.Unsubscribe<T>(Action<T> listener);
EventManager.Trigger<T>(T message);
// Or hold an EventListener and Dispose() it in OnDisable:
var listener = new EventListener(); listener.Subscribe<PlayerSpawned>(OnPlayerSpawned); ... listener.Dispose();
```
Events are `readonly struct X : IServerEvent | IClientEvent | IEveryoneEvent` with init-able properties. 144 of them; the ones we care about:

| Old | New |
|---|---|
| `Event_Server_OnChatCommand` (BaseGameMode) | `ChatCommandReceived { ulong ClientId; string Command; string[] Args }` (server). See §4. |
| `Event_Everyone_OnPlayerAdded` / `PlayerManager.AddPlayer` | `PlayerSpawned { Player }`, `PlayerDespawned` (everyone) |
| `Event_Everyone_OnPlayerBodySpawned` / `OnStickSpawned` | `PlayerBodySpawned`, `PlayerBodyDespawned`, `StickSpawned`, `StickDespawned`, `PuckSpawned`, `PuckDespawned` (everyone) |
| `Event_Everyone_OnClientDisconnected` | `ClientDisconnectedFromServer` (server), `ApprovedClientDisconnected` (server), `ClientDisconnected`/`Disconnected` (client) |
| `SceneManager.Server_OnClientSceneSynchronizeComplete` | `ClientSceneSynchronizeComplete { ulong ClientId }` (server); also `ClientSceneLoadComplete`, `LoadSceneEventCompleted` |
| `GameManager.OnGameStateChanged` / `Event_Everyone_OnGameStateChanged` | `GameStateChanged` (everyone); `PhaseExpired` (server) |
| `Event_Server_OnVoteStarted/Progress/Removed`, `Vote.Passed` | `VoteStarted`, `VoteEnded { ... VoteOutcome }`, `VoteBallotAdded`, `VoteBallotRemoved` (everyone). `VoteOutcome { None, Passed, Failed, Cancelled }` |
| `Event_OnPauseMenuClickDisconnect` | `PauseMenuClickExitGame` (Puck.UI) |
| `UIMainMenu.OnClickServerBrowser` | `MainMenuClickPlay`, `PlayClickServerBrowser`, `PauseMenuClickServerBrowser` (Puck.UI) |
| `Event_Client_OnAppearanceStickSkinChanged`, `SettingsManager.Update*Skin` | `PlayerCustomizationStateChanged` (everyone), `Settings*ChangeRequested` / `*Changed` structs |
| Level load | `LevelSpawned`, `LevelDespawned` (everyone); `LevelController` is gone, use `Level` |
| Player input to body | `PlayerDashLeftInput`, `PlayerDashRightInput`, `PlayerJumpInput`, `PlayerTwistLeft/RightInput` (server) |

Full list: `grep -rhoE "struct \w+ : I(Server|Client|Everyone)Event" demsPuckMods/Puck demsPuckMods/Puck.UI`.

### 2. Singletons lost their public `Instance`
`MonoBehaviourSingleton<T>` / `NetworkBehaviourSingleton<T>` now only have a **private static `instance`** field. Game code reaches managers through fields on the owning object (`BaseGameMode<T>.ChatManager/ServerManager/GameManager/VoteManager/ReplayManager/AudioManager/Level`). Mods need one shared helper in PuckUtilities:

```csharp
public static T Instance<T>() where T : MonoBehaviour =>
    (T)typeof(MonoBehaviourSingleton<T>).GetField("instance", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null);
// same for NetworkBehaviourSingleton<T>; or fall back to UnityEngine.Object.FindFirstObjectByType<T>()
```
Affected: every `X.Instance` call (`ChatManager`, `ServerManager`, `PlayerManager`, `BanManager`, `UIManager`, `ConnectionManager`, `GameManager`, `SettingsManager`, ...).

### 3. Player state is plain properties
`Player.SteamId`, `Username`, `Number`, `Team`, `Role`, `Phase`, `Mmr`, `Goals`, `IsMuted`, `IsServerAdmin`, `IsBot`, `IsReplay`, `CanSpawnProps`, ... are now typed properties (string/int/enum), not `NetworkVariable<>` → every `.Value` breaks (BanIdiots has 9 of these). `Player.PlayerBody`, `Player.Stick` still resolve via references (see memory note on b897 behaviour for bots). `Player.IsBot` is new.

`PlayerManager` lost its lookups. Use the static **`PlayerRegistry`**: `GetPlayers(includeReplay=false)`, `GetPlayersByTeam`, `GetPlayerByClientId`, `GetPlayerBySteamId`, `GetPlayerByUsername`, `GetPlayerBodies()`, `GetSticks()`, `LocalPlayer`, `GetReplayPlayers()`.

### 4. Chat commands
`ChatManager` parses `/cmd args` and triggers `ChatCommandReceived`. `BaseGameMode<T>` subscribes and routes through its `ChatCommandRouter ChatCommands` (private protected). **Unknown commands get "Unknown command" sent to the player**, so a mod that only subscribes to `ChatCommandReceived` will still see the game error. Preferred: register properly so `/help` lists it:

```csharp
new ChatCommand(string[] Names, string Arguments, string Description, Action<Player, string[]> Run,
                PlayerPermission Permission = Everyone /*Moderator, Developer*/, int MinimumArguments = 0)
```
Get the router via reflection: `GameModeManager` singleton → private `selectedGameMode` (IGameMode) → `ChatCommands` property → `Add(...)` / `Remove(name)`. Do it after the game mode initializes (`BaseGameMode<T>.Initialize` postfix, or on `ServerStarted`). Alternative: Harmony prefix on `ChatCommandRouter.Route` and return false for own commands.

Sending: `ChatManager.Server_SendChatMessage(string content, string color, params ulong[] clientIds)`, `Server_BroadcastChatMessage(string content, string color = null)`, new `Server_SendErrorMessage(content, clientId)` and `Server_SendChunkedChatMessage(List<string> lines, color, clientId)` (MOTD can use this). `Client_SendChatMessageRpc` still exists for the chat-filter patch; `ChatManager.__rpc_exec_stage` field still exists.

### 5. Replay recorder
`ReplayRecorder` now owns an `EventListener` for `PlayerSpawned/PlayerBodySpawned/StickSpawned/PuckSpawned` and calls the now-**private** `Server_AddPlayerSpawnedEvent(Player)`, `Server_AddPlayerBodySpawnedEvent(PlayerBody)`, `Server_AddStickSpawnedEvent(Stick)`, `Server_AddPuckSpawnedEvent(Puck)`. `Server_StartRecording` still exists. Fake/bot players: if the mod triggers `EventManager.Trigger(new PlayerSpawned(...))` the recorder (and UIMinimap, scoreboard, ...) will pick them up; otherwise call the private adders via `AccessTools.Method`.

### 6. PlayerBody / PlayerInput
- `PlayerBody.HandleInputs` → private `ApplyInputs(PlayerInput)`; `DashLeft/DashRight` → private `Dash(float direction)` driven by `PlayerDashLeft/RightInput` events; `UpdateMesh` → `UpdateMeshLookAt(PlayerInput)` + `UpdateMeshStretch()`; `CancelDash` private still there; `FixedUpdate`, `ApplyCustomizations`, `Jump()` public, `Server_Freeze/Unfreeze/SetHeldStill/Tackle` public. `HasFallen` is a plain `bool` property again (no `.Value`).
- `PlayerInput`: inputs are `NetworkedInput<T>` fields (`MoveInput`, `LookAngleInput`, `StickRaycastOriginAngleInput`, `BladeAngleInput`, `SlideInput`, `SprintInput`, `TrackInput`, `LookInput`); `Update`, `ClientTick`, `Client_MoveInputRpc`, `Client_StopInputRpc` still exist; **`TickRate` is gone**; `NetworkingUtils` is gone (Puck.Core `NetworkUtils` only has float compression + `StepTime`). Look at `NetworkedInput<T>` for the send-rate logic InputControl needs.
- `Movement.FixedUpdate` unchanged.

### 7. UI (Puck.UI)
- `UIManager.Instance` gone (singleton rule above). `UIManagerInputs` gone.
- `UIMinimap`: `playerBodyVisualElementMap` → `KeyedElementList<PlayerBody, PlayerRow> playerRows` where `PlayerRow(VisualElement Root, VisualElement Body, VisualElement PlayerElement, Label NumberLabel)` is a private record struct; `KeyedElementList.Rows` is an `IReadOnlyDictionary<TKey,TRow>`, plus `TryGet/Add/Update/Remove`. Also `stickRows`, `puckRows`, `markerRows` (new minimap markers / props). `RemovePlayerBody` → private `OnPlayerBodyDespawned(PlayerBodyDespawned)`. `Team` → static `UIView.LocalTeam`. `Update()`, `SetScale`, `Bounds`, `minimap/content/foreground/background` fields survive.
- `UIScoreboard.UpdatePlayer` gone (now table rows). `UIServerBrowser.Initialize` is protected; `ServerBrowserServer` type gone.
- `UnityEngine.Object.GetInstanceID()` is `[Obsolete(error)]` in Unity 6.6 → `GetEntityId()`.

### 8. Other removals
- `WebSocketManager` (and its `Emit`) gone: backend now `BackendManager` / `BackendTransportManager` / `BackendMessageRouter` (Puck.SocketIO). `PracticeModeDetector` (MOTD, PuckAIPractice, SceneryLoader) used `Emit` to tell practice from dedicated; replace with `GameModeManager.selectedGameMode is PracticeGameMode`, `ServerManager.ServerConfig`, or `NetworkManager.Singleton.IsHost`.
- `Player.GetPlayerJerseySkin` / `Server_RespawnCharacter` gone → `Player.Loadout` (`PlayerLoadout`), `Server_DespawnCharacter()` + `Server_SpawnCharacter(pos, rot, role)`.
- `VoteManager.Server_AddVote` → `Server_StartVote(Player initiator, VoteProposal)`, `Server_CastVote(voteId, Player, inFavour)`, `Server_CancelVotes(name)`. `Vote` has `Id, Name, Title, Description, Question, Teams, Data, Enact, SteamId`. Vote kicks: `Player.Client_RequestVoteKickRpc`, `PlayerVoteKickRequested` (server), `VoteKickUtils`.
- `SettingsManager.GlobalVolume/AmbientVolume` fields still exist.
- `SpectatorManager/SpectatorPosition` gone for good; `CrowdManager/CrowdPosition` present (SceneryLoader already handles both).

## Port progress (2026-12-03, later the same day)

Shared helpers live in `demsPuckMods/PuckUtilities/Shared/` and are **linked as source** into each mod's csproj (`<Compile Include="..\PuckUtilities\Shared\X.cs"><Link>Shared\X.cs</Link></Compile>`), not shipped as a DLL: the loader takes the first `*.dll` in the version folder, so a helper DLL beside the plugin DLL is a hazard. `PuckUtilities.csproj` still compiles them for type-checking but no longer deploys anywhere.

| Helper | Purpose |
|---|---|
| `PuckSingletons.Get<T>()` | Reads the private static `instance` of `MonoBehaviourSingleton<T>` / `NetworkBehaviourSingleton<T>`, falls back to `FindAnyObjectByType` |
| `PuckChatCommands.Register(ChatCommand)` / `UnregisterAll()` | Adds commands to the active game mode's `ChatCommandRouter`; a `TargetMethods` postfix on `BaseGameMode<TConfig>.Initialize` (every concrete config type) re-applies them whenever a game mode initializes. Commands show in `/help` |
| `PuckPaths.ModDir / ModRootDir / GameDir / ConfigDir / RootFile(name)` | `ModDir` = B-version folder beside the DLL; `ModRootDir` = plugin / workshop item folder above it (where `.local.json` and state files belong; `RootFile` migrates legacy copies); `GameDir` from `Application.dataPath`, never by walking a fixed number of levels |
| `PuckMinimap.PlayerRows/PuckRows/StickRows(UIMinimap)`, `LocalTeam` | Enumerates `KeyedElementList` rows incl. the private `PlayerRow` record (Root, Body, PlayerElement, NumberLabel) via cached reflection |

| Mod | Status | Notes |
|---|---|---|
| **MOTD** | ported, builds clean | Welcome → `ClientSceneSynchronizeComplete` subscription; client intercept moved to `ChatManager.AddChatMessage` prefix (UIChat no longer has `AddChatMessage`); new `/motd` command re-sends the MOTD; `MOTDConfig.local.json` now lives in the mod root (migrated automatically); `PracticeModeDetector` deleted (unused). Modal root via `PuckSingletons.Get<UIManager>().RootVisualElement`. |
| **InputControl** | ported, builds clean | Dropped the full `ClientTick` re-implementation. Artificial latency now layers on the game's own `InputLatencySimulator`: postfix `PracticeLatencyUtils.IsSimulating` → true and `SettingsManager.PracticeLatency` getter → +base+jitter(+spike) while active (side effect: the SIMULATED PING slider shows the combined value). Auto-stop forces `StopInput.ClientValue` in a `PlayerInput.UpdateInputs` postfix so the game's tick sends it. `/delay <ms>` via PuckChatCommands. `NetworkingUtils` → `NetworkUtils`; `TickRate` → `GlobalStateManager.Server.FrameRate`. Note: `ModifySprintControl` was already dead before the port (computed, never applied) and was left that way on purpose: wiring it with the shipped defaults would block sprint while coasting backwards. |
| **ModifyMinimapIcons** | ported, builds clean | Rewritten on `PuckMinimap`; puck dot recolor swaps the `minimapPuck` element's `generateVisualContent` painter (the game paints it black with `UIUtils.FillCircle`, no background color anymore); `scaleWithMinimap` config is now honoured. |
| **RotateMinimap** | ported, builds clean | Rotates the `minimap` element, counter-rotates `NumberLabel`s from the rows. The `RemovePlayerBody` pinned-icon cleanup patch was dropped: `KeyedElementList.Remove` calls `RemoveFromHierarchy`, which no longer throws for re-parented icons. |
| **SceneryLoader** | ported, builds clean | Welcome/`!LoadMap` → `ClientSceneSynchronizeComplete`; client intercept → `ChatManager.AddChatMessage`; light/cheer → `GameStateChanged`; `/sl*` commands via PuckChatCommands (help sent as separate lines since chat flattens line breaks); practice detection from host `ServerConfig.gameMode`. Found and fixed a latent bug: `SettingsManager.GlobalVolume/AmbientVolume` became properties, so the `AccessTools.Field` lookup had been returning null and volumes were never applied. Scene names from b1117 (`Barrier Glass`, `Barrier Pillars`, `Crowd Member`) confirmed present in B1551. |
| **BanIdiots** | ported, builds clean | `GameEvents` → `PlayerSpawned` + `VoteEnded` (VoteState: Name/Outcome/Data); vote guard prefix moved to `VoteManager.Server_StartVote(Player, VoteProposal)` (kick votes: Name `"kick"`, Data = target Steam ID; returns `VoteCastResult.NotEligible` when blocked); `.Value` removed everywhere; `PlayerRegistry` lookups; `ChatBridge` typed. `.local.json` + strikes/temp bans/ban records/action log moved to the mod root; `ServerName` derived from the first `Plugins` **or** `steamapps` ancestor so workshop installs stamp records correctly. The game now refuses self-kicks and admin kicks itself, so those cases never reach the guard. |
| **PuckAIPractice** | ported, builds clean | Fake players are now real `IsBot` Players spawned through `PlayerSpawnRequested` (what the game's own `BotManager` does), so `PlayerRegistry`, scoreboard, minimap and the replay recorder see them natively: all replay injection/hiding patches and `PlayerPatch`/`PlayerSearch` are gone, `[DIAG]` prefixes kept on the private recorder adders. New `Utilities/BotPlayerFactory.cs` and `Utilities/PlayerBodyAccess.cs` (cached reflection into PlayerBody privates: dash, slide, fallen, speed). Controllers → `SessionLifecycleHooks` (`PauseMenuClickExitGame`, `ServerStopped`, `ClientDisconnectedFromServer`) and `PhaseChangeHooks` (`GameStateChanged`). All chat commands (`/goalies`, `/goalie`, `/endgoaliesession`, `/chaser`, `/defender`, `/goalienew`, `/goaliemeasure`, `/puckto`, `/scenario`, `/sr`) via PuckChatCommands; no clash with the game's `/bots`, but `/bots clear` now also removes our bots (auto-goalie respawns). Bots count toward vote eligibility and game-start player counts like the game's bots. Random jerseys fall back to the host's jersey (`PlayerTorso.jerseys` list is gone). Fake ids unchanged (7777777+). |

All seven were then built normally and deployed to the game install under `Plugins/<Mod>/B1551/`.

### In-game verification on server 3 (2026-12-04, beta dedicated server + beta client)

Verified working: MOTD (modal on join, `/motd`), ModifyMinimapIcons, RotateMinimap, InputControl (client side), PuckAIPractice goalies incl. replays. Fixes that came out of it, all in PuckAIPractice:

- **Pre-level spawn**: `DetectPositions` ticks as soon as `IsServer` is true; the old implicit gate (`GameManager.Instance` null until the scene loaded) is gone, so goalies spawned before the level and `GoalieAI.Update` threw ~720 NREs/s. Gated on `PlayerRegistry.GetPlayerPositions().Count > 0`, plus null guards in `Update`.
- **Game resets unclaim every position** (`/start`, period and game resets): humans re-pick, bots cannot, and the game only respawns players in Play phase with a position. `DetectOpenGoalAndSpawnBot` now re-claims the goalie slot for a bot that lost it (`ReclaimPositionIfLost`), which makes the game respawn it like a human.
- **Humans can take the net**: bots hold the goalie `PlayerPosition`, and the game refuses claims on held positions. `PositionClaimHooks` subscribes to `PlayerPositionClaimRequested` (mods subscribe before the game mode, so it runs first), despawns our bot, and the game mode's handler then claims it for the human. The "real goalie present" check also counts a human who holds the slot before the body spawns.
- **Votes counted bots**: `VoteManager.Server_AddVoters` enrolls every player on the voting teams with no `IsBot` check. Postfix strips bot voters (`VotingPatch.cs`), covers the game's `/bots` too.
- **Browser count showed 2/10**: Netcode registers a NetworkClient for `SpawnAsPlayerObject` owner ids, so `ConnectedClientsList` counts bots and the TCP preview reported them. Prefix on the `TCPServerPreviewResponse.players` setter subtracts bots on the server (`ServerBrowserCountPatch.cs`).
- **Game respawns the bot body itself at every face-off**: `GoalieAI` cached the first body and steered a destroyed one. `BindBody` re-binds on instance change, sets the rigidbody kinematic and teleports to the `DistanceFromNet` home spot. Without the teleport the bots stood at the G position (2.76 m out, crease edge) instead of 1.0–1.4 m in front of the goal line; the AI only rotates and dashes laterally, it never walks home.
- **Net positions** now come from `GoalRegistry.GetGoal(team).MouthBounds` via `Utilities/RinkGeometry.cs` (scene says ±40.26 vs the old ±40.23 constants; not the cause, but no more constants).
- Deploy rule learned: stop the server before copying a mod DLL over a loaded one, or shutdown logs fill with bogus "Method has zero rva" errors.
- `Server_SeedFromWorld`/`OnPlayerSpawned` DIAG lines show each bot added to a recording exactly once.

Still to verify: SceneryLoader on server 3 (needs the client asset mod), BanIdiots on a server. In-game checks: `/help` lists `/motd`, `/delay`, `/sl`; MOTD modal appears on join; minimap icons tint/scale and the map rotates; InputControl latency shows in the SIMULATED PING slider while active; BanIdiots blocks a kick vote and the initiator sees the refusal message.

## Per-mod status (build 2026-12-03, `dotnet build demsPuckMods.sln -c Release`, before porting)

Compile errors are **first-phase only**; patch targets passed as strings (`[HarmonyPatch(typeof(X), "Method")]`, `AccessTools.Method(...)`) fail at `PatchAll()` time, not compile time, so each mod needs the runtime-target audit listed too.

### Active (workshop)
| Mod | Compile | Runtime patch targets that no longer exist | Notes |
|---|---|---|---|
| **SceneryLoader** (5786 lines) | **clean** after adding `UnityEngine.ScriptingModule.dll` | `UIChatController`, `SceneManager`, `LevelController`, `WebSocketManager.Emit`, `GameManager.Event_Everyone_OnGameStateChanged`, `BaseGameMode<…>.Event_Server_OnChatCommand` + `RegisterGameModes` via AccessTools | Reflection-heavy, so it compiles but will throw at `PatchAll` → audit `Patches/` + `Behaviors/`. Crowd/scene-name logic from b1117 should still apply. |
| **MOTD** (1953) | 2: `WebSocketManager` (PracticeModeDetector), `SceneManager` (UIChatControllerPatch) | `Event_Server_OnChatCommand`, `Server_OnClientSceneSynchronizeComplete` | Smallest port. Welcome message → subscribe `ClientSceneSynchronizeComplete`; `/motd` → ChatCommand registration; consider `Server_SendChunkedChatMessage`. |
| **InputControl** (1309) | 11: `NetworkingUtils` ×8, `ServerManager.Instance`, `PlayerInput.TickRate` ×2 | `PlayerBody.HandleInputs`, `DashLeft`, `DashRight`, `Event_Server_OnChatCommand` | Dash hooks move to `PlayerDashLeft/RightInput` events or `Dash(float)` prefix. Tick-rate logic needs `NetworkedInput<T>` review. |
| **ModifyMinimapIcons** (577) | 7: `UIMinimap.Team` ×4, `PlayerManager.Instance`, `GetInstanceID` ×2 | `playerBodyVisualElementMap` reflection | Rewrite against `playerRows` (`KeyedElementList`), `UIView.LocalTeam`, `PlayerRegistry`. New stick/puck/marker rows may deserve styling. |
| **RotateMinimap** (343) | 2: `UIMinimap.Team` | `UIMinimap.RemovePlayerBody` postfix, `playerBodyVisualElementMap` | Same as above; `RemovePlayerBody` → `OnPlayerBodyDespawned`. Fix `..\..\..` config path. |
| **PuckAIPractice** (10143) | 15 shown (`ReplayRecorderController` ×9, `ServerManagerController`, `ConnectionManagerController`, `WebSocketManager`, `PlayerManager.AddPlayer`, `ReplayRecorder.Server_Add*` ×2); more will surface after those | `SettingsManagerController`, `SettingsManager.Update*` ×8, `Player.GetPlayerJerseySkin`, `Server_RespawnCharacter`, `UIMainMenu.OnClickServerBrowser`, `PlayerBody.UpdateMesh/HandleInputs/DashLeft/DashRight`, `VoteManager.Server_AddVote`, `PlayerManager.GetPlayers`, `GameManager.OnGameStateChanged`, `SceneManager`, `Event_Server_OnChatCommand` ×5 files (Chaser/Defender/GoalieNew/Patches/Scenarios) | Biggest job. Fake-player injection must now go through `PlayerSpawned`/`PlayerBodySpawned` triggers (or private adders) so ReplayRecorder, UIMinimap and scoreboard all see bots. Note the game now has `Player.IsBot`, `BotManager`, `BotBrain`, `ChaseBotBrain`, `BotInputDriver`: worth reading before re-porting the bot driver. |

### Server-side, in development on this branch
| Mod | Compile | Notes |
|---|---|---|
| **BanIdiots** (2615) | 22: `EventManager.AddEventListener/Remove` ×4, singletons ×5 (`ChatManager`, `ServerManager`, `BanManager` ×2, `PlayerManager`), `.Value` ×9, `Vote.Passed`, `PlayerManager.GetPlayerBySteamId/GetPlayers` ×3 | `GameEvents.cs` → `Subscribe<PlayerSpawned>` + `Subscribe<VoteEnded>`; `VoteGuard` → `VoteOutcome`; `VoteKickPatch` target `Server_AddVote` → `Server_StartVote(Player, VoteProposal)` (proposal `Name` identifies kick votes; `VoteKickUtils`). Note the game itself now refuses kicking/banning admins and has IP-range bans + moderator mutes. Fix the "up two levels" path in `ModPaths.cs`. |

### Inactive (already broken before B1494, never updated for `IPuckPlugin`)
AutoJoin 7 (`ConnectionManager.Instance`, `TCPClient` API changed), ServerFavorites 9 (`ServerBrowserServer`, `UIServerBrowser.Initialize` protected, `UIManagerInputs`, `PreserveAttribute`), ServerBrowserInGame 6 (`UIManager.Instance`, `UIServerBrowser.Hide`), PlayerStickRadius 6 (`PlayerBodyV2`), FixScoreboard 1 (`UIScoreboard.UpdatePlayer`), DelayInputs 1 (`ServerManager.Instance`). Retire or revive later.

### Clean
PuckUtilities, FixChat, ServerNameInspector, FpsMeter, TestProject.

## Suggested port order
1. **PuckUtilities**: `Singletons.Get<T>()`, `ChatCommands.Register(ChatCommand)/Unregister(name)` (game-mode router via reflection), small `Events` helper that owns an `EventListener` per mod. Everything else builds on these.
2. **MOTD** (server, small) → proves event + chat-command path end to end.
3. **InputControl**, then **ModifyMinimapIcons + RotateMinimap** (share the `playerRows` reflection).
4. **SceneryLoader** runtime audit (compiles already).
5. **PuckAIPractice**.
6. **BanIdiots**.

## Release day (2026-12-07): Puck B1572.4 live

- B1572 (public beta 2026-12-06) then B1572.4 (live 2026-12-07). Compat version 1572; hotfix `.4` matches the same `B1572/` folder. Reference decompiles, `libs/` and `PuckBuildVersion` are B1572. API drift from B1551 was additive except the Patreon → Supporter rename (`PlayerSpawnRequested.IsSupporterLevelHidden`).
- All six items and the DanceClub map were republished with root (old live) + `B1572/`. The root layer is obsolete now that nobody runs b24731491; publish with `-NoLiveLayer` from here on.
- Servers 1/2/3 updated to the public dedicated-server build 27199980 (`app_update 3481440 -beta public validate`). Two SteamCMD traps: a stale `appmanifest_3481440.acf` makes the update fail with "state is 0x6" (delete it plus `steamapps/downloading|temp|shadercache` and rerun); and to force fresh workshop content, delete each item folder's files except `*.local.json`, which the server then re-downloads around.
- Server-side loader fallback: a B1572 server with only `B1551/` content logs "has no B1572 directory, loading B1551 instead" and still enables the mod. Clients are stricter and show the incompatible warning.
- Found and fixed: `Decals` must not be in SceneryLoader's removal list, it is the ice markings on B1551+.

## Servers (historical, pre-release)
Linode servers 1/2 were on b24731491 against the live backend. Dedicated servers on an outdated build are now refused by the backend and quit, so they must move to the new dedicated-server build (SteamCMD app 3481440) the moment the public branch flips, with every server-side mod (MOTD, PuckAIPractice, SceneryLoader) republished in `B1551/` layout first. New: server/game-mode config files get missing fields filled in and written back; a partial `phaseDurationMap` no longer crashes; `approvalTimeout` config option (8s default).

## B1692 (2026-12-18, "Christmas update")

Not cosmetic: Puck.dll grew 1.56 → 1.69 MB and the Unity engine assemblies changed too. New systems: `HolidayManager`/`HolidayDecoration`/`StringLights` (seasonal props in the level prefab, gated on `GlobalStateManager.Holiday`, never shown on dedicated servers), an item shop/catalog (`ItemCatalog*`, `Shop*`, `ItemModel*`, `UIItemReveal`), synchronized audio + a music player wired to `Level.MusicSpeakers`, and a `SynchronizedObjectRecord*` replay codec (`ReplaySlowMotion` → `Puck.Core.SlowMotion`).

Mod impact (audit of every Harmony target and reflected member: all present):
- `Server.FrameRate` → `Server.InputRate` (InputControl `StopControlPatch`). Only compile break.
- SceneryLoader: holiday props and PA speakers survived the hangar name lists. `RemoveArena` now hides any `HolidayDecoration` in `level_default` (component match, so next holiday is covered), re-hides them one frame after `HolidayChanged`, and disables the renderers under each `Level.MusicSpeakers` ancestor named like a speaker while leaving the AudioSources alive so server music still plays.
- Loader: a client on B1692 loads our `B1572` folders with only a warning (`"<id> has no B1692 directory, loading … B1572 instead"`); dedicated servers do the same. Republished with `B1692` folders anyway (`-NoLiveLayer`, the live layer is obsolete).
- Servers: dedicated app build 27500815; the old 0x6 fix was not needed.
