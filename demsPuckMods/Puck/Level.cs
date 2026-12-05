using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class Level : NetworkBehaviour
{
	// Token: 0x17000060 RID: 96
	// (get) Token: 0x06000205 RID: 517 RVA: 0x0000677A File Offset: 0x0000497A
	public IReadOnlyList<AudioSource> MusicSpeakers
	{
		get
		{
			return this.musicSpeakers;
		}
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00006784 File Offset: 0x00004984
	private void Awake()
	{
		this.eventListener.Subscribe<GameStateChanged>(new Action<GameStateChanged>(this.OnGameStateChanged));
		MeshRenderer component = this.boundsGameObject.GetComponent<MeshRenderer>();
		if (component == null)
		{
			Level.Logger.Warning("boundsGameObject does not have a MeshRenderer component");
			return;
		}
		this.Bounds = component.bounds;
	}

	// Token: 0x06000207 RID: 519 RVA: 0x000067D9 File Offset: 0x000049D9
	protected override void OnNetworkPostSpawn()
	{
		EventManager.Trigger<LevelSpawned>(new LevelSpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06000208 RID: 520 RVA: 0x000067EC File Offset: 0x000049EC
	public override void OnNetworkDespawn()
	{
		EventManager.Trigger<LevelDespawned>(new LevelDespawned(this));
		base.OnNetworkDespawn();
	}

	// Token: 0x06000209 RID: 521 RVA: 0x000067FF File Offset: 0x000049FF
	private void SetBlueGoalLightEnabled(bool isEnabled)
	{
		this.blueGoalLight.enabled = isEnabled;
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0000680D File Offset: 0x00004A0D
	private void SetRedGoalLightEnabled(bool isEnabled)
	{
		this.redGoalLight.enabled = isEnabled;
	}

	// Token: 0x0600020B RID: 523 RVA: 0x0000681C File Offset: 0x00004A1C
	public void Server_PlayBlueGoalSound()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.blueGoalSound.Server_Play(-1f, -1f, false, -1, 0f, false, false, default(AudioFade), default(AudioFade), -1f, 0f, 0f);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00006878 File Offset: 0x00004A78
	public void Server_PlayRedGoalSound()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.redGoalSound.Server_Play(-1f, -1f, false, -1, 0f, false, false, default(AudioFade), default(AudioFade), -1f, 0f, 0f);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x000068D4 File Offset: 0x00004AD4
	public void Server_PlayCheerSound(float duration)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.cheerSounds.ForEach(delegate(SynchronizedAudio cheerSound)
		{
			cheerSound.Server_Play(-1f, -1f, false, -1, 0f, false, false, new AudioFade(3f, Ease.OutQuad, 0f), new AudioFade(3f, Ease.OutQuad, 0f), duration, 0f, 0f);
		});
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00006914 File Offset: 0x00004B14
	public void Server_PlayHornSound()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.hornSound.Server_Play(-1f, -1f, false, -1, 0f, false, false, default(AudioFade), default(AudioFade), -1f, 0f, 0f);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00006970 File Offset: 0x00004B70
	private void OnGameStateChanged(GameStateChanged eventParams)
	{
		GameState newGameState = eventParams.NewGameState;
		if (eventParams.OldGameState.Phase == newGameState.Phase)
		{
			return;
		}
		switch (newGameState.Phase)
		{
		case GamePhase.Warmup:
		case GamePhase.PreGame:
		case GamePhase.FaceOff:
			this.SetBlueGoalLightEnabled(false);
			this.SetRedGoalLightEnabled(false);
			return;
		case GamePhase.Play:
			break;
		case GamePhase.BlueScore:
			this.SetRedGoalLightEnabled(true);
			return;
		case GamePhase.RedScore:
			this.SetBlueGoalLightEnabled(true);
			break;
		default:
			return;
		}
	}

	// Token: 0x06000210 RID: 528 RVA: 0x000069E0 File Offset: 0x00004BE0
	public override void OnDestroy()
	{
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00006A30 File Offset: 0x00004C30
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00006A50 File Offset: 0x00004C50
	protected internal override string __getTypeName()
	{
		return "Level";
	}

	// Token: 0x04000110 RID: 272
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("Level");

	// Token: 0x04000111 RID: 273
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000112 RID: 274
	[Header("References")]
	[SerializeField]
	private GameObject boundsGameObject;

	// Token: 0x04000113 RID: 275
	[SerializeField]
	private Light blueGoalLight;

	// Token: 0x04000114 RID: 276
	[SerializeField]
	private Light redGoalLight;

	// Token: 0x04000115 RID: 277
	[SerializeField]
	private SynchronizedAudio blueGoalSound;

	// Token: 0x04000116 RID: 278
	[SerializeField]
	private SynchronizedAudio redGoalSound;

	// Token: 0x04000117 RID: 279
	[SerializeField]
	private List<SynchronizedAudio> cheerSounds = new List<SynchronizedAudio>();

	// Token: 0x04000118 RID: 280
	[SerializeField]
	private SynchronizedAudio hornSound;

	// Token: 0x04000119 RID: 281
	[SerializeField]
	private List<AudioSource> musicSpeakers = new List<AudioSource>();

	// Token: 0x0400011A RID: 282
	[HideInInspector]
	public Bounds Bounds;
}
