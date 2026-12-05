using System;
using System.Collections.Concurrent;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200053B RID: 1339
public class PlayerVoiceRecorder : NetworkBehaviour
{
	// Token: 0x1700075D RID: 1885
	// (get) Token: 0x0600303B RID: 12347 RVA: 0x0007D683 File Offset: 0x0007B883
	// (set) Token: 0x0600303C RID: 12348 RVA: 0x0007D68B File Offset: 0x0007B88B
	public float TransmitLevel { get; private set; }

	// Token: 0x0600303D RID: 12349 RVA: 0x0007D694 File Offset: 0x0007B894
	private void Awake()
	{
		this.Player = base.GetComponent<Player>();
	}

	// Token: 0x0600303E RID: 12350 RVA: 0x0007D6A2 File Offset: 0x0007B8A2
	private void Update()
	{
		if (this.Player.IsLocalPlayer && this.IsRecording)
		{
			this.Client_SendVoiceData();
		}
	}

	// Token: 0x0600303F RID: 12351 RVA: 0x0007D6BF File Offset: 0x0007B8BF
	private AudioClip InitializeAudioClip(uint sampleRate)
	{
		this.audioQueue = new ConcurrentQueue<float>();
		return AudioClip.Create("VoiceData", (int)sampleRate, 1, (int)sampleRate, true, new AudioClip.PCMReaderCallback(this.OnAudioRead), null);
	}

	// Token: 0x06003040 RID: 12352 RVA: 0x0007D6E8 File Offset: 0x0007B8E8
	private void OnAudioRead(float[] data)
	{
		for (int i = 0; i < data.Length; i++)
		{
			float num;
			if (this.audioQueue != null && this.audioQueue.TryDequeue(out num))
			{
				data[i] = num;
			}
			else
			{
				data[i] = 0f;
			}
		}
	}

	// Token: 0x06003041 RID: 12353 RVA: 0x0007D728 File Offset: 0x0007B928
	private void WriteToClip(byte[] decompressed, int bytesWritten)
	{
		int num = 0;
		while (num < bytesWritten - 1 && num + 1 < decompressed.Length)
		{
			this.WriteToClip(VoiceUtils.DecodePcm16Sample(decompressed, num));
			num += 2;
		}
	}

	// Token: 0x06003042 RID: 12354 RVA: 0x0007D758 File Offset: 0x0007B958
	private void WriteToClip(float f)
	{
		if (this.audioQueue != null)
		{
			this.audioQueue.Enqueue(f);
		}
	}

	// Token: 0x06003043 RID: 12355 RVA: 0x0007D770 File Offset: 0x0007B970
	private void Client_SendVoiceData()
	{
		byte[] array;
		uint num = SteamVoice.ReadVoice(out array);
		float rawLevel = 0f;
		bool hasVoice = false;
		if (num > 0U)
		{
			PlayerVoiceRecorder.Logger.Info(string.Format("Sending voice data to server ({0}b)", array.Length));
			this.Client_VoiceDataRpc(array, default(RpcParams));
			if (this.SampleRate > 0U)
			{
				if (this.levelDecompressBuffer == null)
				{
					this.levelDecompressBuffer = new byte[this.SampleRate * 2U];
				}
				rawLevel = VoiceUtils.ComputeLevel(array, num, this.SampleRate, this.levelDecompressBuffer);
				hasVoice = true;
			}
		}
		this.TransmitLevel = this.transmitMeter.Update(rawLevel, hasVoice, Time.deltaTime);
	}

