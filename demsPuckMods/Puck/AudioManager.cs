using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000057 RID: 87
public class AudioManager : NetworkBehaviourSingleton<AudioManager>
{
	// Token: 0x1700006A RID: 106
	// (get) Token: 0x06000276 RID: 630 RVA: 0x00007823 File Offset: 0x00005A23
	public bool IsServerDriven
	{
		get
		{
			return base.IsSpawned;
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000277 RID: 631 RVA: 0x0000782B File Offset: 0x00005A2B
	public bool IsMusicServer
	{
		get
		{
			return base.IsSpawned && NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
		}
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00007850 File Offset: 0x00005A50
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<GlobalVolumeChanged>(new Action<GlobalVolumeChanged>(this.OnGlobalVolumeChanged));
		this.eventListener.Subscribe<AmbientVolumeChanged>(new Action<AmbientVolumeChanged>(this.OnAmbientVolumeChanged));
		this.eventListener.Subscribe<GameVolumeChanged>(new Action<GameVolumeChanged>(this.OnGameVolumeChanged));
		this.eventListener.Subscribe<VoiceVolumeChanged>(new Action<VoiceVolumeChanged>(this.OnVoiceVolumeChanged));
		this.eventListener.Subscribe<UIVolumeChanged>(new Action<UIVolumeChanged>(this.OnUIVolumeChanged));
		this.eventListener.Subscribe<MusicVolumeChanged>(new Action<MusicVolumeChanged>(this.OnMusicVolumeChanged));
		this.eventListener.Subscribe<LevelSpawned>(new Action<LevelSpawned>(this.OnLevelSpawned));
		this.eventListener.Subscribe<LevelDespawned>(new Action<LevelDespawned>(this.OnLevelDespawned));
		this.eventListener.Subscribe<ClientSceneSynchronizeComplete>(new Action<ClientSceneSynchronizeComplete>(this.OnClientSceneSynchronizeComplete));
		this.eventListener.Subscribe<MusicSkipRequested>(new Action<MusicSkipRequested>(this.OnMusicSkipRequested));
		this.eventListener.Subscribe<SlowMotionStarted>(new Action<SlowMotionStarted>(this.OnSlowMotionStarted));
		this.eventListener.Subscribe<SlowMotionStopped>(new Action<SlowMotionStopped>(this.OnSlowMotionStopped));
		this.Library = new SongLibrary();
		this.Mixer = new MixerVolumes(this.mixer);
		this.Music = new MusicPlayback(this, this.Library, this.fadeInDuration, this.fadeOutDuration);
		this.Session = new MusicSession(this, this.Library);
		this.slowMotionAudio = new SlowMotionAudio(this.Mixer);
		NetworkVariable<MusicState> musicState = this.MusicState;
		musicState.OnValueChanged = (NetworkVariable<MusicState>.OnValueChangedDelegate)Delegate.Combine(musicState.OnValueChanged, new NetworkVariable<MusicState>.OnValueChangedDelegate(this.OnMusicStateValueChanged));
	}

	// Token: 0x06000279 RID: 633 RVA: 0x000079FC File Offset: 0x00005BFC
	private void Start()
	{
		this.Mixer.SetGlobalVolume(SettingsManager.GlobalVolume);
		this.Mixer.SetAmbientVolume(SettingsManager.AmbientVolume);
		this.Mixer.SetGameVolume(SettingsManager.GameVolume);
		this.Mixer.SetVoiceVolume(SettingsManager.VoiceVolume);
		this.Mixer.SetUIVolume(SettingsManager.UIVolume);
		this.Mixer.SetMusicVolume(SettingsManager.MusicVolume);
		this.Music.PublishSongsLoaded();
		this.Music.SelectNextSong();
	}

	// Token: 0x0600027A RID: 634 RVA: 0x00007A80 File Offset: 0x00005C80
	private void Update()
	{
		this.PollLibraryChanges();
		if (this.IsMusicServer)
		{
			this.Session.Server_AdvancePosition();
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		this.Music.ApplyFade();
		if (!this.Music.HasSongEnded())
		{
			return;
		}
		if (!this.IsServerDriven)
		{
			this.Music.SelectNextSong();
			return;
		}
		if (this.IsMusicServer)
		{
			this.Session.Server_PlayNextTrack();
			return;
		}
		this.Music.ClearPlayback();
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00007AFC File Offset: 0x00005CFC
	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		this.MusicState.Reset(default(MusicState));
		base.OnNetworkPreSpawn(ref networkManager);
	}

	// Token: 0x0600027C RID: 636 RVA: 0x00007B24 File Offset: 0x00005D24
	public override void OnNetworkSpawn()
	{
		this.Music.ResetAppliedState();
		if (NetworkManager.Singleton.IsServer)
		{
			this.Session.Server_MeasureTrackLengths();
		}
		base.OnNetworkSpawn();
	}

	// Token: 0x0600027D RID: 637 RVA: 0x00007B4E File Offset: 0x00005D4E
	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00007B74 File Offset: 0x00005D74
	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00007B8E File Offset: 0x00005D8E
	public override void OnNetworkDespawn()
	{
		this.Music.ResumeLocalPlaylist();
		base.OnNetworkDespawn();
	}

	// Token: 0x06000280 RID: 640 RVA: 0x00007BA1 File Offset: 0x00005DA1
	public override void OnDestroy()
	{
		SlowMotionAudio slowMotionAudio = this.slowMotionAudio;
		if (slowMotionAudio != null)
		{
			slowMotionAudio.Stop();
		}
		SongLibrary library = this.Library;
		if (library != null)
		{
			library.Dispose();
		}
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00007BD8 File Offset: 0x00005DD8
	private void ProcessInitialNetworkVariableValues()
	{
		this.OnMusicStateValueChanged(default(MusicState), this.MusicState.Value);
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00007BFF File Offset: 0x00005DFF
	private void PollLibraryChanges()
	{
		if (!this.Library.ConsumePendingChanges())
		{
			return;
		}
		if (!this.Library.Reload())
		{
			return;
		}
		this.Music.PublishSongsLoaded();
		this.Session.Server_RefreshAfterLibraryChange();
		this.Music.RefreshAfterLibraryChange();
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00007C40 File Offset: 0x00005E40
	public void Server_ForceSynchronizeClientId(ulong clientId)
	{
		if (!this.IsMusicServer)
		{
			return;
		}
		if (this.MusicState.Value.TrackId.IsEmpty)
		{
			return;
		}
		MusicState value = this.MusicState.Value;
		value.Position = this.Session.LivePosition;
		this.Server_SynchronizeMusicStateRpc(value, base.RpcTarget.Single(clientId, RpcTargetUse.Temp));
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00007CA8 File Offset: 0x00005EA8
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
	private void Server_SynchronizeMusicStateRpc(MusicState musicState, RpcParams rpcParams)
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2547179172U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<MusicState>(musicState, default(FastBufferWriter.ForNetworkSerializable));
			base.__endSendRpc(ref fastBufferWriter, 2547179172U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.Music.Client_ApplyForcedMusicState(musicState);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00007D99 File Offset: 0x00005F99
	private void OnMusicStateValueChanged(MusicState oldMusicState, MusicState newMusicState)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			this.Music.Client_ApplyMusicState(newMusicState);
		}
		EventManager.Trigger<MusicStateChanged>(new MusicStateChanged(oldMusicState, newMusicState));
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00007DBA File Offset: 0x00005FBA
	private void OnGlobalVolumeChanged(GlobalVolumeChanged eventParams)
	{
		this.Mixer.SetGlobalVolume(eventParams.NewValue);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00007DCE File Offset: 0x00005FCE
	private void OnAmbientVolumeChanged(AmbientVolumeChanged eventParams)
	{
		this.Mixer.SetAmbientVolume(eventParams.NewValue);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00007DE2 File Offset: 0x00005FE2
	private void OnGameVolumeChanged(GameVolumeChanged eventParams)
	{
		this.Mixer.SetGameVolume(eventParams.NewValue);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00007DF6 File Offset: 0x00005FF6
	private void OnVoiceVolumeChanged(VoiceVolumeChanged eventParams)
	{
		this.Mixer.SetVoiceVolume(eventParams.NewValue);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x00007E0A File Offset: 0x0000600A
	private void OnUIVolumeChanged(UIVolumeChanged eventParams)
	{
		this.Mixer.SetUIVolume(eventParams.NewValue);
	}

	// Token: 0x0600028B RID: 651 RVA: 0x00007E1E File Offset: 0x0000601E
	private void OnMusicVolumeChanged(MusicVolumeChanged eventParams)
	{
		this.Mixer.SetMusicVolume(eventParams.NewValue);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00007E32 File Offset: 0x00006032
	private void OnLevelSpawned(LevelSpawned message)
	{
		this.Music.AttachSpeakers(message.Level.MusicSpeakers);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00007E4B File Offset: 0x0000604B
	private void OnLevelDespawned(LevelDespawned message)
	{
		this.Music.DetachSpeakers();
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00007E58 File Offset: 0x00006058
	private void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
	{
		ulong clientId = message.ClientId;
		if (clientId == 0UL)
		{
			return;
		}
		this.Server_ForceSynchronizeClientId(clientId);
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00007E78 File Offset: 0x00006078
	private void OnMusicSkipRequested(MusicSkipRequested message)
	{
		this.Music.Next();
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00007E85 File Offset: 0x00006085
	private void OnSlowMotionStarted(SlowMotionStarted message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		this.slowMotionAudio.Start(message);
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00007E9B File Offset: 0x0000609B
	private void OnSlowMotionStopped(SlowMotionStopped message)
	{
		this.slowMotionAudio.Stop();
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00007EF4 File Offset: 0x000060F4
	protected override void __initializeVariables()
	{
		bool flag = this.MusicState == null;
		if (flag)
		{
			throw new Exception("AudioManager.MusicState cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.MusicState.Initialize(this);
		base.__nameNetworkVariable(this.MusicState, "MusicState");
		this.NetworkVariableFields.Add(this.MusicState);
		base.__initializeVariables();
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00007F57 File Offset: 0x00006157
	protected override void __initializeRpcs()
	{
		base.__registerRpc(2547179172U, new NetworkBehaviour.RpcReceiveHandler(AudioManager.__rpc_handler_2547179172), "Server_SynchronizeMusicStateRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00007F84 File Offset: 0x00006184
	private static void __rpc_handler_2547179172(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		MusicState musicState;
		reader.ReadValueSafe<MusicState>(out musicState, default(FastBufferWriter.ForNetworkSerializable));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((AudioManager)target).Server_SynchronizeMusicStateRpc(musicState, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00008002 File Offset: 0x00006202
	protected internal override string __getTypeName()
	{
		return "AudioManager";
	}

	// Token: 0x0400013E RID: 318
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x0400013F RID: 319
	[Header("References")]
	[SerializeField]
	private AudioMixer mixer;

	// Token: 0x04000140 RID: 320
	[Header("Settings")]
	[SerializeField]
	[Range(0f, 10f)]
	private float fadeInDuration = 1f;

	// Token: 0x04000141 RID: 321
	[SerializeField]
	[Range(0f, 10f)]
	private float fadeOutDuration = 1f;

	// Token: 0x04000142 RID: 322
	public readonly NetworkVariable<MusicState> MusicState = new NetworkVariable<MusicState>(default(MusicState), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000143 RID: 323
	[NonSerialized]
	public SongLibrary Library;

	// Token: 0x04000144 RID: 324
	[NonSerialized]
	public MixerVolumes Mixer;

	// Token: 0x04000145 RID: 325
	[NonSerialized]
	public MusicPlayback Music;

	// Token: 0x04000146 RID: 326
	[NonSerialized]
	public MusicSession Session;

	// Token: 0x04000147 RID: 327
	private SlowMotionAudio slowMotionAudio;
}
