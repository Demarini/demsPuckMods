using System;
using DG.Tweening;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000312 RID: 786
public class Player : NetworkBehaviour
{
	// Token: 0x17000419 RID: 1049
	// (get) Token: 0x060019D2 RID: 6610 RVA: 0x00041575 File Offset: 0x0003F775
	public PlayerGameState GameState
	{
		get
		{
			return this.gameState.Value;
		}
	}

	// Token: 0x1700041A RID: 1050
	// (get) Token: 0x060019D3 RID: 6611 RVA: 0x00041582 File Offset: 0x0003F782
	public PlayerCustomizationState CustomizationState
	{
		get
		{
			return this.customizationState.Value;
		}
	}

	// Token: 0x1700041B RID: 1051
	// (get) Token: 0x060019D4 RID: 6612 RVA: 0x0004158F File Offset: 0x0003F78F
	public PlayerHandedness Handedness
	{
		get
		{
			return this.handedness.Value;
		}
	}

	// Token: 0x1700041C RID: 1052
	// (get) Token: 0x060019D5 RID: 6613 RVA: 0x0004159C File Offset: 0x0003F79C
	public string SteamId
	{
		get
		{
			return this.steamIdCache.Get(this.steamId.Value);
		}
	}

	// Token: 0x1700041D RID: 1053
	// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000415B4 File Offset: 0x0003F7B4
	public string Username
	{
		get
		{
			return this.usernameCache.Get(this.username.Value);
		}
	}

	// Token: 0x1700041E RID: 1054
	// (get) Token: 0x060019D7 RID: 6615 RVA: 0x000415CC File Offset: 0x0003F7CC
	public int Number
	{
		get
		{
			return this.number.Value;
		}
	}

	// Token: 0x1700041F RID: 1055
	// (get) Token: 0x060019D8 RID: 6616 RVA: 0x000415D9 File Offset: 0x0003F7D9
	public int PatreonLevel
	{
		get
		{
			return this.patreonLevel.Value;
		}
	}

	// Token: 0x17000420 RID: 1056
	// (get) Token: 0x060019D9 RID: 6617 RVA: 0x000415E6 File Offset: 0x0003F7E6
	public int AdminLevel
	{
		get
		{
			return this.adminLevel.Value;
		}
	}

	// Token: 0x17000421 RID: 1057
	// (get) Token: 0x060019DA RID: 6618 RVA: 0x000415F3 File Offset: 0x0003F7F3
	public bool IsPatreonLevelHidden
	{
		get
		{
			return this.isPatreonLevelHidden.Value;
		}
	}

	// Token: 0x17000422 RID: 1058
	// (get) Token: 0x060019DB RID: 6619 RVA: 0x00041600 File Offset: 0x0003F800
	public bool IsAdminLevelHidden
	{
		get
		{
			return this.isAdminLevelHidden.Value;
		}
	}

	// Token: 0x17000423 RID: 1059
	// (get) Token: 0x060019DC RID: 6620 RVA: 0x0004160D File Offset: 0x0003F80D
	public int Mmr
	{
		get
		{
			return this.mmr.Value;
		}
	}

	// Token: 0x17000424 RID: 1060
	// (get) Token: 0x060019DD RID: 6621 RVA: 0x0004161A File Offset: 0x0003F81A
	public int Goals
	{
		get
		{
			return this.goals.Value;
		}
	}

	// Token: 0x17000425 RID: 1061
	// (get) Token: 0x060019DE RID: 6622 RVA: 0x00041627 File Offset: 0x0003F827
	public int Assists
	{
		get
		{
			return this.assists.Value;
		}
	}

	// Token: 0x17000426 RID: 1062
	// (get) Token: 0x060019DF RID: 6623 RVA: 0x00041634 File Offset: 0x0003F834
	public int ShotsOnGoal
	{
		get
		{
			return this.shotsOnGoal.Value;
		}
	}

	// Token: 0x17000427 RID: 1063
	// (get) Token: 0x060019E0 RID: 6624 RVA: 0x00041641 File Offset: 0x0003F841
	public int Saves
	{
		get
		{
			return this.saves.Value;
		}
	}

	// Token: 0x17000428 RID: 1064
	// (get) Token: 0x060019E1 RID: 6625 RVA: 0x0004164E File Offset: 0x0003F84E
	public int GoalsAgainst
	{
		get
		{
			return this.goalsAgainst.Value;
		}
	}

	// Token: 0x17000429 RID: 1065
	// (get) Token: 0x060019E2 RID: 6626 RVA: 0x0004165B File Offset: 0x0003F85B
	public ulong Ping
	{
		get
		{
			return this.ping.Value;
		}
	}

	// Token: 0x1700042A RID: 1066
	// (get) Token: 0x060019E3 RID: 6627 RVA: 0x00041668 File Offset: 0x0003F868
	public bool IsMuted
	{
		get
		{
			return this.isMuted.Value;
		}
	}

	// Token: 0x1700042B RID: 1067
	// (get) Token: 0x060019E4 RID: 6628 RVA: 0x00041675 File Offset: 0x0003F875
	public bool IsServerAdmin
	{
		get
		{
			return this.isServerAdmin.Value;
		}
	}

	// Token: 0x1700042C RID: 1068
	// (get) Token: 0x060019E5 RID: 6629 RVA: 0x00041682 File Offset: 0x0003F882
	public bool IsReplay
	{
		get
		{
			return this.isReplay.Value;
		}
	}

	// Token: 0x1700042D RID: 1069
	// (get) Token: 0x060019E6 RID: 6630 RVA: 0x0004168F File Offset: 0x0003F88F
	public bool IsBot
	{
		get
		{
			return this.isBot.Value;
		}
	}

	// Token: 0x1700042E RID: 1070
	// (get) Token: 0x060019E7 RID: 6631 RVA: 0x0004169C File Offset: 0x0003F89C
	public bool CanSpawnProps
	{
		get
		{
			return this.canSpawnProps.Value;
		}
	}

	// Token: 0x1700042F RID: 1071
	// (get) Token: 0x060019E8 RID: 6632 RVA: 0x000416A9 File Offset: 0x0003F8A9
	// (set) Token: 0x060019E9 RID: 6633 RVA: 0x000416B1 File Offset: 0x0003F8B1
	[HideInInspector]
	public float ChatTickets { get; private set; }

	// Token: 0x17000430 RID: 1072
	// (get) Token: 0x060019EA RID: 6634 RVA: 0x000416BA File Offset: 0x0003F8BA
	[HideInInspector]
	public bool IsChatAvailable
	{
		get
		{
			return this.ChatTickets >= 1f;
		}
	}

	// Token: 0x17000431 RID: 1073
	// (get) Token: 0x060019EB RID: 6635 RVA: 0x000416CC File Offset: 0x0003F8CC
	[HideInInspector]
	public PlayerPhase Phase
	{
		get
		{
			return this.gameState.Value.Phase;
		}
	}

	// Token: 0x17000432 RID: 1074
	// (get) Token: 0x060019EC RID: 6636 RVA: 0x000416DE File Offset: 0x0003F8DE
	[HideInInspector]
	public PlayerTeam Team
	{
		get
		{
			return this.gameState.Value.Team;
		}
	}

	// Token: 0x17000433 RID: 1075
	// (get) Token: 0x060019ED RID: 6637 RVA: 0x000416F0 File Offset: 0x0003F8F0
	[HideInInspector]
	public PlayerRole Role
	{
		get
		{
			return this.gameState.Value.Role;
		}
	}

	// Token: 0x17000434 RID: 1076
	// (get) Token: 0x060019EE RID: 6638 RVA: 0x00041704 File Offset: 0x0003F904
	[HideInInspector]
	public PlayerLoadout Loadout
	{
		get
		{
			return this.customizationState.Value.GetLoadout(this.Team, this.Role);
		}
	}

	// Token: 0x17000435 RID: 1077
	// (get) Token: 0x060019EF RID: 6639 RVA: 0x00041730 File Offset: 0x0003F930
	[HideInInspector]
	public int FlagID
	{
		get
		{
			return this.customizationState.Value.FlagID;
		}
	}

	// Token: 0x17000436 RID: 1078
	// (get) Token: 0x060019F0 RID: 6640 RVA: 0x00041742 File Offset: 0x0003F942
	[HideInInspector]
	public int MustacheID
	{
		get
		{
			return this.customizationState.Value.MustacheID;
		}
	}

	// Token: 0x17000437 RID: 1079
	// (get) Token: 0x060019F1 RID: 6641 RVA: 0x00041754 File Offset: 0x0003F954
	[HideInInspector]
	public int BeardID
	{
		get
		{
			return this.customizationState.Value.BeardID;
		}
	}

