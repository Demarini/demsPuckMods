using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using Unity.Netcode;
using UnityEngine;

// Token: 0x0200006D RID: 109
[RequireComponent(typeof(AudioSource))]
public class SynchronizedAudio : NetworkBehaviour
{
	// Token: 0x06000378 RID: 888 RVA: 0x0000AF80 File Offset: 0x00009180
	private void Awake()
	{
		this.audioSource = base.GetComponent<AudioSource>();
		this.initialVolume = this.audioSource.volume;
		this.initialPitch = this.audioSource.pitch;
		this.volumeGetter = (() => this.audioSource.volume);
		this.volumeSetter = delegate(float value)
		{
			this.audioSource.volume = value;
		};
		this.pitchGetter = (() => this.audioSource.pitch);
		this.pitchSetter = delegate(float value)
		{
			this.audioSource.pitch = value;
		};
		this.volumeLevel.Reset(new AudioLevel(this.initialVolume));
		this.pitchLevel.Reset(new AudioLevel(this.initialPitch));
		NetworkVariable<AudioLevel> networkVariable = this.volumeLevel;
		networkVariable.OnValueChanged = (NetworkVariable<AudioLevel>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<AudioLevel>.OnValueChangedDelegate(this.OnVolumeLevelValueChanged));
		NetworkVariable<AudioLevel> networkVariable2 = this.pitchLevel;
		networkVariable2.OnValueChanged = (NetworkVariable<AudioLevel>.OnValueChangedDelegate)Delegate.Combine(networkVariable2.OnValueChanged, new NetworkVariable<AudioLevel>.OnValueChangedDelegate(this.OnPitchLevelValueChanged));
	}

	// Token: 0x06000379 RID: 889 RVA: 0x0000B07D File Offset: 0x0000927D
	public override void OnNetworkSpawn()
	{
		this.eventListener.Subscribe<ClientSceneSynchronizeComplete>(new Action<ClientSceneSynchronizeComplete>(this.OnClientSceneSynchronizeComplete));
		base.OnNetworkSpawn();
	}

	// Token: 0x0600037A RID: 890 RVA: 0x0000B09C File Offset: 0x0000929C
	protected override void OnNetworkPostSpawn()
	{
		this.ProcessInitialNetworkVariableValues();
		base.OnNetworkPostSpawn();
	}

	// Token: 0x0600037B RID: 891 RVA: 0x0000B0AC File Offset: 0x000092AC
	public override void OnNetworkDespawn()
	{
		if (this.stopOnDespawn && this.audioSource != null)
		{
			this.audioSource.Stop();
			if (this.audioSourceSequence != null)
			{
				this.audioSourceSequence.Kill(false);
			}
		}
		Tween tween = this.volumeTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		Tween tween2 = this.pitchTween;
		if (tween2 != null)
		{
			tween2.Kill(false);
		}
		this.eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	// Token: 0x0600037C RID: 892 RVA: 0x0000B123 File Offset: 0x00009323
	public override void OnDestroy()
	{
		this.DOKill(false);
		base.OnDestroy();
	}

	// Token: 0x0600037D RID: 893 RVA: 0x0000B133 File Offset: 0x00009333
	private void ProcessInitialNetworkVariableValues()
	{
		this.audioSource.volume = this.volumeLevel.Value.Value;
		this.audioSource.pitch = this.pitchLevel.Value.Value;
	}

	// Token: 0x0600037E RID: 894 RVA: 0x0000B16C File Offset: 0x0000936C
	private void Update()
	{
		if (!base.IsSpawned)
		{
			return;
		}
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (this.isPlaying && !this.audioSource.isPlaying)
		{
			this.isPlaying = false;
		}
		if (this.isPlaying)
		{
			this.time += Time.deltaTime;
		}
	}

	// Token: 0x0600037F RID: 895 RVA: 0x0000B1C5 File Offset: 0x000093C5
	private void OnVolumeLevelValueChanged(AudioLevel oldLevel, AudioLevel newLevel)
	{
		this.volumeTween = this.ChangeLevel(this.volumeTween, newLevel, this.volumeGetter, this.volumeSetter);
	}

	// Token: 0x06000380 RID: 896 RVA: 0x0000B1E6 File Offset: 0x000093E6
	private void OnPitchLevelValueChanged(AudioLevel oldLevel, AudioLevel newLevel)
	{
		this.pitchTween = this.ChangeLevel(this.pitchTween, newLevel, this.pitchGetter, this.pitchSetter);
	}

	// Token: 0x06000381 RID: 897 RVA: 0x0000B208 File Offset: 0x00009408
	private Tween ChangeLevel(Tween runningTween, AudioLevel level, DOGetter<float> getter, DOSetter<float> setter)
	{
		if (runningTween != null)
		{
			runningTween.Kill(false);
		}
		if (level.Fade.IsInstant)
		{
			setter(level.Value);
			return null;
		}
		if (level.HasFrom)
		{
			setter(level.From);
		}
		return level.Fade.To(getter, setter, level.Value).SetLink(base.gameObject);
	}

	// Token: 0x06000382 RID: 898 RVA: 0x0000B271 File Offset: 0x00009471
	public void Server_SetVolume(float volume)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.volumeLevel.Value = new AudioLevel(volume);
	}