	// Token: 0x06003044 RID: 12356 RVA: 0x0007D810 File Offset: 0x0007BA10
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestVoiceStartRpc(uint sampleRate, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1666941424U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(writer, sampleRate);
			base.__endSendRpc(ref writer, 1666941424U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		if (!GlobalStateManager.Server.UseVoip)
		{
			return;
		}
		if (this.IsRecording)
		{
			return;
		}
		if (!VoiceUtils.IsValidSampleRate(sampleRate))
		{
			return;
		}
		this.Server_VoiceStartRpc(sampleRate);
	}

	// Token: 0x06003045 RID: 12357 RVA: 0x0007D924 File Offset: 0x0007BB24
	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_VoiceStartRpc(uint sampleRate)
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 236455107U;
			RpcParams rpcParams2;
			RpcParams rpcParams = rpcParams2;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(writer, sampleRate);
			base.__endSendRpc(ref writer, 236455107U, rpcParams2, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (!VoiceUtils.IsValidSampleRate(sampleRate))
		{
			return;
		}
		if (this.Player.IsMuted)
		{
			PlayerVoiceRecorder.Logger.Info(string.Format("Player is muted, not starting voice recording ({0})", base.OwnerClientId));
			return;
		}
		AudioClip audioClip = this.InitializeAudioClip(sampleRate);
		if (this.Player.IsLocalPlayer)
		{
			PlayerVoiceRecorder.Logger.Info(string.Format("Recording Steam voice at {0} Hz", sampleRate));
			SteamVoice.StartRecording();
		}
		PlayerVoiceRecorder.Logger.Info(string.Format("Player started voice recording ({0})", base.OwnerClientId));
		this.IsRecording = true;
		this.SampleRate = sampleRate;
		if (this.playbackDecompressBuffer == null || (long)this.playbackDecompressBuffer.Length != (long)((ulong)(sampleRate * 2U)))
		{
			this.playbackDecompressBuffer = new byte[sampleRate * 2U];
		}
		EventManager.Trigger<PlayerVoiceStarted>(new PlayerVoiceStarted(this.Player, audioClip));
	}

	// Token: 0x06003046 RID: 12358 RVA: 0x0007DAD8 File Offset: 0x0007BCD8
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_VoiceDataRpc(byte[] voiceData, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 198182109U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bool flag = voiceData != null;
			fastBufferWriter.WriteValueSafe<bool>(flag, default(FastBufferWriter.ForPrimitives));
			if (flag)
			{
				fastBufferWriter.WriteValueSafe<byte>(voiceData, default(FastBufferWriter.ForPrimitives));
			}
			base.__endSendRpc(ref fastBufferWriter, 198182109U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (this.Player.IsMuted)
		{
			return;
		}
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		if (!VoiceUtils.IsValidPacket(voiceData))
		{
			return;
		}
		this.Server_VoiceDataRpc(voiceData);
	}

	// Token: 0x06003047 RID: 12359 RVA: 0x0007DC28 File Offset: 0x0007BE28
	[Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_VoiceDataRpc(byte[] voiceData)
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2054004997U;
			RpcParams rpcParams2;
			RpcParams rpcParams = rpcParams2;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.ClientsAndHost, RpcDelivery.Reliable);
			bool flag = voiceData != null;
			fastBufferWriter.WriteValueSafe<bool>(flag, default(FastBufferWriter.ForPrimitives));
			if (flag)
			{
				fastBufferWriter.WriteValueSafe<byte>(voiceData, default(FastBufferWriter.ForPrimitives));
			}
			base.__endSendRpc(ref fastBufferWriter, 2054004997U, rpcParams2, attributeParams, SendTo.ClientsAndHost, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (this.playbackDecompressBuffer == null || !VoiceUtils.IsValidPacket(voiceData))
		{
			return;
		}
		uint num = SteamVoice.Decompress(voiceData, (uint)voiceData.Length, this.playbackDecompressBuffer, this.SampleRate);
		if (num > 0U)
		{
			this.WriteToClip(this.playbackDecompressBuffer, (int)num);
		}
	}

	// Token: 0x06003048 RID: 12360 RVA: 0x0007DD84 File Offset: 0x0007BF84
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_RequestVoiceStopRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2728922553U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 2728922553U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		this.Server_VoiceStopRpc();
	}

	// Token: 0x06003049 RID: 12361 RVA: 0x0007DE74 File Offset: 0x0007C074
	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_VoiceStopRpc()
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 824274507U;
			RpcParams rpcParams2;
			RpcParams rpcParams = rpcParams2;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 824274507U, rpcParams2, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (this.Player.IsLocalPlayer)
		{
			PlayerVoiceRecorder.Logger.Info("Stopping Steam voice recording");
			SteamVoice.StopRecording();
		}
		PlayerVoiceRecorder.Logger.Info(string.Format("Player stopped voice recording ({0})", base.OwnerClientId));
		this.IsRecording = false;
		if (this.Player.IsLocalPlayer)
		{
			this.transmitMeter.Reset();
			this.TransmitLevel = 0f;
		}
		EventManager.Trigger<PlayerVoiceStopped>(new PlayerVoiceStopped(this.Player));
	}