	// Token: 0x17000438 RID: 1080
	// (get) Token: 0x060019F2 RID: 6642 RVA: 0x00041766 File Offset: 0x0003F966
	[HideInInspector]
	public bool IsCharacterSpawned
	{
		get
		{
			return this.PlayerCamera && this.PlayerBody && this.StickPositioner && this.Stick;
		}
	}

	// Token: 0x17000439 RID: 1081
	// (get) Token: 0x060019F3 RID: 6643 RVA: 0x0004179C File Offset: 0x0003F99C
	[HideInInspector]
	public bool IsSpectatorCameraSpawned
	{
		get
		{
			return this.SpectatorCamera != null;
		}
	}

	// Token: 0x060019F4 RID: 6644 RVA: 0x000417AC File Offset: 0x0003F9AC
	private void Awake()
	{
		this.PlayerInput = base.GetComponent<global::PlayerInput>();
		this.PlayerVoiceRecorder = base.GetComponent<PlayerVoiceRecorder>();
		this.StickGhosts = base.GetComponent<StickGhosts>();
		this.ChatTickets = (float)this.maxChatTickets;
		NetworkVariable<PlayerGameState> networkVariable = this.gameState;
		networkVariable.OnValueChanged = (NetworkVariable<PlayerGameState>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<PlayerGameState>.OnValueChangedDelegate(this.OnGameStateValueChanged));
		NetworkVariable<PlayerCustomizationState> networkVariable2 = this.customizationState;
		networkVariable2.OnValueChanged = (NetworkVariable<PlayerCustomizationState>.OnValueChangedDelegate)Delegate.Combine(networkVariable2.OnValueChanged, new NetworkVariable<PlayerCustomizationState>.OnValueChangedDelegate(this.OnCustomizationStateValueChanged));
		NetworkVariable<PlayerHandedness> networkVariable3 = this.handedness;
		networkVariable3.OnValueChanged = (NetworkVariable<PlayerHandedness>.OnValueChangedDelegate)Delegate.Combine(networkVariable3.OnValueChanged, new NetworkVariable<PlayerHandedness>.OnValueChangedDelegate(this.OnHandednessValueChanged));
		NetworkVariable<FixedString32Bytes> networkVariable4 = this.steamId;
		networkVariable4.OnValueChanged = (NetworkVariable<FixedString32Bytes>.OnValueChangedDelegate)Delegate.Combine(networkVariable4.OnValueChanged, new NetworkVariable<FixedString32Bytes>.OnValueChangedDelegate(this.OnSteamIdValueChanged));
		NetworkVariable<FixedString32Bytes> networkVariable5 = this.username;
		networkVariable5.OnValueChanged = (NetworkVariable<FixedString32Bytes>.OnValueChangedDelegate)Delegate.Combine(networkVariable5.OnValueChanged, new NetworkVariable<FixedString32Bytes>.OnValueChangedDelegate(this.OnUsernameValueChanged));
		NetworkVariable<int> networkVariable6 = this.number;
		networkVariable6.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable6.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnNumberValueChanged));
		NetworkVariable<int> networkVariable7 = this.patreonLevel;
		networkVariable7.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable7.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnPatreonLevelValueChanged));
		NetworkVariable<int> networkVariable8 = this.adminLevel;
		networkVariable8.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable8.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnAdminLevelValueChanged));
		NetworkVariable<bool> networkVariable9 = this.isPatreonLevelHidden;
		networkVariable9.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable9.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsPatreonLevelHiddenValueChanged));
		NetworkVariable<bool> networkVariable10 = this.isAdminLevelHidden;
		networkVariable10.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable10.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsAdminLevelHiddenValueChanged));
		NetworkVariable<int> networkVariable11 = this.mmr;
		networkVariable11.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable11.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnMmrValueChanged));
		NetworkVariable<int> networkVariable12 = this.goals;
		networkVariable12.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable12.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnGoalsValueChanged));
		NetworkVariable<int> networkVariable13 = this.assists;
		networkVariable13.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable13.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnAssistsValueChanged));
		NetworkVariable<int> networkVariable14 = this.shotsOnGoal;
		networkVariable14.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable14.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnShotsOnGoalValueChanged));
		NetworkVariable<int> networkVariable15 = this.saves;
		networkVariable15.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable15.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnSavesValueChanged));
		NetworkVariable<int> networkVariable16 = this.goalsAgainst;
		networkVariable16.OnValueChanged = (NetworkVariable<int>.OnValueChangedDelegate)Delegate.Combine(networkVariable16.OnValueChanged, new NetworkVariable<int>.OnValueChangedDelegate(this.OnGoalsAgainstValueChanged));
		NetworkVariable<ulong> networkVariable17 = this.ping;
		networkVariable17.OnValueChanged = (NetworkVariable<ulong>.OnValueChangedDelegate)Delegate.Combine(networkVariable17.OnValueChanged, new NetworkVariable<ulong>.OnValueChangedDelegate(this.OnPingValueChanged));
		NetworkVariable<bool> networkVariable18 = this.canSpawnProps;
		networkVariable18.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable18.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnCanSpawnPropsValueChanged));
		NetworkVariable<bool> networkVariable19 = this.isMuted;
		networkVariable19.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable19.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsMutedValueChanged));
		NetworkVariable<bool> networkVariable20 = this.isServerAdmin;
		networkVariable20.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable20.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsServerAdminValueChanged));
	}

	// Token: 0x060019F5 RID: 6645 RVA: 0x00041AF8 File Offset: 0x0003FCF8
	public override void OnNetworkSpawn()
	{
		InputManager.PositionSelectAction.performed += this.OnPositionSelectActionPerformed;
		InputManager.RespawnPuckAction.performed += this.OnRespawnPuckActionPerformed;
		InputManager.VoteYesAction.performed += this.OnVoteYesActionPerformed;
		InputManager.VoteNoAction.performed += this.OnVoteNoActionPerformed;
		this.eventListener.Subscribe<TeamChangeRequested>(new Action<TeamChangeRequested>(this.OnTeamChangeRequested));
		this.eventListener.Subscribe<PositionClaimRequested>(new Action<PositionClaimRequested>(this.OnPositionClaimRequested));
		this.eventListener.Subscribe<TeamSelectRequested>(new Action<TeamSelectRequested>(this.OnTeamSelectRequested));
		this.eventListener.Subscribe<PositionSelectRequested>(new Action<PositionSelectRequested>(this.OnPositionSelectRequested));
		this.eventListener.Subscribe<ForfeitRequested>(new Action<ForfeitRequested>(this.OnForfeitRequested));
		this.eventListener.Subscribe<VoteKickRequested>(new Action<VoteKickRequested>(this.OnVoteKickRequested));
		this.eventListener.Subscribe<KickRequested>(new Action<KickRequested>(this.OnKickRequested));
		this.eventListener.Subscribe<BanRequested>(new Action<BanRequested>(this.OnBanRequested));
		this.eventListener.Subscribe<VoteCastRequested>(new Action<VoteCastRequested>(this.OnVoteCastRequested));
		this.eventListener.Subscribe<OwnPropSpawnRequested>(new Action<OwnPropSpawnRequested>(this.OnOwnPropSpawnRequested));
		this.eventListener.Subscribe<OwnPropDespawnRequested>(new Action<OwnPropDespawnRequested>(this.OnOwnPropDespawnRequested));
		this.eventListener.Subscribe<OwnPropKindDespawnRequested>(new Action<OwnPropKindDespawnRequested>(this.OnOwnPropKindDespawnRequested));
		this.eventListener.Subscribe<HandednessChanged>(new Action<HandednessChanged>(this.OnHandednessChanged));
		this.eventListener.Subscribe<HideMyPatreonLevelChanged>(new Action<HideMyPatreonLevelChanged>(this.OnHideMyPatreonLevelChanged));
		this.eventListener.Subscribe<HideMyAdminLevelChanged>(new Action<HideMyAdminLevelChanged>(this.OnHideMyAdminLevelChanged));
		this.eventListener.Subscribe<PlayerPositionClaimedByPlayerChanged>(new Action<PlayerPositionClaimedByPlayerChanged>(this.OnPlayerPositionClaimedByPlayerChanged));
		base.OnNetworkSpawn();
	}

	// Token: 0x060019F6 RID: 6646 RVA: 0x00041CD3 File Offset: 0x0003FED3
	protected override void OnNetworkPostSpawn()
	{
		PlayerRegistry.Add(this);
		EventManager.Trigger<PlayerSpawned>(new PlayerSpawned(this));
		if (base.IsLocalPlayer)
		{
			this.Client_RequestPreferencesChangedSinceConnecting();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x00041CFC File Offset: 0x0003FEFC
	private void Update()
	{
		if (NetworkManager.Singleton.IsServer && this.ChatTickets < (float)this.maxChatTickets)
		{
			this.ChatTickets += this.ChatTicketsPerSecond * Time.deltaTime;
			if (this.ChatTickets > (float)this.maxChatTickets)
			{
				this.ChatTickets = (float)this.maxChatTickets;
			}
		}
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x00041D5C File Offset: 0x0003FF5C
	public override void OnNetworkDespawn()
	{
		InputManager.PositionSelectAction.performed -= this.OnPositionSelectActionPerformed;
		InputManager.RespawnPuckAction.performed -= this.OnRespawnPuckActionPerformed;
		InputManager.VoteYesAction.performed -= this.OnVoteYesActionPerformed;
		InputManager.VoteNoAction.performed -= this.OnVoteNoActionPerformed;
		if (NetworkManager.Singleton.IsServer)
		{
			this.Server_CancelDelayedGameState();
			if (this.IsCharacterSpawned)
			{
				this.Server_DespawnCharacter();
			}
			if (this.IsSpectatorCameraSpawned)
			{
				this.Server_DespawnSpectatorCamera();
			}
		}
		Player.Logger.Info(string.Format("Despawning Player ({0})", base.OwnerClientId));
		PlayerRegistry.Remove(this);
		EventManager.Trigger<PlayerDespawned>(new PlayerDespawned(this));
		this.eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x00041E30 File Offset: 0x00040030
	private void OnGameStateValueChanged(PlayerGameState oldGameState, PlayerGameState newGameState)
	{
		EventManager.Trigger<PlayerGameStateChanged>(new PlayerGameStateChanged(this, oldGameState, newGameState));
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x00041E3F File Offset: 0x0004003F
	private void OnCustomizationStateValueChanged(PlayerCustomizationState oldCustomizationState, PlayerCustomizationState newCustomizationState)
	{
		EventManager.Trigger<PlayerCustomizationStateChanged>(new PlayerCustomizationStateChanged(this, oldCustomizationState, newCustomizationState));
	}

	// Token: 0x060019FB RID: 6651 RVA: 0x00041E4E File Offset: 0x0004004E
	private void OnHandednessValueChanged(PlayerHandedness oldHandedness, PlayerHandedness newHandedness)
	{
		EventManager.Trigger<PlayerHandednessChanged>(new PlayerHandednessChanged(this, oldHandedness, newHandedness));
	}

	// Token: 0x060019FC RID: 6652 RVA: 0x00041E5D File Offset: 0x0004005D
	private void OnSteamIdValueChanged(FixedString32Bytes oldSteamId, FixedString32Bytes newSteamId)
	{
		EventManager.Trigger<PlayerSteamIdChanged>(new PlayerSteamIdChanged(this, oldSteamId, newSteamId));
	}

	// Token: 0x060019FD RID: 6653 RVA: 0x00041E6C File Offset: 0x0004006C
	private void OnUsernameValueChanged(FixedString32Bytes oldUsername, FixedString32Bytes newUsername)
	{
		EventManager.Trigger<PlayerUsernameChanged>(new PlayerUsernameChanged(this, oldUsername, newUsername));
	}

	// Token: 0x060019FE RID: 6654 RVA: 0x00041E7B File Offset: 0x0004007B
	private void OnNumberValueChanged(int oldNumber, int newNumber)
	{
		EventManager.Trigger<PlayerNumberChanged>(new PlayerNumberChanged(this, oldNumber, newNumber));
	}

	// Token: 0x060019FF RID: 6655 RVA: 0x00041E8A File Offset: 0x0004008A
	private void OnPatreonLevelValueChanged(int oldPatreonLevel, int newPatreonLevel)
	{
		EventManager.Trigger<PlayerPatreonLevelChanged>(new PlayerPatreonLevelChanged(this, oldPatreonLevel, newPatreonLevel));
	}

	// Token: 0x06001A00 RID: 6656 RVA: 0x00041E99 File Offset: 0x00040099
	private void OnAdminLevelValueChanged(int oldAdminLevel, int newAdminLevel)
	{
		EventManager.Trigger<PlayerAdminLevelChanged>(new PlayerAdminLevelChanged(this, oldAdminLevel, newAdminLevel));
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x00041EA8 File Offset: 0x000400A8
	private void OnIsPatreonLevelHiddenValueChanged(bool oldIsPatreonLevelHidden, bool newIsPatreonLevelHidden)
	{
		EventManager.Trigger<PlayerIsPatreonLevelHiddenChanged>(new PlayerIsPatreonLevelHiddenChanged(this, oldIsPatreonLevelHidden, newIsPatreonLevelHidden));
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x00041EB7 File Offset: 0x000400B7
	private void OnIsAdminLevelHiddenValueChanged(bool oldIsAdminLevelHidden, bool newIsAdminLevelHidden)
	{
		EventManager.Trigger<PlayerIsAdminLevelHiddenChanged>(new PlayerIsAdminLevelHiddenChanged(this, oldIsAdminLevelHidden, newIsAdminLevelHidden));
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x00041EC6 File Offset: 0x000400C6
	private void OnMmrValueChanged(int oldMmr, int newMmr)
	{
		EventManager.Trigger<PlayerMmrChanged>(new PlayerMmrChanged(this, oldMmr, newMmr));
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x00041ED5 File Offset: 0x000400D5
	private void OnGoalsValueChanged(int oldGoals, int newGoals)
	{
		EventManager.Trigger<PlayerGoalsChanged>(new PlayerGoalsChanged(this, oldGoals, newGoals));
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x00041EE4 File Offset: 0x000400E4
	private void OnAssistsValueChanged(int oldAssists, int newAssists)
	{
		EventManager.Trigger<PlayerAssistsChanged>(new PlayerAssistsChanged(this, oldAssists, newAssists));
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x00041EF3 File Offset: 0x000400F3
	private void OnShotsOnGoalValueChanged(int oldShotsOnGoal, int newShotsOnGoal)
	{
		EventManager.Trigger<PlayerShotsOnGoalChanged>(new PlayerShotsOnGoalChanged(this, oldShotsOnGoal, newShotsOnGoal));
	}

	// Token: 0x06001A07 RID: 6663 RVA: 0x00041F02 File Offset: 0x00040102
	private void OnSavesValueChanged(int oldSaves, int newSaves)
	{
		EventManager.Trigger<PlayerSavesChanged>(new PlayerSavesChanged(this, oldSaves, newSaves));
	}

	// Token: 0x06001A08 RID: 6664 RVA: 0x00041F11 File Offset: 0x00040111
	private void OnGoalsAgainstValueChanged(int oldGoalsAgainst, int newGoalsAgainst)
	{
		EventManager.Trigger<PlayerGoalsAgainstChanged>(new PlayerGoalsAgainstChanged(this, oldGoalsAgainst, newGoalsAgainst));
	}

	// Token: 0x06001A09 RID: 6665 RVA: 0x00041F20 File Offset: 0x00040120
	private void OnPingValueChanged(ulong oldPing, ulong newPing)
	{
		EventManager.Trigger<PlayerPingChanged>(new PlayerPingChanged(this, oldPing, newPing));
	}

	// Token: 0x06001A0A RID: 6666 RVA: 0x00041F2F File Offset: 0x0004012F
	private void OnIsMutedValueChanged(bool oldIsMuted, bool newIsMuted)
	{
		EventManager.Trigger<PlayerIsMutedChanged>(new PlayerIsMutedChanged(this, oldIsMuted, newIsMuted));
	}

	// Token: 0x06001A0B RID: 6667 RVA: 0x00041F3E File Offset: 0x0004013E
	private void OnCanSpawnPropsValueChanged(bool oldCanSpawnProps, bool newCanSpawnProps)
	{
		EventManager.Trigger<PlayerCanSpawnPropsChanged>(new PlayerCanSpawnPropsChanged(this, oldCanSpawnProps, newCanSpawnProps));
	}

	// Token: 0x06001A0C RID: 6668 RVA: 0x00041F4D File Offset: 0x0004014D
	private void OnIsServerAdminValueChanged(bool oldIsServerAdmin, bool newIsServerAdmin)
	{
		EventManager.Trigger<PlayerIsServerAdminChanged>(new PlayerIsServerAdminChanged(this, oldIsServerAdmin, newIsServerAdmin));
	}

	// Token: 0x06001A0D RID: 6669 RVA: 0x00041F5C File Offset: 0x0004015C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestTeamRpc(PlayerTeam team, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2620210071U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<PlayerTeam>(team, default(FastBufferWriter.ForEnums));
			base.__endSendRpc(ref fastBufferWriter, 2620210071U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerTeamChangeRequested>(new PlayerTeamChangeRequested(this, team));
	}

	// Token: 0x06001A0E RID: 6670 RVA: 0x00042064 File Offset: 0x00040264
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestClaimPositionRpc(NetworkObjectReference playerPositionReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 949682089U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(playerPositionReference, default(FastBufferWriter.ForNetworkSerializable));
			base.__endSendRpc(ref fastBufferWriter, 949682089U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		PlayerPosition componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<PlayerPosition>(playerPositionReference);
		EventManager.Trigger<PlayerPositionClaimRequested>(new PlayerPositionClaimRequested(this, componentFromNetworkObjectReference));
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x00042170 File Offset: 0x00040370
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestTeamSelectRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 4280154797U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 4280154797U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerTeamSelectRequested>(new PlayerTeamSelectRequested(this));
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x0004225C File Offset: 0x0004045C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestPositionSelectRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3454979199U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 3454979199U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerPositionSelectRequested>(new PlayerPositionSelectRequested(this));
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x00042348 File Offset: 0x00040548
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestPuckRespawnRpc(PuckSpawnLocation location, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 682134214U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<PuckSpawnLocation>(location, default(FastBufferWriter.ForEnums));
			base.__endSendRpc(ref fastBufferWriter, 682134214U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerPuckRespawnRequested>(new PlayerPuckRespawnRequested(this, location));
	}

	// Token: 0x06001A12 RID: 6674 RVA: 0x00042450 File Offset: 0x00040650
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestOwnPropSpawnRpc(PropType type, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1173085051U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<PropType>(type, default(FastBufferWriter.ForEnums));
			base.__endSendRpc(ref fastBufferWriter, 1173085051U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerOwnPropSpawnRequested>(new PlayerOwnPropSpawnRequested(this, type));
	}

	// Token: 0x06001A13 RID: 6675 RVA: 0x00042558 File Offset: 0x00040758
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestOwnPropDespawnRpc(NetworkObjectReference propReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1749135123U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(propReference, default(FastBufferWriter.ForNetworkSerializable));
			base.__endSendRpc(ref fastBufferWriter, 1749135123U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		Prop componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Prop>(propReference);
		if (!componentFromNetworkObjectReference)
		{
			return;
		}
		EventManager.Trigger<PlayerOwnPropDespawnRequested>(new PlayerOwnPropDespawnRequested(this, componentFromNetworkObjectReference));
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x00042670 File Offset: 0x00040870
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestOwnPropKindDespawnRpc(PropType type, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1192307097U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<PropType>(type, default(FastBufferWriter.ForEnums));
			base.__endSendRpc(ref fastBufferWriter, 1192307097U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerOwnPropKindDespawnRequested>(new PlayerOwnPropKindDespawnRequested(this, type));
	}

	// Token: 0x06001A15 RID: 6677 RVA: 0x00042778 File Offset: 0x00040978
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestForfeitRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3378576624U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 3378576624U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerForfeitRequested>(new PlayerForfeitRequested(this));
	}

	// Token: 0x06001A16 RID: 6678 RVA: 0x00042864 File Offset: 0x00040A64
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestVoteKickRpc(NetworkObjectReference targetPlayerReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 618147132U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
			base.__endSendRpc(ref fastBufferWriter, 618147132U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(targetPlayerReference);
		EventManager.Trigger<PlayerVoteKickRequested>(new PlayerVoteKickRequested(this, componentFromNetworkObjectReference));
	}

	// Token: 0x06001A17 RID: 6679 RVA: 0x00042970 File Offset: 0x00040B70
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestKickRpc(NetworkObjectReference targetPlayerReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 297486192U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
			base.__endSendRpc(ref fastBufferWriter, 297486192U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(targetPlayerReference);
		EventManager.Trigger<PlayerKickRequested>(new PlayerKickRequested(this, componentFromNetworkObjectReference));
	}

	// Token: 0x06001A18 RID: 6680 RVA: 0x00042A7C File Offset: 0x00040C7C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestBanRpc(NetworkObjectReference targetPlayerReference, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 576476320U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
			base.__endSendRpc(ref fastBufferWriter, 576476320U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(targetPlayerReference);
		EventManager.Trigger<PlayerBanRequested>(new PlayerBanRequested(this, componentFromNetworkObjectReference));
	}

	// Token: 0x06001A19 RID: 6681 RVA: 0x00042B88 File Offset: 0x00040D88
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestVoteCastRpc(int voteId, bool inFavour, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3939914739U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(writer, voteId);
			writer.WriteValueSafe<bool>(inFavour, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref writer, 3939914739U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerVoteCastRequested>(new PlayerVoteCastRequested(this, voteId, inFavour));
	}

	// Token: 0x06001A1A RID: 6682 RVA: 0x00042C9C File Offset: 0x00040E9C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestHandednessRpc(PlayerHandedness handedness, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 744616166U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<PlayerHandedness>(handedness, default(FastBufferWriter.ForEnums));
			base.__endSendRpc(ref fastBufferWriter, 744616166U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerHandednessChangeRequested>(new PlayerHandednessChangeRequested(this, handedness));
	}

	// Token: 0x06001A1B RID: 6683 RVA: 0x00042DA4 File Offset: 0x00040FA4
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestIsPatreonLevelHiddenRpc(bool isPatreonLevelHidden, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1033278341U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(isPatreonLevelHidden, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 1033278341U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerIsPatreonLevelHiddenChangeRequested>(new PlayerIsPatreonLevelHiddenChangeRequested(this, isPatreonLevelHidden));
	}

	// Token: 0x06001A1C RID: 6684 RVA: 0x00042EAC File Offset: 0x000410AC
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestIsAdminLevelHiddenRpc(bool isAdminLevelHidden, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 120945582U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(isAdminLevelHidden, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 120945582U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		EventManager.Trigger<PlayerIsAdminLevelHiddenChangeRequested>(new PlayerIsAdminLevelHiddenChangeRequested(this, isAdminLevelHidden));
	}

	// Token: 0x06001A1D RID: 6685 RVA: 0x00042FB4 File Offset: 0x000411B4
	public void Server_Initialize(PlayerSpawnRequested request)
	{
		this.gameState.Reset(request.GameState);
		this.customizationState.Reset(request.CustomizationState);
		this.handedness.Reset(request.Handedness);
		this.steamId.Reset(request.SteamId);
		this.username.Reset(request.Username);
		this.number.Reset(request.Number);
		this.patreonLevel.Reset(request.PatreonLevel);
		this.adminLevel.Reset(request.AdminLevel);
		this.isPatreonLevelHidden.Reset(request.IsPatreonLevelHidden);
		this.isAdminLevelHidden.Reset(request.IsAdminLevelHidden);
		this.mmr.Reset(request.Mmr);
		this.isMuted.Reset(request.IsMuted);
		this.isServerAdmin.Reset(request.IsServerAdmin);
		this.isReplay.Reset(request.IsReplay);
		this.isBot.Reset(request.IsBot);
	}

	// Token: 0x06001A1E RID: 6686 RVA: 0x000430DC File Offset: 0x000412DC
	public void Server_SetGameState(PlayerPhase? phase = null, PlayerTeam? team = null, PlayerRole? role = null, float? delay = null)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.Server_CancelDelayedGameState();
		if (delay == null)
		{
			this.gameState.Value = new PlayerGameState
			{
				Phase = (phase ?? this.Phase),
				Team = (team ?? this.Team),
				Role = (role ?? this.Role)
			};
			return;
		}
		this.delayedGameStateTween = DOVirtual.DelayedCall(delay.Value, delegate
		{
			this.Server_SetGameState(phase, team, role, null);
		}, true);
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x000431D1 File Offset: 0x000413D1
	public void Server_CancelDelayedGameState()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Tween tween = this.delayedGameStateTween;
		if (tween == null)
		{
			return;
		}
		tween.Kill(false);
	}

	// Token: 0x06001A20 RID: 6688 RVA: 0x000431F4 File Offset: 0x000413F4
	public void Server_SpawnCharacter(Vector3 position, Quaternion rotation, PlayerRole role)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Spawning character ({0})", base.OwnerClientId));
		if (this.IsCharacterSpawned)
		{
			this.Server_DespawnCharacter();
		}
		if (this.IsSpectatorCameraSpawned)
		{
			this.Server_DespawnSpectatorCamera();
		}
		this.Server_SpawnPlayerBody(position, rotation, role);
		this.Server_SpawnStick(this.StickPositioner.RaycastOriginPosition, Quaternion.LookRotation(this.PlayerBody.transform.right, Vector3.up), role);
	}

	// Token: 0x06001A21 RID: 6689 RVA: 0x00043280 File Offset: 0x00041480
	private void Server_SpawnPlayerCamera(PlayerBody playerBody)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Spawning PlayerCamera ({0})", base.OwnerClientId));
		PlayerCamera playerCamera = Object.Instantiate<PlayerCamera>(this.playerCameraPrefab);
		playerCamera.Server_Initialize(this);
		playerCamera.NetworkObject.SpawnWithOwnership(base.OwnerClientId, false);
		if (!playerCamera.NetworkObject.TrySetParent(playerBody.transform, false))
		{
			Player.Logger.Error(string.Format("Failed to set parent for PlayerCamera ({0})", base.OwnerClientId));
		}
	}

	// Token: 0x06001A22 RID: 6690 RVA: 0x00043310 File Offset: 0x00041510
	public void Server_SpawnPlayerBody(Vector3 position, Quaternion rotation, PlayerRole role)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Spawning PlayerBody ({0})", base.OwnerClientId));
		PlayerBody playerBody = null;
		if (role != PlayerRole.Attacker)
		{
			if (role == PlayerRole.Goalie)
			{
				playerBody = this.playerBodyGoaliePrefab;
			}
		}
		else
		{
			playerBody = this.playerBodyAttackerPrefab;
		}
		if (playerBody == null)
		{
			Player.Logger.Error(string.Format("Failed to spawn PlayerBody ({0}): Missing prefab for role {1}", base.OwnerClientId, role));
			return;
		}
		PlayerBody playerBody2 = Object.Instantiate<PlayerBody>(playerBody, position, rotation);
		playerBody2.Server_Initialize(this);
		playerBody2.NetworkObject.SpawnWithOwnership(base.OwnerClientId, false);
		if (playerBody2.NetworkObject.TrySetParent(base.gameObject.transform, true))
		{
			this.Server_SpawnPlayerCamera(playerBody2);
			this.Server_SpawnStickPositioner(playerBody2);
			return;
		}
		Player.Logger.Error(string.Format("Failed to set parent for PlayerBody ({0})", base.OwnerClientId));
	}

	// Token: 0x06001A23 RID: 6691 RVA: 0x00043400 File Offset: 0x00041600
	private void Server_SpawnStickPositioner(PlayerBody playerBody)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Spawning StickPositioner ({0})", base.OwnerClientId));
		StickPositioner stickPositioner = Object.Instantiate<StickPositioner>(this.stickPositionerPrefab);
		stickPositioner.Server_Initialize(this);
		stickPositioner.NetworkObject.SpawnWithOwnership(base.OwnerClientId, false);
		if (!stickPositioner.NetworkObject.TrySetParent(playerBody.transform, false))
		{
			Player.Logger.Error(string.Format("Failed to set parent for StickPositioner ({0})", base.OwnerClientId));
		}
	}

	// Token: 0x06001A24 RID: 6692 RVA: 0x00043490 File Offset: 0x00041690
	public void Server_SpawnStick(Vector3 position, Quaternion rotation, PlayerRole role)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Spawning Stick ({0})", base.OwnerClientId));
		Stick stick = null;
		if (role != PlayerRole.Attacker)
		{
			if (role == PlayerRole.Goalie)
			{
				stick = this.stickGoaliePrefab;
			}
		}
		else
		{
			stick = this.stickAttackerPrefab;
		}
		if (stick == null)
		{
			Player.Logger.Error(string.Format("Failed to spawn Stick ({0}): Missing prefab for role {1}", base.OwnerClientId, role));
			return;
		}
		Stick stick2 = Object.Instantiate<Stick>(stick, position, rotation);
		stick2.Server_Initialize(this);
		stick2.NetworkObject.SpawnWithOwnership(base.OwnerClientId, false);
		if (!stick2.NetworkObject.TrySetParent(base.gameObject.transform, true))
		{
			Player.Logger.Error(string.Format("Failed to set parent for Stick ({0})", base.OwnerClientId));
		}
	}

	// Token: 0x06001A25 RID: 6693 RVA: 0x0004356C File Offset: 0x0004176C
	public void Server_DespawnCharacter()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Despawning character ({0})", base.OwnerClientId));
		this.Server_DespawnPlayerBody();
		this.Server_DespawnStick();
	}

	// Token: 0x06001A26 RID: 6694 RVA: 0x000435A8 File Offset: 0x000417A8
	private void Server_DespawnPlayerCamera()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Despawning PlayerCamera ({0})", base.OwnerClientId));
		if (this.PlayerCamera && this.PlayerCamera.NetworkObject.IsSpawned)
		{
			this.PlayerCamera.NetworkObject.Despawn(true);
		}
	}

	// Token: 0x06001A27 RID: 6695 RVA: 0x00043614 File Offset: 0x00041814
	public void Server_DespawnPlayerBody()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Despawning PlayerBody ({0})", base.OwnerClientId));
		this.Server_DespawnPlayerCamera();
		this.Server_DespawnStickPositioner();
		if (this.PlayerBody && this.PlayerBody.NetworkObject.IsSpawned)
		{
			this.PlayerBody.NetworkObject.Despawn(true);
		}
	}

	// Token: 0x06001A28 RID: 6696 RVA: 0x0004368C File Offset: 0x0004188C
	private void Server_DespawnStickPositioner()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Despawning StickPositioner ({0})", base.OwnerClientId));
		if (this.StickPositioner && this.StickPositioner.NetworkObject.IsSpawned)
		{
			this.StickPositioner.NetworkObject.Despawn(true);
		}
	}

	// Token: 0x06001A29 RID: 6697 RVA: 0x000436F8 File Offset: 0x000418F8
	public void Server_DespawnStick()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Despawning Stick ({0})", base.OwnerClientId));
		if (this.Stick && this.Stick.NetworkObject.IsSpawned)
		{
			this.Stick.NetworkObject.Despawn(true);
		}
	}

	// Token: 0x06001A2A RID: 6698 RVA: 0x00043764 File Offset: 0x00041964
	public void Server_SpawnSpectatorCamera(Vector3 position, Quaternion rotation)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Spawning SpectatorCamera ({0})", base.OwnerClientId));
		if (this.IsCharacterSpawned)
		{
			this.Server_DespawnCharacter();
		}
		if (this.IsSpectatorCameraSpawned)
		{
			this.Server_DespawnSpectatorCamera();
		}
		SpectatorCamera spectatorCamera = Object.Instantiate<SpectatorCamera>(this.spectatorCameraPrefab, position, rotation);
		spectatorCamera.Server_Initialize(this);
		spectatorCamera.NetworkObject.SpawnWithOwnership(base.OwnerClientId, false);
		if (!spectatorCamera.NetworkObject.TrySetParent(base.gameObject.transform, true))
		{
			Player.Logger.Error(string.Format("Failed to set parent for SpectatorCamera ({0})", base.OwnerClientId));
		}
	}

	// Token: 0x06001A2B RID: 6699 RVA: 0x00043818 File Offset: 0x00041A18
	private void Server_DespawnSpectatorCamera()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player.Logger.Info(string.Format("Despawning SpectatorCamera ({0})", base.OwnerClientId));
		if (this.SpectatorCamera && this.SpectatorCamera.NetworkObject.IsSpawned)
		{
			this.SpectatorCamera.NetworkObject.Despawn(true);
		}
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x00043881 File Offset: 0x00041A81
	public void Server_SetPoints(int newGoals, int newAssists)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.goals.Value = newGoals;
		this.assists.Value = newAssists;
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x000438A8 File Offset: 0x00041AA8
	public void Server_SetShotStatistics(int newShotsOnGoal, int newSaves, int newGoalsAgainst)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.shotsOnGoal.Value = newShotsOnGoal;
		this.saves.Value = newSaves;
		this.goalsAgainst.Value = newGoalsAgainst;
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x000438DB File Offset: 0x00041ADB
	public void Server_SetIsServerAdmin(bool newIsServerAdmin)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.isServerAdmin.Value = newIsServerAdmin;
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x000438F6 File Offset: 0x00041AF6
	public void Server_SetIsMuted(bool newIsMuted)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.isMuted.Value = newIsMuted;
	}

	// Token: 0x06001A30 RID: 6704 RVA: 0x00043911 File Offset: 0x00041B11
	public void Server_SetCanSpawnProps(bool newCanSpawnProps)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.canSpawnProps.Value = newCanSpawnProps;
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x0004392C File Offset: 0x00041B2C
	public void Server_SetHandedness(PlayerHandedness newHandedness)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.handedness.Value = newHandedness;
	}

	// Token: 0x06001A32 RID: 6706 RVA: 0x00043947 File Offset: 0x00041B47
	public void Server_SetIsPatreonLevelHidden(bool newIsPatreonLevelHidden)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.isPatreonLevelHidden.Value = newIsPatreonLevelHidden;
	}

	// Token: 0x06001A33 RID: 6707 RVA: 0x00043962 File Offset: 0x00041B62
	public void Server_SetIsAdminLevelHidden(bool newIsAdminLevelHidden)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.isAdminLevelHidden.Value = newIsAdminLevelHidden;
	}

	// Token: 0x06001A34 RID: 6708 RVA: 0x00043980 File Offset: 0x00041B80
	public void Server_ApplyReplayBodySpawn(PlayerGameState replayGameState, PlayerCustomizationState replayCustomizationState, string replayUsername, int replayNumber)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.Server_CancelDelayedGameState();
		this.gameState.Value = replayGameState;
		this.customizationState.Value = replayCustomizationState;
		this.username.Value = replayUsername;
		this.number.Value = replayNumber;
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x000439D6 File Offset: 0x00041BD6
	public void Server_UpdatePing()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.ping.Value = NetworkManager.Singleton.NetworkConfig.NetworkTransport.GetCurrentRtt(base.OwnerClientId);
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x00043A0A File Offset: 0x00041C0A
	public void Server_ConsumeChatTicket()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.ChatTickets = Mathf.Max(0f, this.ChatTickets - 1f);
	}

	// Token: 0x06001A37 RID: 6711 RVA: 0x00043A38 File Offset: 0x00041C38
	private void Client_RequestPreferencesChangedSinceConnecting()
	{
		if (SettingsManager.Handedness != this.Handedness)
		{
			this.Client_RequestHandednessRpc(SettingsManager.Handedness, default(RpcParams));
		}
		if (SettingsManager.HideMyPatreonLevel != this.IsPatreonLevelHidden)
		{
			this.Client_RequestIsPatreonLevelHiddenRpc(SettingsManager.HideMyPatreonLevel, default(RpcParams));
		}
		if (SettingsManager.HideMyAdminLevel != this.IsAdminLevelHidden)
		{
			this.Client_RequestIsAdminLevelHiddenRpc(SettingsManager.HideMyAdminLevel, default(RpcParams));
		}
	}

	// Token: 0x06001A38 RID: 6712 RVA: 0x00043AA8 File Offset: 0x00041CA8
	private void OnPositionSelectActionPerformed(InputAction.CallbackContext context)
	{
		if (!InputUtils.IsGameplayInputAllowed())
		{
			return;
		}
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestPositionSelectRpc(default(RpcParams));
	}

	// Token: 0x06001A39 RID: 6713 RVA: 0x00043AD8 File Offset: 0x00041CD8
	private void OnRespawnPuckActionPerformed(InputAction.CallbackContext context)
	{
		if (!InputUtils.IsGameplayInputAllowed())
		{
			return;
		}
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestPuckRespawnRpc(SettingsManager.PracticePuckSpawnLocation, default(RpcParams));
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x00043B0A File Offset: 0x00041D0A
	private void OnVoteYesActionPerformed(InputAction.CallbackContext context)
	{
		this.CastPendingVote(true);
	}

	// Token: 0x06001A3B RID: 6715 RVA: 0x00043B13 File Offset: 0x00041D13
	private void OnVoteNoActionPerformed(InputAction.CallbackContext context)
	{
		this.CastPendingVote(false);
	}

	// Token: 0x06001A3C RID: 6716 RVA: 0x00043B1C File Offset: 0x00041D1C
	private void CastPendingVote(bool inFavour)
	{
		if (!InputUtils.IsGameplayInputAllowed())
		{
			return;
		}
		if (!base.IsLocalPlayer)
		{
			return;
		}
		VoteState voteState;
		if (VoteRegistry.TryGetLocalPendingVote(out voteState))
		{
			EventManager.Trigger<VoteCastRequested>(new VoteCastRequested(voteState.Id, inFavour));
		}
	}

	// Token: 0x06001A3D RID: 6717 RVA: 0x00043B54 File Offset: 0x00041D54
	private void OnOwnPropSpawnRequested(OwnPropSpawnRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestOwnPropSpawnRpc(message.Type, default(RpcParams));
	}

	// Token: 0x06001A3E RID: 6718 RVA: 0x00043B80 File Offset: 0x00041D80
	private void OnOwnPropDespawnRequested(OwnPropDespawnRequested message)
	{
		if (!base.IsLocalPlayer || !message.Prop)
		{
			return;
		}
		this.Client_RequestOwnPropDespawnRpc(new NetworkObjectReference(message.Prop.NetworkObject), default(RpcParams));
	}

	// Token: 0x06001A3F RID: 6719 RVA: 0x00043BC4 File Offset: 0x00041DC4
	private void OnOwnPropKindDespawnRequested(OwnPropKindDespawnRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestOwnPropKindDespawnRpc(message.Type, default(RpcParams));
	}

	// Token: 0x06001A40 RID: 6720 RVA: 0x00043BF0 File Offset: 0x00041DF0
	private void OnTeamChangeRequested(TeamChangeRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestTeamRpc(message.Team, default(RpcParams));
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x00043C1C File Offset: 0x00041E1C
	private void OnPositionClaimRequested(PositionClaimRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		NetworkObjectReference playerPositionReference = new NetworkObjectReference(message.PlayerPosition.NetworkObject);
		this.Client_RequestClaimPositionRpc(playerPositionReference, default(RpcParams));
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x00043C58 File Offset: 0x00041E58
	private void OnTeamSelectRequested(TeamSelectRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestTeamSelectRpc(default(RpcParams));
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x00043C80 File Offset: 0x00041E80
	private void OnPositionSelectRequested(PositionSelectRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestPositionSelectRpc(default(RpcParams));
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x00043CA8 File Offset: 0x00041EA8
	private void OnForfeitRequested(ForfeitRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestForfeitRpc(default(RpcParams));
	}

	// Token: 0x06001A45 RID: 6725 RVA: 0x00043CD0 File Offset: 0x00041ED0
	private void OnVoteKickRequested(VoteKickRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestVoteKickRpc(new NetworkObjectReference(message.TargetPlayer.NetworkObject), default(RpcParams));
	}

	// Token: 0x06001A46 RID: 6726 RVA: 0x00043D08 File Offset: 0x00041F08
	private void OnKickRequested(KickRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestKickRpc(new NetworkObjectReference(message.TargetPlayer.NetworkObject), default(RpcParams));
	}

	// Token: 0x06001A47 RID: 6727 RVA: 0x00043D40 File Offset: 0x00041F40
	private void OnBanRequested(BanRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestBanRpc(new NetworkObjectReference(message.TargetPlayer.NetworkObject), default(RpcParams));
	}

	// Token: 0x06001A48 RID: 6728 RVA: 0x00043D78 File Offset: 0x00041F78
	private void OnVoteCastRequested(VoteCastRequested message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestVoteCastRpc(message.VoteId, message.InFavour, default(RpcParams));
	}

	// Token: 0x06001A49 RID: 6729 RVA: 0x00043DAC File Offset: 0x00041FAC
	private void OnHandednessChanged(HandednessChanged message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestHandednessRpc(message.NewValue, default(RpcParams));
	}

	// Token: 0x06001A4A RID: 6730 RVA: 0x00043DD8 File Offset: 0x00041FD8
	private void OnHideMyPatreonLevelChanged(HideMyPatreonLevelChanged message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestIsPatreonLevelHiddenRpc(message.NewValue, default(RpcParams));
	}

	// Token: 0x06001A4B RID: 6731 RVA: 0x00043E04 File Offset: 0x00042004
	private void OnHideMyAdminLevelChanged(HideMyAdminLevelChanged message)
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		this.Client_RequestIsAdminLevelHiddenRpc(message.NewValue, default(RpcParams));
	}

	// Token: 0x06001A4C RID: 6732 RVA: 0x00043E30 File Offset: 0x00042030
	private void OnPlayerPositionClaimedByPlayerChanged(PlayerPositionClaimedByPlayerChanged message)
	{
		PlayerPosition playerPosition = message.PlayerPosition;
		if (message.NewClaimedByPlayer == this)
		{
			this.SetPlayerPosition(playerPosition);
			return;
		}
		if (message.OldClaimedByPlayer == this && playerPosition == this.PlayerPosition)
		{
			this.SetPlayerPosition(null);
		}
	}

	// Token: 0x06001A4D RID: 6733 RVA: 0x00043E80 File Offset: 0x00042080
	private void SetPlayerPosition(PlayerPosition playerPosition)
	{
		if (playerPosition == this.PlayerPosition)
		{
			return;
		}
		PlayerPosition playerPosition2 = this.PlayerPosition;
		this.PlayerPosition = playerPosition;
		EventManager.Trigger<PlayerPositionChanged>(new PlayerPositionChanged(this, playerPosition2, this.PlayerPosition));
	}

	// Token: 0x06001A50 RID: 6736 RVA: 0x00044068 File Offset: 0x00042268
	protected override void __initializeVariables()
	{
		bool flag = this.gameState == null;
		if (flag)
		{
			throw new Exception("Player.gameState cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.gameState.Initialize(this);
		base.__nameNetworkVariable(this.gameState, "gameState");
		this.NetworkVariableFields.Add(this.gameState);
		flag = (this.customizationState == null);
		if (flag)
		{
			throw new Exception("Player.customizationState cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.customizationState.Initialize(this);
		base.__nameNetworkVariable(this.customizationState, "customizationState");
		this.NetworkVariableFields.Add(this.customizationState);
		flag = (this.handedness == null);
		if (flag)
		{
			throw new Exception("Player.handedness cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.handedness.Initialize(this);
		base.__nameNetworkVariable(this.handedness, "handedness");
		this.NetworkVariableFields.Add(this.handedness);
		flag = (this.steamId == null);
		if (flag)
		{
			throw new Exception("Player.steamId cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.steamId.Initialize(this);
		base.__nameNetworkVariable(this.steamId, "steamId");
		this.NetworkVariableFields.Add(this.steamId);
		flag = (this.username == null);
		if (flag)
		{
			throw new Exception("Player.username cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.username.Initialize(this);
		base.__nameNetworkVariable(this.username, "username");
		this.NetworkVariableFields.Add(this.username);
		flag = (this.number == null);
		if (flag)
		{
			throw new Exception("Player.number cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.number.Initialize(this);
		base.__nameNetworkVariable(this.number, "number");
		this.NetworkVariableFields.Add(this.number);
		flag = (this.patreonLevel == null);
		if (flag)
		{
			throw new Exception("Player.patreonLevel cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.patreonLevel.Initialize(this);
		base.__nameNetworkVariable(this.patreonLevel, "patreonLevel");
		this.NetworkVariableFields.Add(this.patreonLevel);
		flag = (this.adminLevel == null);
		if (flag)
		{
			throw new Exception("Player.adminLevel cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.adminLevel.Initialize(this);
		base.__nameNetworkVariable(this.adminLevel, "adminLevel");
		this.NetworkVariableFields.Add(this.adminLevel);
		flag = (this.isPatreonLevelHidden == null);
		if (flag)
		{
			throw new Exception("Player.isPatreonLevelHidden cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isPatreonLevelHidden.Initialize(this);
		base.__nameNetworkVariable(this.isPatreonLevelHidden, "isPatreonLevelHidden");
		this.NetworkVariableFields.Add(this.isPatreonLevelHidden);
		flag = (this.isAdminLevelHidden == null);
		if (flag)
		{
			throw new Exception("Player.isAdminLevelHidden cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isAdminLevelHidden.Initialize(this);
		base.__nameNetworkVariable(this.isAdminLevelHidden, "isAdminLevelHidden");
		this.NetworkVariableFields.Add(this.isAdminLevelHidden);
		flag = (this.mmr == null);
		if (flag)
		{
			throw new Exception("Player.mmr cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.mmr.Initialize(this);
		base.__nameNetworkVariable(this.mmr, "mmr");
		this.NetworkVariableFields.Add(this.mmr);
		flag = (this.goals == null);
		if (flag)
		{
			throw new Exception("Player.goals cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.goals.Initialize(this);
		base.__nameNetworkVariable(this.goals, "goals");
		this.NetworkVariableFields.Add(this.goals);
		flag = (this.assists == null);
		if (flag)
		{
			throw new Exception("Player.assists cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.assists.Initialize(this);
		base.__nameNetworkVariable(this.assists, "assists");
		this.NetworkVariableFields.Add(this.assists);
		flag = (this.shotsOnGoal == null);
		if (flag)
		{
			throw new Exception("Player.shotsOnGoal cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.shotsOnGoal.Initialize(this);
		base.__nameNetworkVariable(this.shotsOnGoal, "shotsOnGoal");
		this.NetworkVariableFields.Add(this.shotsOnGoal);
		flag = (this.saves == null);
		if (flag)
		{
			throw new Exception("Player.saves cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.saves.Initialize(this);
		base.__nameNetworkVariable(this.saves, "saves");
		this.NetworkVariableFields.Add(this.saves);
		flag = (this.goalsAgainst == null);
		if (flag)
		{
			throw new Exception("Player.goalsAgainst cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.goalsAgainst.Initialize(this);
		base.__nameNetworkVariable(this.goalsAgainst, "goalsAgainst");
		this.NetworkVariableFields.Add(this.goalsAgainst);
		flag = (this.ping == null);
		if (flag)
		{
			throw new Exception("Player.ping cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.ping.Initialize(this);
		base.__nameNetworkVariable(this.ping, "ping");
		this.NetworkVariableFields.Add(this.ping);
		flag = (this.isMuted == null);
		if (flag)
		{
			throw new Exception("Player.isMuted cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isMuted.Initialize(this);
		base.__nameNetworkVariable(this.isMuted, "isMuted");
		this.NetworkVariableFields.Add(this.isMuted);
		flag = (this.isServerAdmin == null);
		if (flag)
		{
			throw new Exception("Player.isServerAdmin cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isServerAdmin.Initialize(this);
		base.__nameNetworkVariable(this.isServerAdmin, "isServerAdmin");
		this.NetworkVariableFields.Add(this.isServerAdmin);
		flag = (this.isReplay == null);
		if (flag)
		{
			throw new Exception("Player.isReplay cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isReplay.Initialize(this);
		base.__nameNetworkVariable(this.isReplay, "isReplay");
		this.NetworkVariableFields.Add(this.isReplay);
		flag = (this.isBot == null);
		if (flag)
		{
			throw new Exception("Player.isBot cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isBot.Initialize(this);
		base.__nameNetworkVariable(this.isBot, "isBot");
		this.NetworkVariableFields.Add(this.isBot);
		flag = (this.canSpawnProps == null);
		if (flag)
		{
			throw new Exception("Player.canSpawnProps cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.canSpawnProps.Initialize(this);
		base.__nameNetworkVariable(this.canSpawnProps, "canSpawnProps");
		this.NetworkVariableFields.Add(this.canSpawnProps);
		base.__initializeVariables();
	}

	// Token: 0x06001A51 RID: 6737 RVA: 0x0004471C File Offset: 0x0004291C
	protected override void __initializeRpcs()
	{
		base.__registerRpc(2620210071U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_2620210071), "Client_RequestTeamRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(949682089U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_949682089), "Client_RequestClaimPositionRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(4280154797U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_4280154797), "Client_RequestTeamSelectRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3454979199U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_3454979199), "Client_RequestPositionSelectRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(682134214U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_682134214), "Client_RequestPuckRespawnRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(1173085051U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_1173085051), "Client_RequestOwnPropSpawnRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(1749135123U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_1749135123), "Client_RequestOwnPropDespawnRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(1192307097U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_1192307097), "Client_RequestOwnPropKindDespawnRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3378576624U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_3378576624), "Client_RequestForfeitRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(618147132U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_618147132), "Client_RequestVoteKickRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(297486192U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_297486192), "Client_RequestKickRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(576476320U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_576476320), "Client_RequestBanRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3939914739U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_3939914739), "Client_RequestVoteCastRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(744616166U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_744616166), "Client_RequestHandednessRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(1033278341U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_1033278341), "Client_RequestIsPatreonLevelHiddenRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(120945582U, new NetworkBehaviour.RpcReceiveHandler(Player.__rpc_handler_120945582), "Client_RequestIsAdminLevelHiddenRpc", RpcInvokePermission.Everyone);
		base.__initializeRpcs();
	}

	// Token: 0x06001A52 RID: 6738 RVA: 0x00044944 File Offset: 0x00042B44
	private static void __rpc_handler_2620210071(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		PlayerTeam team;
		reader.ReadValueSafe<PlayerTeam>(out team, default(FastBufferWriter.ForEnums));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestTeamRpc(team, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A53 RID: 6739 RVA: 0x000449C4 File Offset: 0x00042BC4
	private static void __rpc_handler_949682089(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		NetworkObjectReference playerPositionReference;
		reader.ReadValueSafe<NetworkObjectReference>(out playerPositionReference, default(FastBufferWriter.ForNetworkSerializable));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestClaimPositionRpc(playerPositionReference, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A54 RID: 6740 RVA: 0x00044A44 File Offset: 0x00042C44
	private static void __rpc_handler_4280154797(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestTeamSelectRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A55 RID: 6741 RVA: 0x00044AA4 File Offset: 0x00042CA4
	private static void __rpc_handler_3454979199(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestPositionSelectRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A56 RID: 6742 RVA: 0x00044B04 File Offset: 0x00042D04
	private static void __rpc_handler_682134214(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		PuckSpawnLocation location;
		reader.ReadValueSafe<PuckSpawnLocation>(out location, default(FastBufferWriter.ForEnums));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestPuckRespawnRpc(location, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A57 RID: 6743 RVA: 0x00044B84 File Offset: 0x00042D84
	private static void __rpc_handler_1173085051(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		PropType type;
		reader.ReadValueSafe<PropType>(out type, default(FastBufferWriter.ForEnums));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestOwnPropSpawnRpc(type, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A58 RID: 6744 RVA: 0x00044C04 File Offset: 0x00042E04
	private static void __rpc_handler_1749135123(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		NetworkObjectReference propReference;
		reader.ReadValueSafe<NetworkObjectReference>(out propReference, default(FastBufferWriter.ForNetworkSerializable));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestOwnPropDespawnRpc(propReference, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A59 RID: 6745 RVA: 0x00044C84 File Offset: 0x00042E84
	private static void __rpc_handler_1192307097(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		PropType type;
		reader.ReadValueSafe<PropType>(out type, default(FastBufferWriter.ForEnums));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestOwnPropKindDespawnRpc(type, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A5A RID: 6746 RVA: 0x00044D04 File Offset: 0x00042F04
	private static void __rpc_handler_3378576624(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestForfeitRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A5B RID: 6747 RVA: 0x00044D64 File Offset: 0x00042F64
	private static void __rpc_handler_618147132(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		NetworkObjectReference targetPlayerReference;
		reader.ReadValueSafe<NetworkObjectReference>(out targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestVoteKickRpc(targetPlayerReference, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A5C RID: 6748 RVA: 0x00044DE4 File Offset: 0x00042FE4
	private static void __rpc_handler_297486192(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		NetworkObjectReference targetPlayerReference;
		reader.ReadValueSafe<NetworkObjectReference>(out targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestKickRpc(targetPlayerReference, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A5D RID: 6749 RVA: 0x00044E64 File Offset: 0x00043064
	private static void __rpc_handler_576476320(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		NetworkObjectReference targetPlayerReference;
		reader.ReadValueSafe<NetworkObjectReference>(out targetPlayerReference, default(FastBufferWriter.ForNetworkSerializable));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestBanRpc(targetPlayerReference, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A5E RID: 6750 RVA: 0x00044EE4 File Offset: 0x000430E4
	private static void __rpc_handler_3939914739(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		int voteId;
		ByteUnpacker.ReadValueBitPacked(reader, out voteId);
		bool inFavour;
		reader.ReadValueSafe<bool>(out inFavour, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestVoteCastRpc(voteId, inFavour, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A5F RID: 6751 RVA: 0x00044F74 File Offset: 0x00043174
	private static void __rpc_handler_744616166(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		PlayerHandedness playerHandedness;
		reader.ReadValueSafe<PlayerHandedness>(out playerHandedness, default(FastBufferWriter.ForEnums));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestHandednessRpc(playerHandedness, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A60 RID: 6752 RVA: 0x00044FF4 File Offset: 0x000431F4
	private static void __rpc_handler_1033278341(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool flag;
		reader.ReadValueSafe<bool>(out flag, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestIsPatreonLevelHiddenRpc(flag, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A61 RID: 6753 RVA: 0x00045074 File Offset: 0x00043274
	private static void __rpc_handler_120945582(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool flag;
		reader.ReadValueSafe<bool>(out flag, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((Player)target).Client_RequestIsAdminLevelHiddenRpc(flag, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001A62 RID: 6754 RVA: 0x000450F2 File Offset: 0x000432F2
	protected internal override string __getTypeName()
	{
		return "Player";
	}

	// Token: 0x040009F5 RID: 2549
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040009F6 RID: 2550
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("Player");

	// Token: 0x040009F7 RID: 2551
	[Header("Settings")]
	[SerializeField]
	private int maxChatTickets = 3;

	// Token: 0x040009F8 RID: 2552
	[SerializeField]
	public float ChatTicketsPerSecond = 3f;

	// Token: 0x040009F9 RID: 2553
	[Header("Prefabs")]
	[SerializeField]
	private PlayerCamera playerCameraPrefab;

	// Token: 0x040009FA RID: 2554
	[SerializeField]
	private PlayerBody playerBodyAttackerPrefab;

	// Token: 0x040009FB RID: 2555
	[SerializeField]
	private PlayerBody playerBodyGoaliePrefab;

	// Token: 0x040009FC RID: 2556
	[SerializeField]
	private StickPositioner stickPositionerPrefab;

	// Token: 0x040009FD RID: 2557
	[SerializeField]
	private SpectatorCamera spectatorCameraPrefab;

	// Token: 0x040009FE RID: 2558
	[SerializeField]
	private Stick stickAttackerPrefab;

	// Token: 0x040009FF RID: 2559
	[SerializeField]
	private Stick stickGoaliePrefab;

	// Token: 0x04000A00 RID: 2560
	private readonly NetworkVariable<PlayerGameState> gameState = new NetworkVariable<PlayerGameState>(default(PlayerGameState), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A01 RID: 2561
	private readonly NetworkVariable<PlayerCustomizationState> customizationState = new NetworkVariable<PlayerCustomizationState>(default(PlayerCustomizationState), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A02 RID: 2562
	private readonly NetworkVariable<PlayerHandedness> handedness = new NetworkVariable<PlayerHandedness>(PlayerHandedness.None, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A03 RID: 2563
	private readonly NetworkVariable<FixedString32Bytes> steamId = new NetworkVariable<FixedString32Bytes>(default(FixedString32Bytes), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A04 RID: 2564
	private readonly NetworkVariable<FixedString32Bytes> username = new NetworkVariable<FixedString32Bytes>(default(FixedString32Bytes), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A05 RID: 2565
	private readonly NetworkVariable<int> number = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A06 RID: 2566
	private readonly NetworkVariable<int> patreonLevel = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A07 RID: 2567
	private readonly NetworkVariable<int> adminLevel = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A08 RID: 2568
	private readonly NetworkVariable<bool> isPatreonLevelHidden = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A09 RID: 2569
	private readonly NetworkVariable<bool> isAdminLevelHidden = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A0A RID: 2570
	private readonly NetworkVariable<int> mmr = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A0B RID: 2571
	private readonly NetworkVariable<int> goals = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A0C RID: 2572
	private readonly NetworkVariable<int> assists = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A0D RID: 2573
	private readonly NetworkVariable<int> shotsOnGoal = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A0E RID: 2574
	private readonly NetworkVariable<int> saves = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A0F RID: 2575
	private readonly NetworkVariable<int> goalsAgainst = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A10 RID: 2576
	private readonly NetworkVariable<ulong> ping = new NetworkVariable<ulong>(0UL, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A11 RID: 2577
	private readonly NetworkVariable<bool> isMuted = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A12 RID: 2578
	private readonly NetworkVariable<bool> isServerAdmin = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A13 RID: 2579
	private readonly NetworkVariable<bool> isReplay = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A14 RID: 2580
	private readonly NetworkVariable<bool> isBot = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A15 RID: 2581
	private readonly NetworkVariable<bool> canSpawnProps = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000A16 RID: 2582
	private readonly FixedStringCache<FixedString32Bytes> steamIdCache = new FixedStringCache<FixedString32Bytes>();

	// Token: 0x04000A17 RID: 2583
	private readonly FixedStringCache<FixedString32Bytes> usernameCache = new FixedStringCache<FixedString32Bytes>();

	// Token: 0x04000A19 RID: 2585
	[HideInInspector]
	public global::PlayerInput PlayerInput;

	// Token: 0x04000A1A RID: 2586
	[HideInInspector]
	public PlayerVoiceRecorder PlayerVoiceRecorder;

	// Token: 0x04000A1B RID: 2587
	[HideInInspector]
	public StickGhosts StickGhosts;

	// Token: 0x04000A1C RID: 2588
	[HideInInspector]
	public SpectatorCamera SpectatorCamera;

	// Token: 0x04000A1D RID: 2589
	[HideInInspector]
	public PlayerCamera PlayerCamera;

	// Token: 0x04000A1E RID: 2590
	[HideInInspector]
	public PlayerBody PlayerBody;

	// Token: 0x04000A1F RID: 2591
	[HideInInspector]
	public StickPositioner StickPositioner;

	// Token: 0x04000A20 RID: 2592
	[HideInInspector]
	public Stick Stick;

	// Token: 0x04000A21 RID: 2593
	[HideInInspector]
	public PlayerPosition PlayerPosition;

	// Token: 0x04000A22 RID: 2594
	private Tween delayedGameStateTween;
}
