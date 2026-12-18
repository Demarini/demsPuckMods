using System;
using DG.Tweening;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : NetworkBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Player");

	[Header("Settings")]
	[SerializeField]
	private int maxChatTickets = 3;

	[SerializeField]
	public float ChatTicketsPerSecond = 3f;

	[Header("Prefabs")]
	[SerializeField]
	private PlayerCamera playerCameraPrefab;

	[SerializeField]
	private PlayerBody playerBodyAttackerPrefab;

	[SerializeField]
	private PlayerBody playerBodyGoaliePrefab;

	[SerializeField]
	private StickPositioner stickPositionerPrefab;

	[SerializeField]
	private SpectatorCamera spectatorCameraPrefab;

	[SerializeField]
	private Stick stickAttackerPrefab;

	[SerializeField]
	private Stick stickGoaliePrefab;

	private readonly NetworkVariable<PlayerGameState> gameState = new NetworkVariable<PlayerGameState>();

	private readonly NetworkVariable<PlayerCustomizationState> customizationState = new NetworkVariable<PlayerCustomizationState>();

	private readonly NetworkVariable<PlayerHandedness> handedness = new NetworkVariable<PlayerHandedness>(PlayerHandedness.None);

	private readonly NetworkVariable<FixedString32Bytes> steamId = new NetworkVariable<FixedString32Bytes>();

	private readonly NetworkVariable<FixedString32Bytes> username = new NetworkVariable<FixedString32Bytes>();

	private readonly NetworkVariable<int> number = new NetworkVariable<int>(0);

	private readonly NetworkVariable<int> supporterLevel = new NetworkVariable<int>(0);

	private readonly NetworkVariable<int> adminLevel = new NetworkVariable<int>(0);

	private readonly NetworkVariable<bool> isSupporterLevelHidden = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> isAdminLevelHidden = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<int> mmr = new NetworkVariable<int>(0);

	private readonly NetworkVariable<int> goals = new NetworkVariable<int>(0);

	private readonly NetworkVariable<int> assists = new NetworkVariable<int>(0);

	private readonly NetworkVariable<int> shotsOnGoal = new NetworkVariable<int>(0);

	private readonly NetworkVariable<int> saves = new NetworkVariable<int>(0);

	private readonly NetworkVariable<int> goalsAgainst = new NetworkVariable<int>(0);

	private readonly NetworkVariable<ulong> ping = new NetworkVariable<ulong>(0uL);

	private readonly NetworkVariable<bool> isMuted = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> isServerAdmin = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> isReplay = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> isBot = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> canSpawnProps = new NetworkVariable<bool>(value: false);

	private readonly FixedStringCache<FixedString32Bytes> steamIdCache = new FixedStringCache<FixedString32Bytes>();

	private readonly FixedStringCache<FixedString32Bytes> usernameCache = new FixedStringCache<FixedString32Bytes>();

	[HideInInspector]
	public PlayerInput PlayerInput;

	[HideInInspector]
	public PlayerVoiceRecorder PlayerVoiceRecorder;

	[HideInInspector]
	public StickGhosts StickGhosts;

	[HideInInspector]
	public SpectatorCamera SpectatorCamera;

	[HideInInspector]
	public PlayerCamera PlayerCamera;

	[HideInInspector]
	public PlayerBody PlayerBody;

	[HideInInspector]
	public StickPositioner StickPositioner;

	[HideInInspector]
	public Stick Stick;

	[HideInInspector]
	public PlayerPosition PlayerPosition;

	private Tween delayedGameStateTween;

	public PlayerGameState GameState => gameState.Value;

	public PlayerCustomizationState CustomizationState => customizationState.Value;

	public PlayerHandedness Handedness => handedness.Value;

	public string SteamId => steamIdCache.Get(steamId.Value);

	public string Username => usernameCache.Get(username.Value);

	public int Number => number.Value;

	public int SupporterLevel => supporterLevel.Value;

	public int AdminLevel => adminLevel.Value;

	public bool IsSupporterLevelHidden => isSupporterLevelHidden.Value;

	public bool IsAdminLevelHidden => isAdminLevelHidden.Value;

	public int Mmr => mmr.Value;

	public int Goals => goals.Value;

	public int Assists => assists.Value;

	public int ShotsOnGoal => shotsOnGoal.Value;

	public int Saves => saves.Value;

	public int GoalsAgainst => goalsAgainst.Value;

	public ulong Ping => ping.Value;

	public bool IsMuted => isMuted.Value;

	public bool IsServerAdmin => isServerAdmin.Value;

	public bool IsReplay => isReplay.Value;

	public bool IsBot => isBot.Value;

	public bool HasRemoteClient
	{
		get
		{
			if (!IsReplay && !IsBot)
			{
				return base.OwnerClientId != 0;
			}
			return false;
		}
	}

	public bool CanSpawnProps => canSpawnProps.Value;

	[HideInInspector]
	public float ChatTickets { get; private set; }

	[HideInInspector]
	public bool IsChatAvailable => ChatTickets >= 1f;

	[HideInInspector]
	public PlayerPhase Phase => gameState.Value.Phase;

	[HideInInspector]
	public PlayerTeam Team => gameState.Value.Team;

	[HideInInspector]
	public PlayerRole Role => gameState.Value.Role;

	[HideInInspector]
	public PlayerLoadout Loadout => customizationState.Value.GetLoadout(Team, Role);

	[HideInInspector]
	public int FlagID => customizationState.Value.FlagID;

	[HideInInspector]
	public int MustacheID => customizationState.Value.MustacheID;

	[HideInInspector]
	public int BeardID => customizationState.Value.BeardID;

	[HideInInspector]
	public bool IsCharacterSpawned
	{
		get
		{
			if ((bool)PlayerCamera && (bool)PlayerBody && (bool)StickPositioner)
			{
				return Stick;
			}
			return false;
		}
	}

	[HideInInspector]
	public bool IsSpectatorCameraSpawned => SpectatorCamera != null;

	private void Awake()
	{
		PlayerInput = GetComponent<PlayerInput>();
		PlayerVoiceRecorder = GetComponent<PlayerVoiceRecorder>();
		StickGhosts = GetComponent<StickGhosts>();
		ChatTickets = maxChatTickets;
		NetworkVariable<PlayerGameState> networkVariable = gameState;
		networkVariable.OnValueChanged = (NetworkVariable<PlayerGameState>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<PlayerGameState>.OnValueChangedDelegate(OnGameStateValueChanged));
		NetworkVariable<PlayerCustomizationState> networkVariable2 = customizationState;
		networkVariable2.OnValueChanged = (NetworkVariable<PlayerCustomizationState>.OnValueChangedDelegate)Delegate.Combine(networkVariable2.OnValueChanged, new NetworkVariable<PlayerCustomizationState>.OnValueChangedDelegate(OnCustomizationStateValueChanged));
		NetworkVariable<PlayerHandedness> networkVariable3 = handedness;
		networkVariable3.OnValueChanged = (NetworkVariable<PlayerHandedness>.OnValueChangedDelegate)Delegate.Combine(networkVariable3.OnValueChanged, new NetworkVariable<PlayerHandedness>.OnValueChangedDelegate(OnHandednessValueChanged));
		NetworkVariable<FixedString32Bytes> networkVariable4 = steamId;
		networkVariable4.OnValueChanged = (NetworkVariable<FixedString32Bytes>.OnValueChangedDelegate)Delegate.Combine(networkVariable4.OnValueChanged, new NetworkVariable<FixedString32Bytes>.OnValueChangedDelegate(OnSteamIdValueChanged));
		NetworkVariable<FixedString32Bytes> networkVariable5 = username;
		networkVariable5.OnValueChanged = (NetworkVariable<FixedString32Bytes>.OnValueChangedDelegate)Delegate.Combine(networkVariable5.OnValueChanged, new NetworkVariable<FixedString32Bytes>.OnValueChangedDelegate(OnUsernameValueChanged));
		NetworkVariable<int> networkVariable6 = number;
		networkVariable6.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable6.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnNumberValueChanged));
		NetworkVariable<int> networkVariable7 = supporterLevel;
		networkVariable7.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable7.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnSupporterLevelValueChanged));
		NetworkVariable<int> networkVariable8 = adminLevel;
		networkVariable8.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable8.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnAdminLevelValueChanged));
		NetworkVariable<bool> networkVariable9 = isSupporterLevelHidden;
		networkVariable9.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable9.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsSupporterLevelHiddenValueChanged));
		NetworkVariable<bool> networkVariable10 = isAdminLevelHidden;
		networkVariable10.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable10.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsAdminLevelHiddenValueChanged));
		NetworkVariable<int> networkVariable11 = mmr;
		networkVariable11.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable11.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnMmrValueChanged));
		NetworkVariable<int> networkVariable12 = goals;
		networkVariable12.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable12.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnGoalsValueChanged));
		NetworkVariable<int> networkVariable13 = assists;
		networkVariable13.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable13.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnAssistsValueChanged));
		NetworkVariable<int> networkVariable14 = shotsOnGoal;
		networkVariable14.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable14.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnShotsOnGoalValueChanged));
		NetworkVariable<int> networkVariable15 = saves;
		networkVariable15.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable15.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnSavesValueChanged));
		NetworkVariable<int> networkVariable16 = goalsAgainst;
		networkVariable16.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable16.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(OnGoalsAgainstValueChanged));
		NetworkVariable<ulong> networkVariable17 = ping;
		networkVariable17.OnValueChanged = (NetworkVariable<ulong>.OnValueChangedDelegate)Delegate.Combine(networkVariable17.OnValueChanged, new NetworkVariable<ulong>.OnValueChangedDelegate(OnPingValueChanged));
		NetworkVariable<bool> networkVariable18 = canSpawnProps;
		networkVariable18.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable18.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnCanSpawnPropsValueChanged));
		NetworkVariable<bool> networkVariable19 = isMuted;
		networkVariable19.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable19.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsMutedValueChanged));
		NetworkVariable<bool> networkVariable20 = isServerAdmin;
		networkVariable20.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable20.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsServerAdminValueChanged));
	}

	public override void OnNetworkSpawn()
	{
		InputManager.PositionSelectAction.performed += OnPositionSelectActionPerformed;
		InputManager.RespawnPuckAction.performed += OnRespawnPuckActionPerformed;
		InputManager.VoteYesAction.performed += OnVoteYesActionPerformed;
		InputManager.VoteNoAction.performed += OnVoteNoActionPerformed;
		eventListener.Subscribe<TeamChangeRequested>(OnTeamChangeRequested);
		eventListener.Subscribe<PositionClaimRequested>(OnPositionClaimRequested);
		eventListener.Subscribe<TeamSelectRequested>(OnTeamSelectRequested);
		eventListener.Subscribe<PositionSelectRequested>(OnPositionSelectRequested);
		eventListener.Subscribe<ForfeitRequested>(OnForfeitRequested);
		eventListener.Subscribe<VoteKickRequested>(OnVoteKickRequested);
		eventListener.Subscribe<KickRequested>(OnKickRequested);
		eventListener.Subscribe<BanRequested>(OnBanRequested);
		eventListener.Subscribe<VoteCastRequested>(OnVoteCastRequested);
		eventListener.Subscribe<OwnPropSpawnRequested>(OnOwnPropSpawnRequested);
		eventListener.Subscribe<OwnPropDespawnRequested>(OnOwnPropDespawnRequested);
		eventListener.Subscribe<OwnPropKindDespawnRequested>(OnOwnPropKindDespawnRequested);
		eventListener.Subscribe<HandednessChanged>(OnHandednessChanged);
		eventListener.Subscribe<HideMySupporterLevelChanged>(OnHideMySupporterLevelChanged);
		eventListener.Subscribe<HideMyAdminLevelChanged>(OnHideMyAdminLevelChanged);
		eventListener.Subscribe<PlayerPositionClaimedByPlayerChanged>(OnPlayerPositionClaimedByPlayerChanged);
		base.OnNetworkSpawn();
	}

	protected override void OnNetworkPostSpawn()
	{
		PlayerRegistry.Add(this);
		EventManager.Trigger(new PlayerSpawned(this));
		if (base.IsLocalPlayer)
		{
			Client_RequestPreferencesChangedSinceConnecting();
		}
		base.OnNetworkPostSpawn();
	}

	private void Update()
	{
		if (NetworkManager.Singleton.IsServer && ChatTickets < (float)maxChatTickets)
		{
			ChatTickets += ChatTicketsPerSecond * TimeManager.AppDeltaTime;
			if (ChatTickets > (float)maxChatTickets)
			{
				ChatTickets = maxChatTickets;
			}
		}
	}

	public override void OnNetworkDespawn()
	{
		InputManager.PositionSelectAction.performed -= OnPositionSelectActionPerformed;
		InputManager.RespawnPuckAction.performed -= OnRespawnPuckActionPerformed;
		InputManager.VoteYesAction.performed -= OnVoteYesActionPerformed;
		InputManager.VoteNoAction.performed -= OnVoteNoActionPerformed;
		if (NetworkManager.Singleton.IsServer)
		{
			Server_CancelDelayedGameState();
			if (IsCharacterSpawned)
			{
				Server_DespawnCharacter();
			}
			if (IsSpectatorCameraSpawned)
			{
				Server_DespawnSpectatorCamera();
			}
		}
		Logger.Info($"Despawning Player ({base.OwnerClientId})");
		PlayerRegistry.Remove(this);
		EventManager.Trigger(new PlayerDespawned(this));
		eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	private void OnGameStateValueChanged(PlayerGameState oldGameState, PlayerGameState newGameState)
	{
		EventManager.Trigger(new PlayerGameStateChanged(this, oldGameState, newGameState));
	}

	private void OnCustomizationStateValueChanged(PlayerCustomizationState oldCustomizationState, PlayerCustomizationState newCustomizationState)
	{
		EventManager.Trigger(new PlayerCustomizationStateChanged(this, oldCustomizationState, newCustomizationState));
	}

	private void OnHandednessValueChanged(PlayerHandedness oldHandedness, PlayerHandedness newHandedness)
	{
		EventManager.Trigger(new PlayerHandednessChanged(this, oldHandedness, newHandedness));
	}

	private void OnSteamIdValueChanged(FixedString32Bytes oldSteamId, FixedString32Bytes newSteamId)
	{
		EventManager.Trigger(new PlayerSteamIdChanged(this, oldSteamId, newSteamId));
	}

	private void OnUsernameValueChanged(FixedString32Bytes oldUsername, FixedString32Bytes newUsername)
	{
		EventManager.Trigger(new PlayerUsernameChanged(this, oldUsername, newUsername));
	}

	private void OnNumberValueChanged(int oldNumber, int newNumber)
	{
		EventManager.Trigger(new PlayerNumberChanged(this, oldNumber, newNumber));
	}

	private void OnSupporterLevelValueChanged(int oldSupporterLevel, int newSupporterLevel)
	{
		EventManager.Trigger(new PlayerSupporterLevelChanged(this, oldSupporterLevel, newSupporterLevel));
	}

	private void OnAdminLevelValueChanged(int oldAdminLevel, int newAdminLevel)
	{
		EventManager.Trigger(new PlayerAdminLevelChanged(this, oldAdminLevel, newAdminLevel));
	}

	private void OnIsSupporterLevelHiddenValueChanged(bool oldIsSupporterLevelHidden, bool newIsSupporterLevelHidden)
	{
		EventManager.Trigger(new PlayerIsSupporterLevelHiddenChanged(this, oldIsSupporterLevelHidden, newIsSupporterLevelHidden));
	}

	private void OnIsAdminLevelHiddenValueChanged(bool oldIsAdminLevelHidden, bool newIsAdminLevelHidden)
	{
		EventManager.Trigger(new PlayerIsAdminLevelHiddenChanged(this, oldIsAdminLevelHidden, newIsAdminLevelHidden));
	}

	private void OnMmrValueChanged(int oldMmr, int newMmr)
	{
		EventManager.Trigger(new PlayerMmrChanged(this, oldMmr, newMmr));
	}

	private void OnGoalsValueChanged(int oldGoals, int newGoals)
	{
		EventManager.Trigger(new PlayerGoalsChanged(this, oldGoals, newGoals));
	}

	private void OnAssistsValueChanged(int oldAssists, int newAssists)
	{
		EventManager.Trigger(new PlayerAssistsChanged(this, oldAssists, newAssists));
	}

	private void OnShotsOnGoalValueChanged(int oldShotsOnGoal, int newShotsOnGoal)
	{
		EventManager.Trigger(new PlayerShotsOnGoalChanged(this, oldShotsOnGoal, newShotsOnGoal));
	}

	private void OnSavesValueChanged(int oldSaves, int newSaves)
	{
		EventManager.Trigger(new PlayerSavesChanged(this, oldSaves, newSaves));
	}

	private void OnGoalsAgainstValueChanged(int oldGoalsAgainst, int newGoalsAgainst)
	{
		EventManager.Trigger(new PlayerGoalsAgainstChanged(this, oldGoalsAgainst, newGoalsAgainst));
	}

	private void OnPingValueChanged(ulong oldPing, ulong newPing)
	{
		EventManager.Trigger(new PlayerPingChanged(this, oldPing, newPing));
	}

	private void OnIsMutedValueChanged(bool oldIsMuted, bool newIsMuted)
	{
		EventManager.Trigger(new PlayerIsMutedChanged(this, oldIsMuted, newIsMuted));
	}

	private void OnCanSpawnPropsValueChanged(bool oldCanSpawnProps, bool newCanSpawnProps)
	{
		EventManager.Trigger(new PlayerCanSpawnPropsChanged(this, oldCanSpawnProps, newCanSpawnProps));
	}

	private void OnIsServerAdminValueChanged(bool oldIsServerAdmin, bool newIsServerAdmin)
	{
		EventManager.Trigger(new PlayerIsServerAdminChanged(this, oldIsServerAdmin, newIsServerAdmin));
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestTeamRpc(PlayerTeam team, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(2620210071u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in team, default(FastBufferWriter.ForEnums));
			__endSendRpc(ref bufferWriter, 2620210071u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerTeamChangeRequested(this, team));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestClaimPositionRpc(NetworkObjectReference playerPositionReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(949682089u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in playerPositionReference, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 949682089u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				PlayerPosition componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<PlayerPosition>(playerPositionReference);
				EventManager.Trigger(new PlayerPositionClaimRequested(this, componentFromNetworkObjectReference));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestTeamSelectRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(4280154797u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			__endSendRpc(ref bufferWriter, 4280154797u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerTeamSelectRequested(this));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestPositionSelectRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(3454979199u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			__endSendRpc(ref bufferWriter, 3454979199u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerPositionSelectRequested(this));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestPuckRespawnRpc(PuckSpawnLocation location, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(682134214u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in location, default(FastBufferWriter.ForEnums));
			__endSendRpc(ref bufferWriter, 682134214u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerPuckRespawnRequested(this, location));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestOwnPropSpawnRpc(PropType type, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(1173085051u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in type, default(FastBufferWriter.ForEnums));
			__endSendRpc(ref bufferWriter, 1173085051u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerOwnPropSpawnRequested(this, type));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestOwnPropDespawnRpc(NetworkObjectReference propReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(1749135123u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in propReference, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 1749135123u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			return;
		}
		__rpc_exec_stage = __RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
		{
			Prop componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Prop>(propReference);
			if ((bool)componentFromNetworkObjectReference)
			{
				EventManager.Trigger(new PlayerOwnPropDespawnRequested(this, componentFromNetworkObjectReference));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestOwnPropKindDespawnRpc(PropType type, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(1192307097u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in type, default(FastBufferWriter.ForEnums));
			__endSendRpc(ref bufferWriter, 1192307097u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerOwnPropKindDespawnRequested(this, type));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestForfeitRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(3378576624u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			__endSendRpc(ref bufferWriter, 3378576624u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerForfeitRequested(this));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestVoteKickRpc(NetworkObjectReference targetPlayerReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(618147132u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 618147132u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(targetPlayerReference);
				EventManager.Trigger(new PlayerVoteKickRequested(this, componentFromNetworkObjectReference));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestKickRpc(NetworkObjectReference targetPlayerReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(297486192u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 297486192u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(targetPlayerReference);
				EventManager.Trigger(new PlayerKickRequested(this, componentFromNetworkObjectReference));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestBanRpc(NetworkObjectReference targetPlayerReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(576476320u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 576476320u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(targetPlayerReference);
				EventManager.Trigger(new PlayerBanRequested(this, componentFromNetworkObjectReference));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestVoteCastRpc(int voteId, bool inFavour, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(3939914739u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(bufferWriter, voteId);
			bufferWriter.WriteValueSafe(in inFavour, default(FastBufferWriter.ForPrimitives));
			__endSendRpc(ref bufferWriter, 3939914739u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerVoteCastRequested(this, voteId, inFavour));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestHandednessRpc(PlayerHandedness handedness, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(744616166u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in handedness, default(FastBufferWriter.ForEnums));
			__endSendRpc(ref bufferWriter, 744616166u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerHandednessChangeRequested(this, handedness));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestIsSupporterLevelHiddenRpc(bool isSupporterLevelHidden, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(1714357839u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in isSupporterLevelHidden, default(FastBufferWriter.ForPrimitives));
			__endSendRpc(ref bufferWriter, 1714357839u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerIsSupporterLevelHiddenChangeRequested(this, isSupporterLevelHidden));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestIsAdminLevelHiddenRpc(bool isAdminLevelHidden, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(120945582u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in isAdminLevelHidden, default(FastBufferWriter.ForPrimitives));
			__endSendRpc(ref bufferWriter, 120945582u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				EventManager.Trigger(new PlayerIsAdminLevelHiddenChangeRequested(this, isAdminLevelHidden));
			}
		}
	}

	public void Server_Initialize(PlayerSpawnRequested request)
	{
		gameState.Reset(request.GameState);
		customizationState.Reset(request.CustomizationState);
		handedness.Reset(request.Handedness);
		steamId.Reset(request.SteamId);
		username.Reset(request.Username);
		number.Reset(request.Number);
		supporterLevel.Reset(request.SupporterLevel);
		adminLevel.Reset(request.AdminLevel);
		isSupporterLevelHidden.Reset(request.IsSupporterLevelHidden);
		isAdminLevelHidden.Reset(request.IsAdminLevelHidden);
		mmr.Reset(request.Mmr);
		isMuted.Reset(request.IsMuted);
		isServerAdmin.Reset(request.IsServerAdmin);
		isReplay.Reset(request.IsReplay);
		isBot.Reset(request.IsBot);
	}

	public void Server_SetGameState(PlayerPhase? phase = null, PlayerTeam? team = null, PlayerRole? role = null, float? delay = null)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Server_CancelDelayedGameState();
		if (!delay.HasValue)
		{
			gameState.Value = new PlayerGameState
			{
				Phase = (phase ?? Phase),
				Team = (team ?? Team),
				Role = (role ?? Role)
			};
		}
		else
		{
			delayedGameStateTween = TimeManager.Delay(delay.Value, delegate
			{
				Server_SetGameState(phase, team, role);
			}, Clock.App);
		}
	}

	public void Server_CancelDelayedGameState()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			delayedGameStateTween?.Kill();
		}
	}

	public void Server_SpawnCharacter(Vector3 position, Quaternion rotation, PlayerRole role)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Spawning character ({base.OwnerClientId})");
			if (IsCharacterSpawned)
			{
				Server_DespawnCharacter();
			}
			if (IsSpectatorCameraSpawned)
			{
				Server_DespawnSpectatorCamera();
			}
			PlayerInput.Server_ResetStickRaycastOriginAngle(Handedness);
			Server_SpawnPlayerBody(position, rotation, role);
			Server_SpawnStickAtAim(role);
		}
	}

	private void Server_SpawnStickAtAim(PlayerRole role)
	{
		Stick stickPrefab = GetStickPrefab(role);
		if (stickPrefab == null || StickPositioner == null)
		{
			Logger.Error($"Failed to spawn Stick ({base.OwnerClientId}): Missing prefab or StickPositioner for role {role}");
			return;
		}
		StickPositioner.GetStickPose(PlayerInput.StickRaycastOriginAngleInput.ServerValue, stickPrefab.BladeHandleLocalPosition, out var position, out var rotation);
		Server_SpawnStick(position, rotation, role);
	}

	private void Server_SpawnPlayerCamera(PlayerBody playerBody)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Spawning PlayerCamera ({base.OwnerClientId})");
			PlayerCamera playerCamera = UnityEngine.Object.Instantiate(playerCameraPrefab);
			playerCamera.Server_Initialize(this);
			playerCamera.NetworkObject.SpawnWithOwnership(base.OwnerClientId);
			if (!playerCamera.NetworkObject.TrySetParent(playerBody.transform, worldPositionStays: false))
			{
				Logger.Error($"Failed to set parent for PlayerCamera ({base.OwnerClientId})");
			}
		}
	}

	public void Server_SpawnPlayerBody(Vector3 position, Quaternion rotation, PlayerRole role)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Logger.Info($"Spawning PlayerBody ({base.OwnerClientId})");
		PlayerBody playerBody = null;
		switch (role)
		{
		case PlayerRole.Attacker:
			playerBody = playerBodyAttackerPrefab;
			break;
		case PlayerRole.Goalie:
			playerBody = playerBodyGoaliePrefab;
			break;
		}
		if (playerBody == null)
		{
			Logger.Error($"Failed to spawn PlayerBody ({base.OwnerClientId}): Missing prefab for role {role}");
			return;
		}
		PlayerBody playerBody2 = UnityEngine.Object.Instantiate(playerBody, position, rotation);
		playerBody2.Server_Initialize(this);
		playerBody2.NetworkObject.SpawnWithOwnership(base.OwnerClientId);
		if (playerBody2.NetworkObject.TrySetParent(base.gameObject.transform))
		{
			Server_SpawnPlayerCamera(playerBody2);
			Server_SpawnStickPositioner(playerBody2);
		}
		else
		{
			Logger.Error($"Failed to set parent for PlayerBody ({base.OwnerClientId})");
		}
	}

	private void Server_SpawnStickPositioner(PlayerBody playerBody)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Spawning StickPositioner ({base.OwnerClientId})");
			StickPositioner stickPositioner = UnityEngine.Object.Instantiate(stickPositionerPrefab);
			stickPositioner.Server_Initialize(this);
			stickPositioner.NetworkObject.SpawnWithOwnership(base.OwnerClientId);
			if (!stickPositioner.NetworkObject.TrySetParent(playerBody.transform, worldPositionStays: false))
			{
				Logger.Error($"Failed to set parent for StickPositioner ({base.OwnerClientId})");
			}
		}
	}

	public void Server_SpawnStick(Vector3 position, Quaternion rotation, PlayerRole role)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Logger.Info($"Spawning Stick ({base.OwnerClientId})");
		Stick stickPrefab = GetStickPrefab(role);
		if (stickPrefab == null)
		{
			Logger.Error($"Failed to spawn Stick ({base.OwnerClientId}): Missing prefab for role {role}");
			return;
		}
		Stick stick = UnityEngine.Object.Instantiate(stickPrefab, position, rotation);
		stick.Server_Initialize(this);
		stick.NetworkObject.SpawnWithOwnership(base.OwnerClientId);
		if (!stick.NetworkObject.TrySetParent(base.gameObject.transform))
		{
			Logger.Error($"Failed to set parent for Stick ({base.OwnerClientId})");
		}
	}

	private Stick GetStickPrefab(PlayerRole role)
	{
		return role switch
		{
			PlayerRole.Attacker => stickAttackerPrefab, 
			PlayerRole.Goalie => stickGoaliePrefab, 
			_ => null, 
		};
	}

	public void Server_DespawnCharacter()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Despawning character ({base.OwnerClientId})");
			Server_DespawnPlayerBody();
			Server_DespawnStick();
		}
	}

	private void Server_DespawnPlayerCamera()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Despawning PlayerCamera ({base.OwnerClientId})");
			if ((bool)PlayerCamera && PlayerCamera.NetworkObject.IsSpawned)
			{
				PlayerCamera.NetworkObject.Despawn();
			}
		}
	}

	public void Server_DespawnPlayerBody()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Despawning PlayerBody ({base.OwnerClientId})");
			Server_DespawnPlayerCamera();
			Server_DespawnStickPositioner();
			if ((bool)PlayerBody && PlayerBody.NetworkObject.IsSpawned)
			{
				PlayerBody.NetworkObject.Despawn();
			}
		}
	}

	private void Server_DespawnStickPositioner()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Despawning StickPositioner ({base.OwnerClientId})");
			if ((bool)StickPositioner && StickPositioner.NetworkObject.IsSpawned)
			{
				StickPositioner.NetworkObject.Despawn();
			}
		}
	}

	public void Server_DespawnStick()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Despawning Stick ({base.OwnerClientId})");
			if ((bool)Stick && Stick.NetworkObject.IsSpawned)
			{
				Stick.NetworkObject.Despawn();
			}
		}
	}

	public void Server_SpawnSpectatorCamera(Vector3 position, Quaternion rotation)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Spawning SpectatorCamera ({base.OwnerClientId})");
			if (IsCharacterSpawned)
			{
				Server_DespawnCharacter();
			}
			if (IsSpectatorCameraSpawned)
			{
				Server_DespawnSpectatorCamera();
			}
			SpectatorCamera spectatorCamera = UnityEngine.Object.Instantiate(spectatorCameraPrefab, position, rotation);
			spectatorCamera.Server_Initialize(this);
			spectatorCamera.NetworkObject.SpawnWithOwnership(base.OwnerClientId);
			if (!spectatorCamera.NetworkObject.TrySetParent(base.gameObject.transform))
			{
				Logger.Error($"Failed to set parent for SpectatorCamera ({base.OwnerClientId})");
			}
		}
	}

	private void Server_DespawnSpectatorCamera()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info($"Despawning SpectatorCamera ({base.OwnerClientId})");
			if ((bool)SpectatorCamera && SpectatorCamera.NetworkObject.IsSpawned)
			{
				SpectatorCamera.NetworkObject.Despawn();
			}
		}
	}

	public void Server_SetPoints(int newGoals, int newAssists)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			goals.Value = newGoals;
			assists.Value = newAssists;
		}
	}

	public void Server_SetShotStatistics(int newShotsOnGoal, int newSaves, int newGoalsAgainst)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			shotsOnGoal.Value = newShotsOnGoal;
			saves.Value = newSaves;
			goalsAgainst.Value = newGoalsAgainst;
		}
	}

	public void Server_SetIsServerAdmin(bool newIsServerAdmin)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			isServerAdmin.Value = newIsServerAdmin;
		}
	}

	public void Server_SetIsMuted(bool newIsMuted)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			isMuted.Value = newIsMuted;
		}
	}

	public void Server_SetCanSpawnProps(bool newCanSpawnProps)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			canSpawnProps.Value = newCanSpawnProps;
		}
	}

	public void Server_SetHandedness(PlayerHandedness newHandedness)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			handedness.Value = newHandedness;
		}
	}

	public void Server_SetIsSupporterLevelHidden(bool newIsSupporterLevelHidden)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			isSupporterLevelHidden.Value = newIsSupporterLevelHidden;
		}
	}

	public void Server_SetIsAdminLevelHidden(bool newIsAdminLevelHidden)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			isAdminLevelHidden.Value = newIsAdminLevelHidden;
		}
	}

	public void Server_ApplyReplayBodySpawn(PlayerGameState replayGameState, PlayerCustomizationState replayCustomizationState, string replayUsername, int replayNumber)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Server_CancelDelayedGameState();
			gameState.Value = replayGameState;
			customizationState.Value = replayCustomizationState;
			username.Value = replayUsername;
			number.Value = replayNumber;
		}
	}

	public void Server_UpdatePing()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			ping.Value = NetworkManager.Singleton.NetworkConfig.NetworkTransport.GetCurrentRtt(base.OwnerClientId);
		}
	}

	public void Server_ConsumeChatTicket()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			ChatTickets = Mathf.Max(0f, ChatTickets - 1f);
		}
	}

	private void Client_RequestPreferencesChangedSinceConnecting()
	{
		if (SettingsManager.Handedness != Handedness)
		{
			Client_RequestHandednessRpc(SettingsManager.Handedness);
		}
		if (SettingsManager.HideMySupporterLevel != IsSupporterLevelHidden)
		{
			Client_RequestIsSupporterLevelHiddenRpc(SettingsManager.HideMySupporterLevel);
		}
		if (SettingsManager.HideMyAdminLevel != IsAdminLevelHidden)
		{
			Client_RequestIsAdminLevelHiddenRpc(SettingsManager.HideMyAdminLevel);
		}
	}

	private void OnPositionSelectActionPerformed(InputAction.CallbackContext context)
	{
		if (InputUtils.IsGameplayInputAllowed() && base.IsLocalPlayer)
		{
			Client_RequestPositionSelectRpc();
		}
	}

	private void OnRespawnPuckActionPerformed(InputAction.CallbackContext context)
	{
		if (InputUtils.IsGameplayInputAllowed() && base.IsLocalPlayer)
		{
			Client_RequestPuckRespawnRpc(SettingsManager.PracticePuckSpawnLocation);
		}
	}

	private void OnVoteYesActionPerformed(InputAction.CallbackContext context)
	{
		CastPendingVote(inFavour: true);
	}

	private void OnVoteNoActionPerformed(InputAction.CallbackContext context)
	{
		CastPendingVote(inFavour: false);
	}

	private void CastPendingVote(bool inFavour)
	{
		if (InputUtils.IsGameplayInputAllowed() && base.IsLocalPlayer && VoteRegistry.TryGetLocalPendingVote(out var vote))
		{
			EventManager.Trigger(new VoteCastRequested(vote.Id, inFavour));
		}
	}

	private void OnOwnPropSpawnRequested(OwnPropSpawnRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestOwnPropSpawnRpc(message.Type);
		}
	}

	private void OnOwnPropDespawnRequested(OwnPropDespawnRequested message)
	{
		if (base.IsLocalPlayer && (bool)message.Prop)
		{
			Client_RequestOwnPropDespawnRpc(new NetworkObjectReference(message.Prop.NetworkObject));
		}
	}

	private void OnOwnPropKindDespawnRequested(OwnPropKindDespawnRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestOwnPropKindDespawnRpc(message.Type);
		}
	}

	private void OnTeamChangeRequested(TeamChangeRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestTeamRpc(message.Team);
		}
	}

	private void OnPositionClaimRequested(PositionClaimRequested message)
	{
		if (base.IsLocalPlayer)
		{
			NetworkObjectReference playerPositionReference = new NetworkObjectReference(message.PlayerPosition.NetworkObject);
			Client_RequestClaimPositionRpc(playerPositionReference);
		}
	}

	private void OnTeamSelectRequested(TeamSelectRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestTeamSelectRpc();
		}
	}

	private void OnPositionSelectRequested(PositionSelectRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestPositionSelectRpc();
		}
	}

	private void OnForfeitRequested(ForfeitRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestForfeitRpc();
		}
	}

	private void OnVoteKickRequested(VoteKickRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestVoteKickRpc(new NetworkObjectReference(message.TargetPlayer.NetworkObject));
		}
	}

	private void OnKickRequested(KickRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestKickRpc(new NetworkObjectReference(message.TargetPlayer.NetworkObject));
		}
	}

	private void OnBanRequested(BanRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestBanRpc(new NetworkObjectReference(message.TargetPlayer.NetworkObject));
		}
	}

	private void OnVoteCastRequested(VoteCastRequested message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestVoteCastRpc(message.VoteId, message.InFavour);
		}
	}

	private void OnHandednessChanged(HandednessChanged message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestHandednessRpc(message.NewValue);
		}
	}

	private void OnHideMySupporterLevelChanged(HideMySupporterLevelChanged message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestIsSupporterLevelHiddenRpc(message.NewValue);
		}
	}

	private void OnHideMyAdminLevelChanged(HideMyAdminLevelChanged message)
	{
		if (base.IsLocalPlayer)
		{
			Client_RequestIsAdminLevelHiddenRpc(message.NewValue);
		}
	}

	private void OnPlayerPositionClaimedByPlayerChanged(PlayerPositionClaimedByPlayerChanged message)
	{
		PlayerPosition playerPosition = message.PlayerPosition;
		if (message.NewClaimedByPlayer == this)
		{
			SetPlayerPosition(playerPosition);
		}
		else if (message.OldClaimedByPlayer == this && playerPosition == PlayerPosition)
		{
			SetPlayerPosition(null);
		}
	}

	private void SetPlayerPosition(PlayerPosition playerPosition)
	{
		if (!(playerPosition == PlayerPosition))
		{
			PlayerPosition playerPosition2 = PlayerPosition;
			PlayerPosition = playerPosition;
			EventManager.Trigger(new PlayerPositionChanged(this, playerPosition2, PlayerPosition));
		}
	}

	protected override void __initializeVariables()
	{
		if (gameState == null)
		{
			throw new Exception("Player.gameState cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		gameState.Initialize(this);
		__nameNetworkVariable(gameState, "gameState");
		NetworkVariableFields.Add(gameState);
		if (customizationState == null)
		{
			throw new Exception("Player.customizationState cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		customizationState.Initialize(this);
		__nameNetworkVariable(customizationState, "customizationState");
		NetworkVariableFields.Add(customizationState);
		if (handedness == null)
		{
			throw new Exception("Player.handedness cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		handedness.Initialize(this);
		__nameNetworkVariable(handedness, "handedness");
		NetworkVariableFields.Add(handedness);
		if (steamId == null)
		{
			throw new Exception("Player.steamId cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		steamId.Initialize(this);
		__nameNetworkVariable(steamId, "steamId");
		NetworkVariableFields.Add(steamId);
		if (username == null)
		{
			throw new Exception("Player.username cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		username.Initialize(this);
		__nameNetworkVariable(username, "username");
		NetworkVariableFields.Add(username);
		if (number == null)
		{
			throw new Exception("Player.number cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		number.Initialize(this);
		__nameNetworkVariable(number, "number");
		NetworkVariableFields.Add(number);
		if (supporterLevel == null)
		{
			throw new Exception("Player.supporterLevel cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		supporterLevel.Initialize(this);
		__nameNetworkVariable(supporterLevel, "supporterLevel");
		NetworkVariableFields.Add(supporterLevel);
		if (adminLevel == null)
		{
			throw new Exception("Player.adminLevel cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		adminLevel.Initialize(this);
		__nameNetworkVariable(adminLevel, "adminLevel");
		NetworkVariableFields.Add(adminLevel);
		if (isSupporterLevelHidden == null)
		{
			throw new Exception("Player.isSupporterLevelHidden cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isSupporterLevelHidden.Initialize(this);
		__nameNetworkVariable(isSupporterLevelHidden, "isSupporterLevelHidden");
		NetworkVariableFields.Add(isSupporterLevelHidden);
		if (isAdminLevelHidden == null)
		{
			throw new Exception("Player.isAdminLevelHidden cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isAdminLevelHidden.Initialize(this);
		__nameNetworkVariable(isAdminLevelHidden, "isAdminLevelHidden");
		NetworkVariableFields.Add(isAdminLevelHidden);
		if (mmr == null)
		{
			throw new Exception("Player.mmr cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		mmr.Initialize(this);
		__nameNetworkVariable(mmr, "mmr");
		NetworkVariableFields.Add(mmr);
		if (goals == null)
		{
			throw new Exception("Player.goals cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		goals.Initialize(this);
		__nameNetworkVariable(goals, "goals");
		NetworkVariableFields.Add(goals);
		if (assists == null)
		{
			throw new Exception("Player.assists cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		assists.Initialize(this);
		__nameNetworkVariable(assists, "assists");
		NetworkVariableFields.Add(assists);
		if (shotsOnGoal == null)
		{
			throw new Exception("Player.shotsOnGoal cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		shotsOnGoal.Initialize(this);
		__nameNetworkVariable(shotsOnGoal, "shotsOnGoal");
		NetworkVariableFields.Add(shotsOnGoal);
		if (saves == null)
		{
			throw new Exception("Player.saves cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		saves.Initialize(this);
		__nameNetworkVariable(saves, "saves");
		NetworkVariableFields.Add(saves);
		if (goalsAgainst == null)
		{
			throw new Exception("Player.goalsAgainst cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		goalsAgainst.Initialize(this);
		__nameNetworkVariable(goalsAgainst, "goalsAgainst");
		NetworkVariableFields.Add(goalsAgainst);
		if (ping == null)
		{
			throw new Exception("Player.ping cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		ping.Initialize(this);
		__nameNetworkVariable(ping, "ping");
		NetworkVariableFields.Add(ping);
		if (isMuted == null)
		{
			throw new Exception("Player.isMuted cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isMuted.Initialize(this);
		__nameNetworkVariable(isMuted, "isMuted");
		NetworkVariableFields.Add(isMuted);
		if (isServerAdmin == null)
		{
			throw new Exception("Player.isServerAdmin cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isServerAdmin.Initialize(this);
		__nameNetworkVariable(isServerAdmin, "isServerAdmin");
		NetworkVariableFields.Add(isServerAdmin);
		if (isReplay == null)
		{
			throw new Exception("Player.isReplay cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isReplay.Initialize(this);
		__nameNetworkVariable(isReplay, "isReplay");
		NetworkVariableFields.Add(isReplay);
		if (isBot == null)
		{
			throw new Exception("Player.isBot cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isBot.Initialize(this);
		__nameNetworkVariable(isBot, "isBot");
		NetworkVariableFields.Add(isBot);
		if (canSpawnProps == null)
		{
			throw new Exception("Player.canSpawnProps cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		canSpawnProps.Initialize(this);
		__nameNetworkVariable(canSpawnProps, "canSpawnProps");
		NetworkVariableFields.Add(canSpawnProps);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(2620210071u, __rpc_handler_2620210071, "Client_RequestTeamRpc", RpcInvokePermission.Everyone);
		__registerRpc(949682089u, __rpc_handler_949682089, "Client_RequestClaimPositionRpc", RpcInvokePermission.Everyone);
		__registerRpc(4280154797u, __rpc_handler_4280154797, "Client_RequestTeamSelectRpc", RpcInvokePermission.Everyone);
		__registerRpc(3454979199u, __rpc_handler_3454979199, "Client_RequestPositionSelectRpc", RpcInvokePermission.Everyone);
		__registerRpc(682134214u, __rpc_handler_682134214, "Client_RequestPuckRespawnRpc", RpcInvokePermission.Everyone);
		__registerRpc(1173085051u, __rpc_handler_1173085051, "Client_RequestOwnPropSpawnRpc", RpcInvokePermission.Everyone);
		__registerRpc(1749135123u, __rpc_handler_1749135123, "Client_RequestOwnPropDespawnRpc", RpcInvokePermission.Everyone);
		__registerRpc(1192307097u, __rpc_handler_1192307097, "Client_RequestOwnPropKindDespawnRpc", RpcInvokePermission.Everyone);
		__registerRpc(3378576624u, __rpc_handler_3378576624, "Client_RequestForfeitRpc", RpcInvokePermission.Everyone);
		__registerRpc(618147132u, __rpc_handler_618147132, "Client_RequestVoteKickRpc", RpcInvokePermission.Everyone);
		__registerRpc(297486192u, __rpc_handler_297486192, "Client_RequestKickRpc", RpcInvokePermission.Everyone);
		__registerRpc(576476320u, __rpc_handler_576476320, "Client_RequestBanRpc", RpcInvokePermission.Everyone);
		__registerRpc(3939914739u, __rpc_handler_3939914739, "Client_RequestVoteCastRpc", RpcInvokePermission.Everyone);
		__registerRpc(744616166u, __rpc_handler_744616166, "Client_RequestHandednessRpc", RpcInvokePermission.Everyone);
		__registerRpc(1714357839u, __rpc_handler_1714357839, "Client_RequestIsSupporterLevelHiddenRpc", RpcInvokePermission.Everyone);
		__registerRpc(120945582u, __rpc_handler_120945582, "Client_RequestIsAdminLevelHiddenRpc", RpcInvokePermission.Everyone);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_2620210071(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out PlayerTeam value, default(FastBufferWriter.ForEnums));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestTeamRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_949682089(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out NetworkObjectReference value, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestClaimPositionRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_4280154797(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestTeamSelectRpc(ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_3454979199(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestPositionSelectRpc(ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_682134214(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out PuckSpawnLocation value, default(FastBufferWriter.ForEnums));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestPuckRespawnRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_1173085051(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out PropType value, default(FastBufferWriter.ForEnums));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestOwnPropSpawnRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_1749135123(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out NetworkObjectReference value, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestOwnPropDespawnRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_1192307097(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out PropType value, default(FastBufferWriter.ForEnums));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestOwnPropKindDespawnRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_3378576624(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestForfeitRpc(ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_618147132(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out NetworkObjectReference value, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestVoteKickRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_297486192(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out NetworkObjectReference value, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestKickRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_576476320(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out NetworkObjectReference value, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestBanRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_3939914739(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out int value);
			reader.ReadValueSafe(out bool value2, default(FastBufferWriter.ForPrimitives));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestVoteCastRpc(value, value2, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_744616166(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out PlayerHandedness value, default(FastBufferWriter.ForEnums));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestHandednessRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_1714357839(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out bool value, default(FastBufferWriter.ForPrimitives));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestIsSupporterLevelHiddenRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_120945582(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out bool value, default(FastBufferWriter.ForPrimitives));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((Player)target).Client_RequestIsAdminLevelHiddenRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "Player";
	}
}
