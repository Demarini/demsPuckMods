using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SynchronizedAudio : NetworkBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	private bool stopOnDespawn = true;

	[Header("References")]
	[SerializeField]
	private List<AudioClip> audioClips = new List<AudioClip>();

	private AudioLevel volumeLevel;

	private AudioLevel pitchLevel;

	private uint appliedVolumeSequence;

	private uint appliedPitchSequence;

	private bool hasAppliedVolumeSequence;

	private bool hasAppliedPitchSequence;

	private AudioSource audioSource;

	private int clipIndex;

	private float time;

	private AudioFade fadeOut;

	private float duration;

	private bool isPlaying;

	private float initialVolume;

	private float initialPitch;

	private byte volumeSequence;

	private byte pitchSequence;

	private Sequence audioSourceSequence;

	private Tween volumeTween;

	private Tween pitchTween;

	private DOGetter<float> volumeGetter;

	private DOSetter<float> volumeSetter;

	private DOGetter<float> pitchGetter;

	private DOSetter<float> pitchSetter;

	private void Awake()
	{
		audioSource = GetComponent<AudioSource>();
		initialVolume = audioSource.volume;
		initialPitch = audioSource.pitch;
		volumeGetter = () => audioSource.volume;
		volumeSetter = delegate(float value)
		{
			audioSource.volume = value;
		};
		pitchGetter = () => audioSource.pitch;
		pitchSetter = delegate(float value)
		{
			audioSource.pitch = value;
		};
		volumeLevel = new AudioLevel(initialVolume);
		pitchLevel = new AudioLevel(initialPitch);
	}

	public override void OnNetworkSpawn()
	{
		eventListener.Subscribe<ClientSceneSynchronizeComplete>(OnClientSceneSynchronizeComplete);
		base.OnNetworkSpawn();
	}

	protected override void OnSynchronize<T>(ref BufferSerializer<T> serializer)
	{
		serializer.SerializeValue(ref volumeLevel, default(FastBufferWriter.ForNetworkSerializable));
		serializer.SerializeValue(ref pitchLevel, default(FastBufferWriter.ForNetworkSerializable));
		base.OnSynchronize(ref serializer);
	}

	protected override void OnNetworkPostSpawn()
	{
		hasAppliedVolumeSequence = false;
		hasAppliedPitchSequence = false;
		SynchronizedAudioRegistry.Add(this);
		ProcessInitialLevels();
		EventManager.Trigger(new SynchronizedAudioSpawned(this));
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		SynchronizedAudioRegistry.Remove(this);
		EventManager.Trigger(new SynchronizedAudioDespawned(this));
		if (stopOnDespawn && audioSource != null)
		{
			audioSource.Stop();
			if (audioSourceSequence != null)
			{
				audioSourceSequence.Kill();
			}
		}
		volumeTween?.Kill();
		pitchTween?.Kill();
		eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	public override void OnDestroy()
	{
		this.DOKill();
		base.OnDestroy();
	}

	private void ProcessInitialLevels()
	{
		audioSource.volume = volumeLevel.Value;
		audioSource.pitch = pitchLevel.Value;
	}

	private void Update()
	{
		if (base.IsSpawned && NetworkManager.Singleton.IsServer)
		{
			if (isPlaying && !audioSource.isPlaying)
			{
				isPlaying = false;
			}
			if (isPlaying)
			{
				time += Time.deltaTime;
			}
		}
	}

	private void SetVolumeLevel(AudioLevel level)
	{
		if (!level.Equals(volumeLevel))
		{
			volumeLevel = level;
			volumeTween = ChangeLevel(volumeTween, level, volumeGetter, volumeSetter);
		}
	}

	private void SetPitchLevel(AudioLevel level)
	{
		if (!level.Equals(pitchLevel))
		{
			pitchLevel = level;
			pitchTween = ChangeLevel(pitchTween, level, pitchGetter, pitchSetter);
		}
	}

	private Tween ChangeLevel(Tween runningTween, AudioLevel level, DOGetter<float> getter, DOSetter<float> setter)
	{
		runningTween?.Kill();
		if (level.IsInstant)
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

	public void Server_SetVolume(float volume)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			SetVolumeLevel(new AudioLevel(volume));
		}
	}

	public void Server_FadeVolume(float volume, AudioFade fade)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			SetVolumeLevel(new AudioLevel(volume, fade, ++volumeSequence));
		}
	}

	public void Server_FadeVolume(float fromVolume, float volume, AudioFade fade)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			SetVolumeLevel(new AudioLevel(fromVolume, volume, fade, ++volumeSequence));
		}
	}

	public void Server_SetPitch(float pitch)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			SetPitchLevel(new AudioLevel(pitch));
		}
	}

	public void Server_FadePitch(float pitch, AudioFade fade)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			SetPitchLevel(new AudioLevel(pitch, fade, ++pitchSequence));
		}
	}

	public void Server_FadePitch(float fromPitch, float pitch, AudioFade fade)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			SetPitchLevel(new AudioLevel(fromPitch, pitch, fade, ++pitchSequence));
		}
	}

	public void Server_Play(float volume = -1f, float pitch = -1f, bool isOneShot = false, int clipIndex = -1, float time = 0f, bool randomClip = false, bool randomTime = false, AudioFade fadeIn = default(AudioFade), AudioFade fadeOut = default(AudioFade), float duration = -1f, float volumeVariation = 0f, float pitchVariation = 0f)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			volume = ((volume == -1f) ? initialVolume : volume);
			pitch = ((pitch == -1f) ? initialPitch : pitch);
			volume = Mathf.Clamp01(volume * (1f + Random.Range(0f - volumeVariation, volumeVariation)));
			pitch *= 1f + Random.Range(0f - pitchVariation, pitchVariation);
			if (randomClip && audioClips.Count > 0)
			{
				clipIndex = Random.Range(0, audioClips.Count);
			}
			float num = ((clipIndex == -1) ? audioSource.clip.length : audioClips[clipIndex].length);
			if (randomTime)
			{
				time = Random.Range(0f, Mathf.Max(num - duration - fadeIn.Seconds - fadeOut.Seconds, 0f));
			}
			this.duration = ((duration == -1f) ? num : duration);
			if (!isOneShot)
			{
				SetVolumeLevel(new AudioLevel(volume));
				SetPitchLevel(new AudioLevel(pitch));
				this.clipIndex = clipIndex;
				this.time = time;
				this.fadeOut = fadeOut;
				isPlaying = true;
			}
			Server_PlayRpc(volume, pitch, isOneShot, clipIndex, time, fadeIn, fadeOut, duration, base.RpcTarget.Everyone);
		}
	}

	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_PlayRpc(float volume, float pitch, bool isOneShot, int clipIndex, float time, AudioFade fadeIn, AudioFade fadeOut, float duration, RpcParams rpcParams = default(RpcParams))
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
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(3438456746u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in volume, default(FastBufferWriter.ForPrimitives));
			bufferWriter.WriteValueSafe(in pitch, default(FastBufferWriter.ForPrimitives));
			bufferWriter.WriteValueSafe(in isOneShot, default(FastBufferWriter.ForPrimitives));
			BytePacker.WriteValueBitPacked(bufferWriter, clipIndex);
			bufferWriter.WriteValueSafe(in time, default(FastBufferWriter.ForPrimitives));
			bufferWriter.WriteValueSafe(in fadeIn, default(FastBufferWriter.ForNetworkSerializable));
			bufferWriter.WriteValueSafe(in fadeOut, default(FastBufferWriter.ForNetworkSerializable));
			bufferWriter.WriteValueSafe(in duration, default(FastBufferWriter.ForPrimitives));
			__endSendRpc(ref bufferWriter, 3438456746u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			return;
		}
		__rpc_exec_stage = __RpcExecStage.Send;
		audioSource.volume = volume;
		audioSource.pitch = pitch;
		if (clipIndex != -1 && audioClips.Count > 0)
		{
			audioSource.clip = audioClips[clipIndex];
		}
		if (isOneShot)
		{
			audioSource.PlayOneShot(audioSource.clip);
			return;
		}
		audioSourceSequence = DOTween.Sequence(this);
		if (!fadeIn.IsInstant)
		{
			audioSource.volume = 0f;
			audioSourceSequence.Append(fadeIn.To(volumeGetter, volumeSetter, volume));
		}
		audioSourceSequence.AppendInterval(duration - fadeIn.Seconds - fadeOut.Seconds - time);
		if (!fadeOut.IsInstant)
		{
			audioSourceSequence.Append(fadeOut.To(volumeGetter, volumeSetter, 0f).OnComplete(delegate
			{
				audioSource.Stop();
			}));
		}
		audioSource.Play();
		audioSource.time = time;
	}

	public void Server_ForceSynchronizeClientId(ulong clientId)
	{
		if (NetworkManager.Singleton.IsServer && isPlaying)
		{
			Server_PlayRpc(volumeLevel.Value, pitchLevel.Value, isOneShot: false, clipIndex, time, default(AudioFade), fadeOut, duration, base.RpcTarget.Single(clientId, RpcTargetUse.Temp));
		}
	}

	public SynchronizedAudioLevelChange Server_GetLevels()
	{
		return new SynchronizedAudioLevelChange
		{
			NetworkObjectId = base.NetworkObjectId,
			NetworkBehaviourId = base.NetworkBehaviourId,
			ChangeMask = 3,
			Volume = volumeLevel,
			Pitch = pitchLevel
		};
	}

	public void Client_ApplyLevelChange(in SynchronizedAudioLevelChange change, uint sequence)
	{
		if (change.HasVolume && AdvanceAppliedSequence(sequence, ref appliedVolumeSequence, ref hasAppliedVolumeSequence))
		{
			SetVolumeLevel(change.Volume);
		}
		if (change.HasPitch && AdvanceAppliedSequence(sequence, ref appliedPitchSequence, ref hasAppliedPitchSequence))
		{
			SetPitchLevel(change.Pitch);
		}
	}

	private static bool AdvanceAppliedSequence(uint sequence, ref uint appliedSequence, ref bool hasAppliedSequence)
	{
		if (hasAppliedSequence && sequence <= appliedSequence)
		{
			return false;
		}
		appliedSequence = sequence;
		hasAppliedSequence = true;
		return true;
	}

	private void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
	{
		ulong clientId = message.ClientId;
		if (clientId != 0L)
		{
			Server_ForceSynchronizeClientId(clientId);
		}
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(3438456746u, __rpc_handler_3438456746, "Server_PlayRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_3438456746(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out float value, default(FastBufferWriter.ForPrimitives));
			reader.ReadValueSafe(out float value2, default(FastBufferWriter.ForPrimitives));
			reader.ReadValueSafe(out bool value3, default(FastBufferWriter.ForPrimitives));
			ByteUnpacker.ReadValueBitPacked(reader, out int value4);
			reader.ReadValueSafe(out float value5, default(FastBufferWriter.ForPrimitives));
			reader.ReadValueSafe(out AudioFade value6, default(FastBufferWriter.ForNetworkSerializable));
			reader.ReadValueSafe(out AudioFade value7, default(FastBufferWriter.ForNetworkSerializable));
			reader.ReadValueSafe(out float value8, default(FastBufferWriter.ForPrimitives));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((SynchronizedAudio)target).Server_PlayRpc(value, value2, value3, value4, value5, value6, value7, value8, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "SynchronizedAudio";
	}
}
