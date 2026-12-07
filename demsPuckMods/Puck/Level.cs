using System.Collections.Generic;
using DG.Tweening;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class Level : NetworkBehaviour
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Level");

	private readonly EventListener eventListener = new EventListener();

	[Header("References")]
	[SerializeField]
	private GameObject boundsGameObject;

	[SerializeField]
	private Light blueGoalLight;

	[SerializeField]
	private Light redGoalLight;

	[SerializeField]
	private SynchronizedAudio blueGoalSound;

	[SerializeField]
	private SynchronizedAudio redGoalSound;

	[SerializeField]
	private List<SynchronizedAudio> cheerSounds = new List<SynchronizedAudio>();

	[SerializeField]
	private SynchronizedAudio hornSound;

	[SerializeField]
	private List<AudioSource> musicSpeakers = new List<AudioSource>();

	[HideInInspector]
	public Bounds Bounds;

	public IReadOnlyList<AudioSource> MusicSpeakers => musicSpeakers;

	private void Awake()
	{
		eventListener.Subscribe<GameStateChanged>(OnGameStateChanged);
		MeshRenderer component = boundsGameObject.GetComponent<MeshRenderer>();
		if (component == null)
		{
			Logger.Warning("boundsGameObject does not have a MeshRenderer component");
		}
		else
		{
			Bounds = component.bounds;
		}
	}

	protected override void OnNetworkPostSpawn()
	{
		EventManager.Trigger(new LevelSpawned(this));
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		EventManager.Trigger(new LevelDespawned(this));
		base.OnNetworkDespawn();
	}

	private void SetBlueGoalLightEnabled(bool isEnabled)
	{
		blueGoalLight.enabled = isEnabled;
	}

	private void SetRedGoalLightEnabled(bool isEnabled)
	{
		redGoalLight.enabled = isEnabled;
	}

	public void Server_PlayBlueGoalSound()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			blueGoalSound.Server_Play();
		}
	}

	public void Server_PlayRedGoalSound()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			redGoalSound.Server_Play();
		}
	}

	public void Server_PlayCheerSound(float duration)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			cheerSounds.ForEach(delegate(SynchronizedAudio cheerSound)
			{
				cheerSound.Server_Play(-1f, -1f, isOneShot: false, -1, 0f, randomClip: false, randomTime: false, new AudioFade(3f, Ease.OutQuad), new AudioFade(3f, Ease.OutQuad), duration);
			});
		}
	}

	public void Server_PlayHornSound()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			hornSound.Server_Play();
		}
	}

	private void OnGameStateChanged(GameStateChanged eventParams)
	{
		GameState newGameState = eventParams.NewGameState;
		if (eventParams.OldGameState.Phase != newGameState.Phase)
		{
			switch (newGameState.Phase)
			{
			case GamePhase.Warmup:
			case GamePhase.PreGame:
			case GamePhase.FaceOff:
				SetBlueGoalLightEnabled(isEnabled: false);
				SetRedGoalLightEnabled(isEnabled: false);
				break;
			case GamePhase.BlueScore:
				SetRedGoalLightEnabled(isEnabled: true);
				break;
			case GamePhase.RedScore:
				SetBlueGoalLightEnabled(isEnabled: true);
				break;
			case GamePhase.Play:
				break;
			}
		}
	}

	public override void OnDestroy()
	{
		eventListener.Dispose();
		base.OnDestroy();
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "Level";
	}
}
