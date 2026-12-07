using System;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class PlayerPosition : NetworkBehaviour
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("PlayerPosition");

	[Header("Settings")]
	public string Name;

	public PlayerTeam Team;

	public PlayerRole Role;

	private readonly NetworkVariable<NetworkObjectReference> claimedByPlayerReference = new NetworkVariable<NetworkObjectReference>();

	[HideInInspector]
	public Player ClaimedByPlayer;

	[HideInInspector]
	public bool IsClaimed => ClaimedByPlayer != null;

	private void Awake()
	{
		NetworkVariable<NetworkObjectReference> networkVariable = claimedByPlayerReference;
		networkVariable.OnValueChanged = (NetworkVariable<NetworkObjectReference>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<NetworkObjectReference>.OnValueChangedDelegate(OnClaimedByPlayerReferenceValueChanged));
	}

	protected override void OnNetworkPostSpawn()
	{
		PlayerRegistry.AddPosition(this);
		EventManager.Trigger(new PlayerPositionSpawned(this));
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	public override void OnNetworkDespawn()
	{
		PlayerRegistry.RemovePosition(this);
		EventManager.Trigger(new PlayerPositionDespawned(this));
		base.OnNetworkDespawn();
	}

	private void ProcessInitialNetworkVariableValues()
	{
		OnClaimedByPlayerReferenceValueChanged(default(NetworkObjectReference), claimedByPlayerReference.Value);
	}

	private void OnClaimedByPlayerReferenceValueChanged(NetworkObjectReference oldClaimedByReference, NetworkObjectReference newClaimedByReference)
	{
		Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(oldClaimedByReference);
		EventManager.Trigger(new PlayerPositionClaimedByPlayerChanged(this, componentFromNetworkObjectReference, ClaimedByPlayer = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(newClaimedByReference)));
	}

	public void Server_Claim(Player player)
	{
		Logger.Info($"Position {Name} claimed by {player.OwnerClientId}");
		claimedByPlayerReference.Value = new NetworkObjectReference(player.NetworkObject);
	}

	public void Server_Unclaim()
	{
		Logger.Info("Position " + Name + " unclaimed");
		claimedByPlayerReference.Value = default(NetworkObjectReference);
	}

	protected override void __initializeVariables()
	{
		if (claimedByPlayerReference == null)
		{
			throw new Exception("PlayerPosition.claimedByPlayerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		claimedByPlayerReference.Initialize(this);
		__nameNetworkVariable(claimedByPlayerReference, "claimedByPlayerReference");
		NetworkVariableFields.Add(claimedByPlayerReference);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "PlayerPosition";
	}
}
