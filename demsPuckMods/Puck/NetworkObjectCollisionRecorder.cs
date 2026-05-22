using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class NetworkObjectCollisionRecorder : NetworkBehaviour
{
	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600009B RID: 155 RVA: 0x00003C00 File Offset: 0x00001E00
	[HideInInspector]
	public List<NetworkObjectCollision> NetworkObjectCollisions
	{
		get
		{
			return this.Buffer.AsNativeArray().ToList<NetworkObjectCollision>();
		}
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00003C17 File Offset: 0x00001E17
	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		this.InitializeNetworkVariables(null);
		base.OnNetworkPreSpawn(ref networkManager);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00003C27 File Offset: 0x00001E27
	public override void OnNetworkSpawn()
	{
		this.Buffer.OnListChanged += this.OnBufferChanged;
		base.OnNetworkSpawn();
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00003C46 File Offset: 0x00001E46
	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00003C6C File Offset: 0x00001E6C
	protected override void OnNetworkSessionSynchronized()
	{
		this.ProcessInitialNetworkVariableValues();
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00003C7A File Offset: 0x00001E7A
	public override void OnNetworkDespawn()
	{
		this.Buffer.OnListChanged -= this.OnBufferChanged;
		base.OnNetworkDespawn();
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00003C99 File Offset: 0x00001E99
	public void InitializeNetworkVariables(List<NetworkObjectCollision> buffer = null)
	{
		if (this.isNetworkVariablesInitialized)
		{
			return;
		}
		this.isNetworkVariablesInitialized = true;
		this.Buffer = new NetworkList<NetworkObjectCollision>(buffer, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00003CBC File Offset: 0x00001EBC
	private void ProcessInitialNetworkVariableValues()
	{
		this.OnBufferChanged(new NetworkListEvent<NetworkObjectCollision>
		{
			Type = NetworkListEvent<NetworkObjectCollision>.EventType.Full
		});
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00002111 File Offset: 0x00000311
	private void OnBufferChanged(NetworkListEvent<NetworkObjectCollision> changeEvent)
	{
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00003CE0 File Offset: 0x00001EE0
	private void OnCollisionEnter(Collision collision)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if ((this.collisionLayers.value & 1 << collision.gameObject.layer) == 0)
		{
			return;
		}
		NetworkObject component = collision.gameObject.GetComponent<NetworkObject>();
		if (!component)
		{
			return;
		}
		NetworkObjectReference networkObjectReference = new NetworkObjectReference(component);
		NetworkObjectCollision? networkObjectCollision = null;
		foreach (NetworkObjectCollision networkObjectCollision2 in this.Buffer)
		{
			NetworkObjectReference networkObjectReference2 = networkObjectCollision2.NetworkObjectReference;
			if (networkObjectReference2.Equals(networkObjectReference))
			{
				networkObjectCollision = new NetworkObjectCollision?(networkObjectCollision2);
				break;
			}
		}
		if (networkObjectCollision != null && this.Buffer.Contains(networkObjectCollision.Value))
		{
			this.Buffer.Remove(networkObjectCollision.Value);
		}
		if (this.Buffer.Count >= this.bufferSize)
		{
			this.Buffer.RemoveAt(0);
		}
		this.Buffer.Add(new NetworkObjectCollision
		{
			NetworkObjectReference = networkObjectReference,
			Time = Time.time
		});
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00003E20 File Offset: 0x00002020
	protected override void __initializeVariables()
	{
		bool flag = this.Buffer == null;
		if (flag)
		{
			throw new Exception("NetworkObjectCollisionRecorder.Buffer cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.Buffer.Initialize(this);
		base.__nameNetworkVariable(this.Buffer, "Buffer");
		this.NetworkVariableFields.Add(this.Buffer);
		base.__initializeVariables();
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x000021FA File Offset: 0x000003FA
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00003E83 File Offset: 0x00002083
	protected internal override string __getTypeName()
	{
		return "NetworkObjectCollisionRecorder";
	}

	// Token: 0x04000048 RID: 72
	[Header("Settings")]
	[SerializeField]
	private int bufferSize = 10;

	// Token: 0x04000049 RID: 73
	[SerializeField]
	private LayerMask collisionLayers;

	// Token: 0x0400004A RID: 74
	[HideInInspector]
	public NetworkList<NetworkObjectCollision> Buffer;

	// Token: 0x0400004B RID: 75
	private bool isNetworkVariablesInitialized;
}
