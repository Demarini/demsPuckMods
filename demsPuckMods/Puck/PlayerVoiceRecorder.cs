using System.Collections.Concurrent;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class PlayerVoiceRecorder : NetworkBehaviour
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("PlayerVoiceRecorder");

	private readonly EventListener eventListener = new EventListener();

	[HideInInspector]
	public Player Player;

	[HideInInspector]
	public bool IsRecording;

	[HideInInspector]
	public uint SampleRate;

	private ConcurrentQueue<float> audioQueue;

	private byte[] levelDecompressBuffer;

	private byte[] playbackDecompressBuffer;

	private readonly VoiceLevelMeter transmitMeter = new VoiceLevelMeter();

	public float TransmitLevel { get; private set; }

	private void Awake()
	{
		Player = GetComponent<Player>();
	}

	private void Update()
	{
		if (Player.IsLocalPlayer && IsRecording)
		{
			Client_SendVoiceData();
		}
	}

	private AudioClip InitializeAudioClip(uint sampleRate)
	{
		audioQueue = new ConcurrentQueue<float>();
		return AudioClip.Create("VoiceData", (int)sampleRate, 1, (int)sampleRate, stream: true, OnAudioRead, null);
	}

	private void OnAudioRead(float[] data)
	{
		for (int i = 0; i < data.Length; i++)
		{
			if (audioQueue != null && audioQueue.TryDequeue(out var result))
			{
				data[i] = result;
			}
			else
			{
				data[i] = 0f;
			}
		}
	}

	private void WriteToClip(byte[] decompressed, int bytesWritten)
	{
		for (int i = 0; i < bytesWritten - 1 && i + 1 < decompressed.Length; i += 2)
		{
			WriteToClip(VoiceUtils.DecodePcm16Sample(decompressed, i));
		}
	}

	private void WriteToClip(float f)
	{
		if (audioQueue != null)
		{
			audioQueue.Enqueue(f);
		}
	}

	private void Client_SendVoiceData()
	{
		byte[] voiceData;
		uint num = SteamVoice.ReadVoice(out voiceData);
		float rawLevel = 0f;
		bool hasVoice = false;
		if (num != 0)
		{
			Logger.Info($"Sending voice data to server ({voiceData.Length}b)");
			Client_VoiceDataRpc(voiceData);
			if (SampleRate != 0)
			{
				if (levelDecompressBuffer == null)
				{
					levelDecompressBuffer = new byte[SampleRate * 2];
				}
				rawLevel = VoiceUtils.ComputeLevel(voiceData, num, SampleRate, levelDecompressBuffer);
				hasVoice = true;
			}
		}
		TransmitLevel = transmitMeter.Update(rawLevel, hasVoice, Time.deltaTime);
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestVoiceStartRpc(uint sampleRate, RpcParams rpcParams = default(RpcParams))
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
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(1666941424u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(bufferWriter, sampleRate);
			__endSendRpc(ref bufferWriter, 1666941424u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId && GlobalStateManager.Server.UseVoip && !IsRecording && VoiceUtils.IsValidSampleRate(sampleRate))
			{
				Server_VoiceStartRpc(sampleRate);
			}
		}
	}

	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_VoiceStartRpc(uint sampleRate)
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
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(236455107u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(bufferWriter, sampleRate);
			__endSendRpc(ref bufferWriter, 236455107u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			return;
		}
		__rpc_exec_stage = __RpcExecStage.Send;
		if (!VoiceUtils.IsValidSampleRate(sampleRate))
		{
			return;
		}
		if (Player.IsMuted)
		{
			Logger.Info($"Player is muted, not starting voice recording ({base.OwnerClientId})");
			return;
		}
		AudioClip audioClip = InitializeAudioClip(sampleRate);
		if (Player.IsLocalPlayer)
		{
			Logger.Info($"Recording Steam voice at {sampleRate} Hz");
			SteamVoice.StartRecording();
		}
		Logger.Info($"Player started voice recording ({base.OwnerClientId})");
		IsRecording = true;
		SampleRate = sampleRate;
		if (playbackDecompressBuffer == null || playbackDecompressBuffer.Length != sampleRate * 2)
		{
			playbackDecompressBuffer = new byte[sampleRate * 2];
		}
		EventManager.Trigger(new PlayerVoiceStarted(Player, audioClip));
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_VoiceDataRpc(byte[] voiceData, RpcParams rpcParams = default(RpcParams))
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
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(198182109u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bool value = voiceData != null;
			bufferWriter.WriteValueSafe(in value, default(FastBufferWriter.ForPrimitives));
			if (value)
			{
				bufferWriter.WriteValueSafe(voiceData, default(FastBufferWriter.ForPrimitives));
			}
			__endSendRpc(ref bufferWriter, 198182109u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (!Player.IsMuted && rpcParams.Receive.SenderClientId == base.OwnerClientId && IsRecording && VoiceUtils.IsValidPacket(voiceData))
			{
				Server_VoiceDataRpc(voiceData);
			}
		}
	}

	[Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_VoiceDataRpc(byte[] voiceData)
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
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(2054004997u, rpcParams, attributeParams, SendTo.ClientsAndHost, RpcDelivery.Reliable);
			bool value = voiceData != null;
			bufferWriter.WriteValueSafe(in value, default(FastBufferWriter.ForPrimitives));
			if (value)
			{
				bufferWriter.WriteValueSafe(voiceData, default(FastBufferWriter.ForPrimitives));
			}
			__endSendRpc(ref bufferWriter, 2054004997u, rpcParams, attributeParams, SendTo.ClientsAndHost, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			return;
		}
		__rpc_exec_stage = __RpcExecStage.Send;
		if (playbackDecompressBuffer != null && VoiceUtils.IsValidPacket(voiceData))
		{
			uint num = SteamVoice.Decompress(voiceData, (uint)voiceData.Length, playbackDecompressBuffer, SampleRate);
			if (num != 0)
			{
				WriteToClip(playbackDecompressBuffer, (int)num);
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestVoiceStopRpc(RpcParams rpcParams = default(RpcParams))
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
				DeferLocal = true
			};
			FastBufferWriter bufferWriter = __beginSendRpc(2728922553u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			__endSendRpc(ref bufferWriter, 2728922553u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId && IsRecording)
			{
				Server_VoiceStopRpc();
			}
		}
	}

	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_VoiceStopRpc()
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
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(824274507u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			__endSendRpc(ref bufferWriter, 824274507u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (Player.IsLocalPlayer)
			{
				Logger.Info("Stopping Steam voice recording");
				SteamVoice.StopRecording();
			}
			Logger.Info($"Player stopped voice recording ({base.OwnerClientId})");
			IsRecording = false;
			if (Player.IsLocalPlayer)
			{
				transmitMeter.Reset();
				TransmitLevel = 0f;
			}
			EventManager.Trigger(new PlayerVoiceStopped(Player));
		}
	}

	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();
		eventListener.Subscribe<PlayerTalkInput>(OnPlayerTalkInput);
	}

	public override void OnNetworkDespawn()
	{
		eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	private void OnPlayerTalkInput(PlayerTalkInput message)
	{
		Player player = message.Player;
		if (base.OwnerClientId == player.OwnerClientId && player.IsLocalPlayer && SteamVoice.IsAvailable)
		{
			if (message.Value)
			{
				Client_RequestVoiceStartRpc(SteamVoice.GetOptimalSampleRate());
			}
			else
			{
				Client_RequestVoiceStopRpc();
			}
		}
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(1666941424u, __rpc_handler_1666941424, "Client_RequestVoiceStartRpc", RpcInvokePermission.Everyone);
		__registerRpc(236455107u, __rpc_handler_236455107, "Server_VoiceStartRpc", RpcInvokePermission.Server);
		__registerRpc(198182109u, __rpc_handler_198182109, "Client_VoiceDataRpc", RpcInvokePermission.Everyone);
		__registerRpc(2054004997u, __rpc_handler_2054004997, "Server_VoiceDataRpc", RpcInvokePermission.Server);
		__registerRpc(2728922553u, __rpc_handler_2728922553, "Client_RequestVoiceStopRpc", RpcInvokePermission.Everyone);
		__registerRpc(824274507u, __rpc_handler_824274507, "Server_VoiceStopRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_1666941424(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out uint value);
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PlayerVoiceRecorder)target).Client_RequestVoiceStartRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_236455107(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out uint value);
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PlayerVoiceRecorder)target).Server_VoiceStartRpc(value);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_198182109(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out bool value, default(FastBufferWriter.ForPrimitives));
			byte[] value2 = null;
			if (value)
			{
				reader.ReadValueSafe(out value2, default(FastBufferWriter.ForPrimitives));
			}
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PlayerVoiceRecorder)target).Client_VoiceDataRpc(value2, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_2054004997(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out bool value, default(FastBufferWriter.ForPrimitives));
			byte[] value2 = null;
			if (value)
			{
				reader.ReadValueSafe(out value2, default(FastBufferWriter.ForPrimitives));
			}
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PlayerVoiceRecorder)target).Server_VoiceDataRpc(value2);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_2728922553(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PlayerVoiceRecorder)target).Client_RequestVoiceStopRpc(ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_824274507(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PlayerVoiceRecorder)target).Server_VoiceStopRpc();
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "PlayerVoiceRecorder";
	}
}