	// Token: 0x0600304A RID: 12362 RVA: 0x0007DFC6 File Offset: 0x0007C1C6
	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();
		this.eventListener.Subscribe<PlayerTalkInput>(new Action<PlayerTalkInput>(this.OnPlayerTalkInput));
	}

	// Token: 0x0600304B RID: 12363 RVA: 0x0007DFE5 File Offset: 0x0007C1E5
	public override void OnNetworkDespawn()
	{
		this.eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	// Token: 0x0600304C RID: 12364 RVA: 0x0007DFF8 File Offset: 0x0007C1F8
	private void OnPlayerTalkInput(PlayerTalkInput message)
	{
		Player player = message.Player;
		if (base.OwnerClientId != player.OwnerClientId)
		{
			return;
		}
		if (!player.IsLocalPlayer)
		{
			return;
		}
		if (!SteamVoice.IsAvailable)
		{
			return;
		}
		if (message.Value)
		{
			this.Client_RequestVoiceStartRpc(SteamVoice.GetOptimalSampleRate(), default(RpcParams));
			return;
		}
		this.Client_RequestVoiceStopRpc(default(RpcParams));
	}

	// Token: 0x0600304F RID: 12367 RVA: 0x0007E08C File Offset: 0x0007C28C
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06003050 RID: 12368 RVA: 0x0007E0A4 File Offset: 0x0007C2A4
	protected override void __initializeRpcs()
	{
		base.__registerRpc(1666941424U, new NetworkBehaviour.RpcReceiveHandler(PlayerVoiceRecorder.__rpc_handler_1666941424), "Client_RequestVoiceStartRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(236455107U, new NetworkBehaviour.RpcReceiveHandler(PlayerVoiceRecorder.__rpc_handler_236455107), "Server_VoiceStartRpc", RpcInvokePermission.Server);
		base.__registerRpc(198182109U, new NetworkBehaviour.RpcReceiveHandler(PlayerVoiceRecorder.__rpc_handler_198182109), "Client_VoiceDataRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(2054004997U, new NetworkBehaviour.RpcReceiveHandler(PlayerVoiceRecorder.__rpc_handler_2054004997), "Server_VoiceDataRpc", RpcInvokePermission.Server);
		base.__registerRpc(2728922553U, new NetworkBehaviour.RpcReceiveHandler(PlayerVoiceRecorder.__rpc_handler_2728922553), "Client_RequestVoiceStopRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(824274507U, new NetworkBehaviour.RpcReceiveHandler(PlayerVoiceRecorder.__rpc_handler_824274507), "Server_VoiceStopRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	// Token: 0x06003051 RID: 12369 RVA: 0x0007E180 File Offset: 0x0007C380
	private static void __rpc_handler_1666941424(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		uint sampleRate;
		ByteUnpacker.ReadValueBitPacked(reader, out sampleRate);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((PlayerVoiceRecorder)target).Client_RequestVoiceStartRpc(sampleRate, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003052 RID: 12370 RVA: 0x0007E1F0 File Offset: 0x0007C3F0
	private static void __rpc_handler_236455107(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		uint sampleRate;
		ByteUnpacker.ReadValueBitPacked(reader, out sampleRate);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((PlayerVoiceRecorder)target).Server_VoiceStartRpc(sampleRate);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003053 RID: 12371 RVA: 0x0007E254 File Offset: 0x0007C454
	private static void __rpc_handler_198182109(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool flag;
		reader.ReadValueSafe<bool>(out flag, default(FastBufferWriter.ForPrimitives));
		byte[] voiceData = null;
		if (flag)
		{
			reader.ReadValueSafe<byte>(out voiceData, default(FastBufferWriter.ForPrimitives));
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((PlayerVoiceRecorder)target).Client_VoiceDataRpc(voiceData, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003054 RID: 12372 RVA: 0x0007E2FC File Offset: 0x0007C4FC
	private static void __rpc_handler_2054004997(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool flag;
		reader.ReadValueSafe<bool>(out flag, default(FastBufferWriter.ForPrimitives));
		byte[] voiceData = null;
		if (flag)
		{
			reader.ReadValueSafe<byte>(out voiceData, default(FastBufferWriter.ForPrimitives));
		}
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((PlayerVoiceRecorder)target).Server_VoiceDataRpc(voiceData);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003055 RID: 12373 RVA: 0x0007E398 File Offset: 0x0007C598
	private static void __rpc_handler_2728922553(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((PlayerVoiceRecorder)target).Client_RequestVoiceStopRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003056 RID: 12374 RVA: 0x0007E3F8 File Offset: 0x0007C5F8
	private static void __rpc_handler_824274507(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((PlayerVoiceRecorder)target).Server_VoiceStopRpc();
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003057 RID: 12375 RVA: 0x0007E449 File Offset: 0x0007C649
	protected internal override string __getTypeName()
	{
		return "PlayerVoiceRecorder";
	}

	// Token: 0x0400124D RID: 4685
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("PlayerVoiceRecorder");

	// Token: 0x0400124E RID: 4686
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x0400124F RID: 4687
	[HideInInspector]
	public Player Player;

	// Token: 0x04001250 RID: 4688
	[HideInInspector]
	public bool IsRecording;

	// Token: 0x04001251 RID: 4689
	[HideInInspector]
	public uint SampleRate;

	// Token: 0x04001253 RID: 4691
	private ConcurrentQueue<float> audioQueue;

	// Token: 0x04001254 RID: 4692
	private byte[] levelDecompressBuffer;

	// Token: 0x04001255 RID: 4693
	private byte[] playbackDecompressBuffer;

	// Token: 0x04001256 RID: 4694
	private readonly VoiceLevelMeter transmitMeter = new VoiceLevelMeter();
}
