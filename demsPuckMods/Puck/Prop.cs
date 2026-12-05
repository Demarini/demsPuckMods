using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000383 RID: 899
public class Prop : NetworkBehaviour, ITeamMember
{
	// Token: 0x170004F5 RID: 1269
	// (get) Token: 0x06001F7E RID: 8062 RVA: 0x0005578F File Offset: 0x0005398F
	public PropType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x170004F6 RID: 1270
	// (get) Token: 0x06001F7F RID: 8063 RVA: 0x00055797 File Offset: 0x00053997
	public string DisplayName
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x170004F7 RID: 1271
	// (get) Token: 0x06001F80 RID: 8064 RVA: 0x0005579F File Offset: 0x0005399F
	public int PlayerSpawnLimit
	{
		get
		{
			return this.playerSpawnLimit;
		}
	}

	// Token: 0x170004F8 RID: 1272
	// (get) Token: 0x06001F81 RID: 8065 RVA: 0x000557A7 File Offset: 0x000539A7
	public bool IsPlayerSpawnable
	{
		get
		{
			return this.playerSpawnLimit > 0;
		}
	}

	// Token: 0x170004F9 RID: 1273
	// (get) Token: 0x06001F82 RID: 8066 RVA: 0x000557B2 File Offset: 0x000539B2
	public Player Spawner
	{
		get
		{
			return NetworkUtils.GetComponentFromNetworkObjectReference<Player>(this.spawnerReference.Value);
		}
	}

	// Token: 0x170004FA RID: 1274
	// (get) Token: 0x06001F83 RID: 8067 RVA: 0x000557C4 File Offset: 0x000539C4
	public bool HasSpawner
	{
		get
		{
			return this.Spawner;
		}
	}

	// Token: 0x170004FB RID: 1275
	// (get) Token: 0x06001F84 RID: 8068 RVA: 0x000557D1 File Offset: 0x000539D1
	public PlayerTeam Team
	{
		get
		{
			if (!this.Spawner)
			{
				return PlayerTeam.None;
			}
			return this.Spawner.Team;
		}
	}

	// Token: 0x170004FC RID: 1276
	// (get) Token: 0x06001F85 RID: 8069 RVA: 0x000557ED File Offset: 0x000539ED
	// (set) Token: 0x06001F86 RID: 8070 RVA: 0x000557F5 File Offset: 0x000539F5
	public CarryableProp Carryable { get; private set; }

	// Token: 0x170004FD RID: 1277
	// (get) Token: 0x06001F87 RID: 8071 RVA: 0x000557FE File Offset: 0x000539FE
	public Bounds LocalBounds
	{
		get
		{
			return RendererUtils.GetLocalBounds(base.transform, base.GetComponentsInChildren<MeshFilter>());
		}
	}

	// Token: 0x170004FE RID: 1278
	// (get) Token: 0x06001F88 RID: 8072 RVA: 0x00055814 File Offset: 0x00053A14
	public Vector3 Top
	{
		get
		{
			Renderer[] renderers = this.meshRenderers;
			Bounds bounds = RendererUtils.GetBounds(renderers, base.transform.position);
			return bounds.center + Vector3.up * bounds.extents.y;
		}
	}

	// Token: 0x06001F89 RID: 8073 RVA: 0x0005585C File Offset: 0x00053A5C
	private void Awake()
	{
		this.Carryable = base.GetComponent<CarryableProp>();
		this.meshRenderers = base.GetComponentsInChildren<MeshRenderer>();
	}

	// Token: 0x06001F8A RID: 8074 RVA: 0x00055876 File Offset: 0x00053A76
	public void Server_Initialize(Player spawner)
	{
		if (spawner)
		{
			this.spawnerReference.Reset(new NetworkObjectReference(spawner.NetworkObject));
		}
	}

	// Token: 0x06001F8B RID: 8075 RVA: 0x00055896 File Offset: 0x00053A96
	public bool IsSpawnedBy(Player player)
	{
		return player && this.Spawner == player;
	}

	// Token: 0x06001F8C RID: 8076 RVA: 0x000558AE File Offset: 0x00053AAE
	protected override void OnNetworkPostSpawn()
	{
		PropRegistry.Add(this);
		EventManager.Trigger<PropSpawned>(new PropSpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x000558C7 File Offset: 0x00053AC7
	public override void OnNetworkDespawn()
	{
		PropRegistry.Remove(this);
		EventManager.Trigger<PropDespawned>(new PropDespawned(this));
		base.OnNetworkDespawn();
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x0005590C File Offset: 0x00053B0C
	protected override void __initializeVariables()
	{
		bool flag = this.spawnerReference == null;
		if (flag)
		{
			throw new Exception("Prop.spawnerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.spawnerReference.Initialize(this);
		base.__nameNetworkVariable(this.spawnerReference, "spawnerReference");
		this.NetworkVariableFields.Add(this.spawnerReference);
		base.__initializeVariables();
	}

	// Token: 0x06001F90 RID: 8080 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001F91 RID: 8081 RVA: 0x0005596F File Offset: 0x00053B6F
	protected internal override string __getTypeName()
	{
		return "Prop";
	}

	// Token: 0x04000C1F RID: 3103
	private readonly NetworkVariable<NetworkObjectReference> spawnerReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000C20 RID: 3104
	[Header("Settings")]
	[SerializeField]
	private PropType type;

	// Token: 0x04000C21 RID: 3105
	[SerializeField]
	private string displayName;

	// Token: 0x04000C22 RID: 3106
	[SerializeField]
	private int playerSpawnLimit;

	// Token: 0x04000C23 RID: 3107
	private MeshRenderer[] meshRenderers;
}
