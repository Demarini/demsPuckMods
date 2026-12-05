using System;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000361 RID: 865
public class PlayerPosition : NetworkBehaviour
{
	// Token: 0x170004D8 RID: 1240
	// (get) Token: 0x06001E36 RID: 7734 RVA: 0x00050BA1 File Offset: 0x0004EDA1
	[HideInInspector]
	public bool IsClaimed
	{
		get
		{
			return this.ClaimedByPlayer != null;
		}
	}

	// Token: 0x06001E37 RID: 7735 RVA: 0x00050BAF File Offset: 0x0004EDAF
	private void Awake()
	{
		NetworkVariable<NetworkObjectReference> networkVariable = this.claimedByPlayerReference;
		networkVariable.OnValueChanged = (NetworkVariable<NetworkObjectReference>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<NetworkObjectReference>.OnValueChangedDelegate(this.OnClaimedByPlayerReferenceValueChanged));
	}

	// Token: 0x06001E38 RID: 7736 RVA: 0x00050BD8 File Offset: 0x0004EDD8
	protected override void OnNetworkPostSpawn()
	{
		PlayerRegistry.AddPosition(this);
		EventManager.Trigger<PlayerPositionSpawned>(new PlayerPositionSpawned(this));
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06001E39 RID: 7737 RVA: 0x00050C0F File Offset: 0x0004EE0F
	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x06001E3A RID: 7738 RVA: 0x00050C29 File Offset: 0x0004EE29
	public override void OnNetworkDespawn()
	{
		PlayerRegistry.RemovePosition(this);
		EventManager.Trigger<PlayerPositionDespawned>(new PlayerPositionDespawned(this));
		base.OnNetworkDespawn();
	}

	// Token: 0x06001E3B RID: 7739 RVA: 0x00050C44 File Offset: 0x0004EE44
	private void ProcessInitialNetworkVariableValues()
	{
		this.OnClaimedByPlayerReferenceValueChanged(default(NetworkObjectReference), this.claimedByPlayerReference.Value);
	}

	// Token: 0x06001E3C RID: 7740 RVA: 0x00050C6C File Offset: 0x0004EE6C
	private void OnClaimedByPlayerReferenceValueChanged(NetworkObjectReference oldClaimedByReference, NetworkObjectReference newClaimedByReference)
	{
		Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(oldClaimedByReference);
		Player componentFromNetworkObjectReference2 = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(newClaimedByReference);
		this.ClaimedByPlayer = componentFromNetworkObjectReference2;
		EventManager.Trigger<PlayerPositionClaimedByPlayerChanged>(new PlayerPositionClaimedByPlayerChanged(this, componentFromNetworkObjectReference, componentFromNetworkObjectReference2));
	}

	// Token: 0x06001E3D RID: 7741 RVA: 0x00050C9B File Offset: 0x0004EE9B
	public void Server_Claim(Player player)
	{
		PlayerPosition.Logger.Info(string.Format("Position {0} claimed by {1}", this.Name, player.OwnerClientId));
		this.claimedByPlayerReference.Value = new NetworkObjectReference(player.NetworkObject);
	}

	// Token: 0x06001E3E RID: 7742 RVA: 0x00050CD8 File Offset: 0x0004EED8
	public void Server_Unclaim()
	{
		PlayerPosition.Logger.Info("Position " + this.Name + " unclaimed");
		this.claimedByPlayerReference.Value = default(NetworkObjectReference);
	}

	// Token: 0x06001E41 RID: 7745 RVA: 0x00050D54 File Offset: 0x0004EF54
	protected override void __initializeVariables()
	{
		bool flag = this.claimedByPlayerReference == null;
		if (flag)
		{
			throw new Exception("PlayerPosition.claimedByPlayerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.claimedByPlayerReference.Initialize(this);
		base.__nameNetworkVariable(this.claimedByPlayerReference, "claimedByPlayerReference");
		this.NetworkVariableFields.Add(this.claimedByPlayerReference);
		base.__initializeVariables();
	}

	// Token: 0x06001E42 RID: 7746 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001E43 RID: 7747 RVA: 0x00050DB7 File Offset: 0x0004EFB7
	protected internal override string __getTypeName()
	{
		return "PlayerPosition";
	}

	// Token: 0x04000B34 RID: 2868
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("PlayerPosition");

	// Token: 0x04000B35 RID: 2869
	[Header("Settings")]
	public string Name;

	// Token: 0x04000B36 RID: 2870
	public PlayerTeam Team;

	// Token: 0x04000B37 RID: 2871
	public PlayerRole Role;

	// Token: 0x04000B38 RID: 2872
	private readonly NetworkVariable<NetworkObjectReference> claimedByPlayerReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000B39 RID: 2873
	[HideInInspector]
	public Player ClaimedByPlayer;
}
