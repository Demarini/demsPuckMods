using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : NetworkBehaviourSingleton<AudioManager>
{
	private readonly EventListener eventListener = new EventListener();

	[Header("References")]
	[SerializeField]
	private AudioMixer mixer;

	[Header("Settings")]
	[SerializeField]
	[Range(0f, 10f)]
	private float fadeInDuration = 1f;

	[SerializeField]
	[Range(0f, 10f)]
	private float fadeOutDuration = 1f;

	public readonly NetworkVariable<MusicState> MusicState = new NetworkVariable<MusicState>();

	[NonSerialized]
	public SongLibrary Library;

	[NonSerialized]
	public MixerVolumes Mixer;

	[NonSerialized]
	public MusicPlayback Music;

	[NonSerialized]
	public MusicSession Session;

	private SlowMotionAudio slowMotionAudio;

	private readonly SynchronizedAudioLevelSynchronizer synchronizedAudioLevelSynchronizer = new SynchronizedAudioLevelSynchronizer();

	private bool isAudioLevelSendDue;

	public bool IsServerDriven => base.IsSpawned;

	public bool IsMusicServer
	{
		get
		{
			if (base.IsSpawned && NetworkManager.Singleton != null)
			{
				return NetworkManager.Singleton.IsServer;
			}
			return false;
		}
	}

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<GlobalVolumeChanged>(OnGlobalVolumeChanged);
		eventListener.Subscribe<AmbientVolumeChanged>(OnAmbientVolumeChanged);
		eventListener.Subscribe<GameVolumeChanged>(OnGameVolumeChanged);
		eventListener.Subscribe<VoiceVolumeChanged>(OnVoiceVolumeChanged);
		eventListener.Subscribe<UIVolumeChanged>(OnUIVolumeChanged);
		eventListener.Subscribe<MusicVolumeChanged>(OnMusicVolumeChanged);
		eventListener.Subscribe<LevelSpawned>(OnLevelSpawned);
		eventListener.Subscribe<LevelDespawned>(OnLevelDespawned);
		eventListener.Subscribe<ClientSceneSynchronizeComplete>(OnClientSceneSynchronizeComplete);
		eventListener.Subscribe<ClientDisconnectedFromServer>(OnClientDisconnectedFromServer);
		eventListener.Subscribe<SynchronizedAudioDespawned>(OnSynchronizedAudioDespawned);
		eventListener.Subscribe<MusicSkipRequested>(OnMusicSkipRequested);
		eventListener.Subscribe<SlowMotionStarted>(OnSlowMotionStarted);
		eventListener.Subscribe<SlowMotionStopped>(OnSlowMotionStopped);
		Library = new SongLibrary();
		Mixer = new MixerVolumes(mixer);
		Music = new MusicPlayback(this, Library, fadeInDuration, fadeOutDuration);
		Session = new MusicSession(this, Library);
		slowMotionAudio = new SlowMotionAudio(Mixer);
		NetworkVariable<MusicState> musicState = MusicState;
		musicState.OnValueChanged = (NetworkVariable<MusicState>.OnValueChangedDelegate)Delegate.Combine(musicState.OnValueChanged, new NetworkVariable<MusicState>.OnValueChangedDelegate(OnMusicStateValueChanged));
	}

	private void Start()
	{
		Mixer.SetGlobalVolume(SettingsManager.GlobalVolume);
		Mixer.SetAmbientVolume(SettingsManager.AmbientVolume);
		Mixer.SetGameVolume(SettingsManager.GameVolume);
		Mixer.SetVoiceVolume(SettingsManager.VoiceVolume);
		Mixer.SetUIVolume(SettingsManager.UIVolume);
		Mixer.SetMusicVolume(SettingsManager.MusicVolume);
		Music.PublishSongsLoaded();
		Music.SelectNextSong();
	}

	private void Update()
	{
		PollLibraryChanges();
		if (IsMusicServer)
		{
			Session.Server_AdvancePosition();
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		Music.Update();
		if (Music.HasSongEnded())
		{
			if (!IsServerDriven)
			{
				Music.SelectNextSong();
			}
			else if (IsMusicServer)
			{
				Session.Server_PlayNextSong();
			}
			else
			{
				Music.ClearPlayback();
			}
		}
	}

	private void LateUpdate()
	{
		if (isAudioLevelSendDue)
		{
			isAudioLevelSendDue = false;
			Server_SendAudioLevelChanges();
		}
	}

	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		MusicState.Reset();
		Session.Reset();
		base.OnNetworkPreSpawn(ref networkManager);
	}

	public override void OnNetworkSpawn()
	{
		Music.ResetAppliedState();
		if (NetworkManager.Singleton.IsServer && Music.TryContinue())
		{
			Session.Server_Continue(GlobalStateManager.MusicPlaybackState.Song.Id, Music.Position);
		}
		else
		{
			Music.ClearPlayback();
		}
		if (NetworkManager.Singleton.IsServer)
		{
			Session.Server_MeasureSongs();
			base.NetworkManager.NetworkTickSystem.Tick += OnNetworkTick;
		}
		base.OnNetworkSpawn();
	}

	protected override void OnNetworkPostSpawn()
	{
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
		Music.ResumeLocalPlaylist();
		if (base.NetworkManager != null && base.NetworkManager.NetworkTickSystem != null)
		{
			base.NetworkManager.NetworkTickSystem.Tick -= OnNetworkTick;
		}
		isAudioLevelSendDue = false;
		synchronizedAudioLevelSynchronizer.Clear();
		base.OnNetworkDespawn();
	}

	public override void OnDestroy()
	{
		slowMotionAudio?.Stop();
		Music?.Dispose();
		Library?.Dispose();
		eventListener.Dispose();
		base.OnDestroy();
	}

	private void ProcessInitialNetworkVariableValues()
	{
		OnMusicStateValueChanged(default(MusicState), MusicState.Value);
	}

	private void PollLibraryChanges()
	{
		if (Library.ConsumePendingChanges() && Library.Reload())
		{
			Music.PublishSongsLoaded();
			Session.Server_RefreshAfterLibraryChange();
			Music.RefreshAfterLibraryChange();
		}
	}

	public void Server_ForceSynchronizeClientId(ulong clientId)
	{
		if (IsMusicServer && !MusicState.Value.SongId.IsEmpty)
		{
			MusicState value = MusicState.Value;
			value.Position = Session.LivePosition;
			Server_SynchronizeMusicStateRpc(value, base.RpcTarget.Single(clientId, RpcTargetUse.Temp));
		}
	}

	private void Server_SendAudioLevelChanges()
	{
		if (!base.IsSpawned || !NetworkManager.Singleton.IsServer)
		{
			return;
		}
		IReadOnlyList<ulong> synchronizedClientIds = synchronizedAudioLevelSynchronizer.SynchronizedClientIds;
		synchronizedAudioLevelSynchronizer.Server_AdvanceSourceIndex();
		for (int i = 0; i < synchronizedClientIds.Count; i++)
		{
			ulong clientId = synchronizedClientIds[i];
			if (synchronizedAudioLevelSynchronizer.Server_TryTakePendingChanges(clientId, out var levelChanges))
			{
				Server_SynchronizeAudioLevelsRpc(levelChanges, base.RpcTarget.Single(clientId, RpcTargetUse.Temp));
			}
		}
	}

	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
	private void Server_SynchronizeAudioLevelsRpc(SynchronizedAudioLevelChanges levelChanges, RpcParams rpcParams)
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter bufferWriter = __beginSendRpc(136959510u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
			bufferWriter.WriteValueSafe(in levelChanges, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 136959510u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (synchronizedAudioLevelSynchronizer.Client_TryApply(levelChanges))
			{
				Client_AcknowledgeAudioLevelsRpc(levelChanges.Sequence);
			}
		}
	}

	[Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
	private void Client_AcknowledgeAudioLevelsRpc(ushort sequence, RpcParams rpcParams = default(RpcParams))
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
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter bufferWriter = __beginSendRpc(4146257154u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
			BytePacker.WriteValueBitPacked(bufferWriter, sequence);
			__endSendRpc(ref bufferWriter, 4146257154u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			synchronizedAudioLevelSynchronizer.Server_Acknowledge(rpcParams.Receive.SenderClientId, sequence);
		}
	}

	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
	private void Server_SynchronizeMusicStateRpc(MusicState musicState, RpcParams rpcParams)
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server
			};
			FastBufferWriter bufferWriter = __beginSendRpc(2547179172u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in musicState, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 2547179172u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			Music.Client_ApplyForcedMusicState(musicState);
		}
	}

	private void OnMusicStateValueChanged(MusicState oldMusicState, MusicState newMusicState)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			Music.Client_ApplyMusicState(newMusicState);
		}
		EventManager.Trigger(new MusicStateChanged(oldMusicState, newMusicState));
	}

	private void OnGlobalVolumeChanged(GlobalVolumeChanged eventParams)
	{
		Mixer.SetGlobalVolume(eventParams.NewValue);
	}

	private void OnAmbientVolumeChanged(AmbientVolumeChanged eventParams)
	{
		Mixer.SetAmbientVolume(eventParams.NewValue);
	}

	private void OnGameVolumeChanged(GameVolumeChanged eventParams)
	{
		Mixer.SetGameVolume(eventParams.NewValue);
	}

	private void OnVoiceVolumeChanged(VoiceVolumeChanged eventParams)
	{
		Mixer.SetVoiceVolume(eventParams.NewValue);
	}

	private void OnUIVolumeChanged(UIVolumeChanged eventParams)
	{
		Mixer.SetUIVolume(eventParams.NewValue);
	}

	private void OnMusicVolumeChanged(MusicVolumeChanged eventParams)
	{
		Mixer.SetMusicVolume(eventParams.NewValue);
	}

	private void OnLevelSpawned(LevelSpawned message)
	{
		Music.AttachSpeakers(message.Level.MusicSpeakers);
	}

	private void OnLevelDespawned(LevelDespawned message)
	{
		Music.DetachSpeakers();
	}

	private void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
	{
		ulong clientId = message.ClientId;
		if (clientId != 0L)
		{
			Server_ForceSynchronizeClientId(clientId);
			synchronizedAudioLevelSynchronizer.Server_AddClient(clientId);
		}
	}

	private void OnClientDisconnectedFromServer(ClientDisconnectedFromServer message)
	{
		synchronizedAudioLevelSynchronizer.Server_RemoveClient(message.ClientId);
	}

	private void OnSynchronizedAudioDespawned(SynchronizedAudioDespawned message)
	{
		if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
		{
			synchronizedAudioLevelSynchronizer.Server_Forget(message.SynchronizedAudio);
		}
	}

	private void OnNetworkTick()
	{
		isAudioLevelSendDue = true;
	}

	private void OnMusicSkipRequested(MusicSkipRequested message)
	{
		Music.Next();
	}

	private void OnSlowMotionStarted(SlowMotionStarted message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			slowMotionAudio.Start(message.SlowMotion);
		}
	}

	private void OnSlowMotionStopped(SlowMotionStopped message)
	{
		slowMotionAudio.Stop();
	}

	protected override void __initializeVariables()
	{
		if (MusicState == null)
		{
			throw new Exception("AudioManager.MusicState cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		MusicState.Initialize(this);
		__nameNetworkVariable(MusicState, "MusicState");
		NetworkVariableFields.Add(MusicState);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(136959510u, __rpc_handler_136959510, "Server_SynchronizeAudioLevelsRpc", RpcInvokePermission.Server);
		__registerRpc(4146257154u, __rpc_handler_4146257154, "Client_AcknowledgeAudioLevelsRpc", RpcInvokePermission.Everyone);
		__registerRpc(2547179172u, __rpc_handler_2547179172, "Server_SynchronizeMusicStateRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_136959510(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out SynchronizedAudioLevelChanges value, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((AudioManager)target).Server_SynchronizeAudioLevelsRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_4146257154(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out ushort value);
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((AudioManager)target).Client_AcknowledgeAudioLevelsRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_2547179172(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out MusicState value, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((AudioManager)target).Server_SynchronizeMusicStateRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "AudioManager";
	}
}
