using System;
using Unity.Netcode;
using UnityEngine;

public class Prop : NetworkBehaviour, ITeamMember
{
	private readonly NetworkVariable<NetworkObjectReference> spawnerReference = new NetworkVariable<NetworkObjectReference>();

	[Header("Settings")]
	[SerializeField]
	private PropType type;

	[SerializeField]
	private string displayName;

	[SerializeField]
	private int playerSpawnLimit;

	private MeshRenderer[] meshRenderers;

	public PropType Type => type;

	public string DisplayName => displayName;

	public int PlayerSpawnLimit => playerSpawnLimit;

	public bool IsPlayerSpawnable => playerSpawnLimit > 0;

	public Player Spawner => NetworkUtils.GetComponentFromNetworkObjectReference<Player>(spawnerReference.Value);

	public bool HasSpawner => Spawner;

	public PlayerTeam Team
	{
		get
		{
			if (!Spawner)
			{
				return PlayerTeam.None;
			}
			return Spawner.Team;
		}
	}

	public CarryableProp Carryable { get; private set; }

	public Bounds LocalBounds => RendererUtils.GetLocalBounds(base.transform, GetComponentsInChildren<MeshFilter>());

	public Vector3 Top
	{
		get
		{
			Renderer[] renderers = meshRenderers;
			Bounds bounds = RendererUtils.GetBounds(renderers, base.transform.position);
			return bounds.center + Vector3.up * bounds.extents.y;
		}
	}

	private void Awake()
	{
		Carryable = GetComponent<CarryableProp>();
		meshRenderers = GetComponentsInChildren<MeshRenderer>();
	}

	public void Server_Initialize(Player spawner)
	{
		if ((bool)spawner)
		{
			spawnerReference.Reset(new NetworkObjectReference(spawner.NetworkObject));
		}
	}

	public bool IsSpawnedBy(Player player)
	{
		if ((bool)player)
		{
			return Spawner == player;
		}
		return false;
	}

	protected override void OnNetworkPostSpawn()
	{
		PropRegistry.Add(this);
		EventManager.Trigger(new PropSpawned(this));
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		PropRegistry.Remove(this);
		EventManager.Trigger(new PropDespawned(this));
		base.OnNetworkDespawn();
	}

	protected override void __initializeVariables()
	{
		if (spawnerReference == null)
		{
			throw new Exception("Prop.spawnerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		spawnerReference.Initialize(this);
		__nameNetworkVariable(spawnerReference, "spawnerReference");
		NetworkVariableFields.Add(spawnerReference);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "Prop";
	}
}
