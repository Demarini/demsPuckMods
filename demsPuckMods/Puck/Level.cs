using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000010 RID: 16
public class Level : NetworkBehaviour
{
	// Token: 0x0600003F RID: 63 RVA: 0x00002A8C File Offset: 0x00000C8C
	private void Awake()
	{
		MeshRenderer component = this.boundsGameObject.GetComponent<MeshRenderer>();
		if (component == null)
		{
			Level.Logger.Warning("boundsGameObject does not have a MeshRenderer component");
			return;
		}
		this.Bounds = component.bounds;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00002ACA File Offset: 0x00000CCA
	protected override void OnNetworkPostSpawn()
	{
		EventManager.TriggerEvent("Event_Everyone_OnLevelSpawned", new Dictionary<string, object>
		{
			{
				"level",
				this
			}
		});
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00002AED File Offset: 0x00000CED
	public override void OnNetworkDespawn()
	{
		EventManager.TriggerEvent("Event_Everyone_OnLevelDespawned", new Dictionary<string, object>
		{
			{
				"level",
				this
			}
		});
		base.OnNetworkDespawn();
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00002B10 File Offset: 0x00000D10
	public void SetBlueGoalLightEnabled(bool isEnabled)
	{
		this.blueGoalLight.enabled = isEnabled;
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00002B1E File Offset: 0x00000D1E
	public void SetRedGoalLightEnabled(bool isEnabled)
	{
		this.redGoalLight.enabled = isEnabled;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00002B2C File Offset: 0x00000D2C
	public void Server_PlayBlueGoalSound()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.blueGoalSound.Server_Play(-1f, -1f, false, -1, 0f, false, false, false, 0f, false, 0f, -1f);
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00002B78 File Offset: 0x00000D78
	public void Server_PlayRedGoalSound()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.redGoalSound.Server_Play(-1f, -1f, false, -1, 0f, false, false, false, 0f, false, 0f, -1f);
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00002BC4 File Offset: 0x00000DC4
	public void Server_PlayerCheerSound(float duration)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.cheerSounds.ForEach(delegate(SynchronizedAudio cheerSound)
		{
			cheerSound.Server_Play(-1f, -1f, false, -1, 0f, false, false, true, 3f, true, 3f, duration);
		});
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00002C04 File Offset: 0x00000E04
	public void Server_PlayHornSound()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.hornSound.Server_Play(-1f, -1f, false, -1, 0f, false, false, false, 0f, false, 0f, -1f);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00002C74 File Offset: 0x00000E74
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000021FA File Offset: 0x000003FA
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00002C8A File Offset: 0x00000E8A
	protected internal override string __getTypeName()
	{
		return "Level";
	}

	// Token: 0x04000022 RID: 34
	private static readonly global::Logger Logger = new global::Logger("Level");

	// Token: 0x04000023 RID: 35
	[Header("References")]
	[SerializeField]
	private GameObject boundsGameObject;

	// Token: 0x04000024 RID: 36
	[SerializeField]
	private Light blueGoalLight;

	// Token: 0x04000025 RID: 37
	[SerializeField]
	private Light redGoalLight;

	// Token: 0x04000026 RID: 38
	[SerializeField]
	private SynchronizedAudio blueGoalSound;

	// Token: 0x04000027 RID: 39
	[SerializeField]
	private SynchronizedAudio redGoalSound;

	// Token: 0x04000028 RID: 40
	[SerializeField]
	private List<SynchronizedAudio> cheerSounds = new List<SynchronizedAudio>();

	// Token: 0x04000029 RID: 41
	[SerializeField]
	private SynchronizedAudio hornSound;

	// Token: 0x0400002A RID: 42
	[HideInInspector]
	public Bounds Bounds;
}