	// Token: 0x06000383 RID: 899 RVA: 0x0000B294 File Offset: 0x00009494
	public void Server_FadeVolume(float volume, AudioFade fade)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		NetworkVariable<AudioLevel> networkVariable = this.volumeLevel;
		byte sequence = this.volumeSequence + 1;
		this.volumeSequence = sequence;
		networkVariable.Value = new AudioLevel(volume, fade, sequence);
	}

	// Token: 0x06000384 RID: 900 RVA: 0x0000B2D4 File Offset: 0x000094D4
	public void Server_FadeVolume(float fromVolume, float volume, AudioFade fade)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		NetworkVariable<AudioLevel> networkVariable = this.volumeLevel;
		byte sequence = this.volumeSequence + 1;
		this.volumeSequence = sequence;
		networkVariable.Value = new AudioLevel(fromVolume, volume, fade, sequence);
	}

	// Token: 0x06000385 RID: 901 RVA: 0x0000B313 File Offset: 0x00009513
	public void Server_SetPitch(float pitch)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.pitchLevel.Value = new AudioLevel(pitch);
	}

	// Token: 0x06000386 RID: 902 RVA: 0x0000B334 File Offset: 0x00009534
	public void Server_FadePitch(float pitch, AudioFade fade)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		NetworkVariable<AudioLevel> networkVariable = this.pitchLevel;
		byte sequence = this.pitchSequence + 1;
		this.pitchSequence = sequence;
		networkVariable.Value = new AudioLevel(pitch, fade, sequence);
	}

	// Token: 0x06000387 RID: 903 RVA: 0x0000B374 File Offset: 0x00009574
	public void Server_FadePitch(float fromPitch, float pitch, AudioFade fade)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		NetworkVariable<AudioLevel> networkVariable = this.pitchLevel;
		byte sequence = this.pitchSequence + 1;
		this.pitchSequence = sequence;
		networkVariable.Value = new AudioLevel(fromPitch, pitch, fade, sequence);
	}

	// Token: 0x06000388 RID: 904 RVA: 0x0000B3B4 File Offset: 0x000095B4
	public void Server_Play(float volume = -1f, float pitch = -1f, bool isOneShot = false, int clipIndex = -1, float time = 0f, bool randomClip = false, bool randomTime = false, AudioFade fadeIn = default(AudioFade), AudioFade fadeOut = default(AudioFade), float duration = -1f, float volumeVariation = 0f, float pitchVariation = 0f)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		volume = ((volume == -1f) ? this.initialVolume : volume);
		pitch = ((pitch == -1f) ? this.initialPitch : pitch);
		volume = Mathf.Clamp01(volume * (1f + Random.Range(-volumeVariation, volumeVariation)));
		pitch *= 1f + Random.Range(-pitchVariation, pitchVariation);
		if (randomClip && this.audioClips.Count > 0)
		{
			clipIndex = Random.Range(0, this.audioClips.Count);
		}
		float num = (clipIndex == -1) ? this.audioSource.clip.length : this.audioClips[clipIndex].length;
		if (randomTime)
		{
			time = Random.Range(0f, Mathf.Max(num - duration - fadeIn.Seconds - fadeOut.Seconds, 0f));
		}
		this.duration = ((duration == -1f) ? num : duration);
		if (!isOneShot)
		{
			this.volumeLevel.Value = new AudioLevel(volume);
			this.pitchLevel.Value = new AudioLevel(pitch);
			this.clipIndex = clipIndex;
			this.time = time;
			this.fadeOut = fadeOut;
			this.isPlaying = true;
		}
		this.Server_PlayRpc(volume, pitch, isOneShot, clipIndex, time, fadeIn, fadeOut, duration, base.RpcTarget.Everyone);
	}

	// Token: 0x06000389 RID: 905 RVA: 0x0000B51C File Offset: 0x0000971C
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_PlayRpc(float volume, float pitch, bool isOneShot, int clipIndex, float time, AudioFade fadeIn, AudioFade fadeOut, float duration, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3438456746U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			writer.WriteValueSafe<float>(volume, default(FastBufferWriter.ForPrimitives));
			writer.WriteValueSafe<float>(pitch, default(FastBufferWriter.ForPrimitives));
			writer.WriteValueSafe<bool>(isOneShot, default(FastBufferWriter.ForPrimitives));
			BytePacker.WriteValueBitPacked(writer, clipIndex);
			writer.WriteValueSafe<float>(time, default(FastBufferWriter.ForPrimitives));
			writer.WriteValueSafe<AudioFade>(fadeIn, default(FastBufferWriter.ForNetworkSerializable));
			writer.WriteValueSafe<AudioFade>(fadeOut, default(FastBufferWriter.ForNetworkSerializable));
			writer.WriteValueSafe<float>(duration, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref writer, 3438456746U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.audioSource.volume = volume;
		this.audioSource.pitch = pitch;
		if (clipIndex != -1 && this.audioClips.Count > 0)
		{
			this.audioSource.clip = this.audioClips[clipIndex];
		}
		if (isOneShot)
		{
			this.audioSource.PlayOneShot(this.audioSource.clip);
			return;
		}
		this.audioSourceSequence = DOTween.Sequence(this);
		if (!fadeIn.IsInstant)
		{
			this.audioSource.volume = 0f;
			this.audioSourceSequence.Append(fadeIn.To(this.volumeGetter, this.volumeSetter, volume));
		}
		this.audioSourceSequence.AppendInterval(duration - fadeIn.Seconds - fadeOut.Seconds - time);
		if (!fadeOut.IsInstant)
		{
			this.audioSourceSequence.Append(fadeOut.To(this.volumeGetter, this.volumeSetter, 0f).OnComplete(delegate
			{
				this.audioSource.Stop();
			}));
		}
		this.audioSource.Play();
		this.audioSource.time = time;
	}

	// Token: 0x0600038A RID: 906 RVA: 0x0000B7D8 File Offset: 0x000099D8
	public void Server_ForceSynchronizeClientId(ulong clientId)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.isPlaying)
		{
			return;
		}
		this.Server_PlayRpc(this.volumeLevel.Value.Value, this.pitchLevel.Value.Value, false, this.clipIndex, this.time, default(AudioFade), this.fadeOut, this.duration, base.RpcTarget.Single(clientId, RpcTargetUse.Temp));
	}

	// Token: 0x0600038B RID: 907 RVA: 0x0000B858 File Offset: 0x00009A58
	private void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
	{
		ulong clientId = message.ClientId;
		if (clientId == 0UL)
		{
			return;
		}
		this.Server_ForceSynchronizeClientId(clientId);
	}

	// Token: 0x06000392 RID: 914 RVA: 0x0000B918 File Offset: 0x00009B18
	protected override void __initializeVariables()
	{
		bool flag = this.volumeLevel == null;
		if (flag)
		{
			throw new Exception("SynchronizedAudio.volumeLevel cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.volumeLevel.Initialize(this);
		base.__nameNetworkVariable(this.volumeLevel, "volumeLevel");
		this.NetworkVariableFields.Add(this.volumeLevel);
		flag = (this.pitchLevel == null);
		if (flag)
		{
			throw new Exception("SynchronizedAudio.pitchLevel cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.pitchLevel.Initialize(this);
		base.__nameNetworkVariable(this.pitchLevel, "pitchLevel");
		this.NetworkVariableFields.Add(this.pitchLevel);
		base.__initializeVariables();
	}

	// Token: 0x06000393 RID: 915 RVA: 0x0000B9C8 File Offset: 0x00009BC8
	protected override void __initializeRpcs()
	{
		base.__registerRpc(3438456746U, new NetworkBehaviour.RpcReceiveHandler(SynchronizedAudio.__rpc_handler_3438456746), "Server_PlayRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	// Token: 0x06000394 RID: 916 RVA: 0x0000B9F4 File Offset: 0x00009BF4
	private static void __rpc_handler_3438456746(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		float volume;
		reader.ReadValueSafe<float>(out volume, default(FastBufferWriter.ForPrimitives));
		float pitch;
		reader.ReadValueSafe<float>(out pitch, default(FastBufferWriter.ForPrimitives));
		bool isOneShot;
		reader.ReadValueSafe<bool>(out isOneShot, default(FastBufferWriter.ForPrimitives));
		int num;
		ByteUnpacker.ReadValueBitPacked(reader, out num);
		float num2;
		reader.ReadValueSafe<float>(out num2, default(FastBufferWriter.ForPrimitives));
		AudioFade fadeIn;
		reader.ReadValueSafe<AudioFade>(out fadeIn, default(FastBufferWriter.ForNetworkSerializable));
		AudioFade audioFade;
		reader.ReadValueSafe<AudioFade>(out audioFade, default(FastBufferWriter.ForNetworkSerializable));
		float num3;
		reader.ReadValueSafe<float>(out num3, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((SynchronizedAudio)target).Server_PlayRpc(volume, pitch, isOneShot, num, num2, fadeIn, audioFade, num3, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06000395 RID: 917 RVA: 0x0000BB3D File Offset: 0x00009D3D
	protected internal override string __getTypeName()
	{
		return "SynchronizedAudio";
	}

	// Token: 0x040001B5 RID: 437
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040001B6 RID: 438
	[Header("Settings")]
	[SerializeField]
	private bool stopOnDespawn = true;

	// Token: 0x040001B7 RID: 439
	[Header("References")]
	[SerializeField]
	private List<AudioClip> audioClips = new List<AudioClip>();

	// Token: 0x040001B8 RID: 440
	private readonly NetworkVariable<AudioLevel> volumeLevel = new NetworkVariable<AudioLevel>(default(AudioLevel), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x040001B9 RID: 441
	private readonly NetworkVariable<AudioLevel> pitchLevel = new NetworkVariable<AudioLevel>(default(AudioLevel), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x040001BA RID: 442
	private AudioSource audioSource;

	// Token: 0x040001BB RID: 443
	private int clipIndex;

	// Token: 0x040001BC RID: 444
	private float time;

	// Token: 0x040001BD RID: 445
	private AudioFade fadeOut;

	// Token: 0x040001BE RID: 446
	private float duration;

	// Token: 0x040001BF RID: 447
	private bool isPlaying;

	// Token: 0x040001C0 RID: 448
	private float initialVolume;

	// Token: 0x040001C1 RID: 449
	private float initialPitch;

	// Token: 0x040001C2 RID: 450
	private byte volumeSequence;

	// Token: 0x040001C3 RID: 451
	private byte pitchSequence;

	// Token: 0x040001C4 RID: 452
	private Sequence audioSourceSequence;

	// Token: 0x040001C5 RID: 453
	private Tween volumeTween;

	// Token: 0x040001C6 RID: 454
	private Tween pitchTween;

	// Token: 0x040001C7 RID: 455
	private DOGetter<float> volumeGetter;

	// Token: 0x040001C8 RID: 456
	private DOSetter<float> volumeSetter;

	// Token: 0x040001C9 RID: 457
	private DOGetter<float> pitchGetter;

	// Token: 0x040001CA RID: 458
	private DOSetter<float> pitchSetter;
}
