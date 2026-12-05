using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000538 RID: 1336
public class TutorialProgressManager : NetworkBehaviourSingleton<TutorialProgressManager>
{
	// Token: 0x06002FFE RID: 12286 RVA: 0x0007C4B4 File Offset: 0x0007A6B4
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<PlayerTutorialProgressChangeRequested>(new Action<PlayerTutorialProgressChangeRequested>(this.OnPlayerTutorialProgressChangeRequested));
		this.eventListener.Subscribe<PlayerDespawned>(new Action<PlayerDespawned>(this.OnPlayerDespawned));
		this.eventListener.Subscribe<TutorialContinueRequested>(new Action<TutorialContinueRequested>(this.OnTutorialContinueRequested));
		this.eventListener.Subscribe<TutorialLessonSkipRequested>(new Action<TutorialLessonSkipRequested>(this.OnTutorialLessonSkipRequested));
		this.eventListener.Subscribe<TutorialStepAdjustRequested>(new Action<TutorialStepAdjustRequested>(this.OnTutorialStepAdjustRequested));
		this.eventListener.Subscribe<UINavigationChanged>(new Action<UINavigationChanged>(this.OnUINavigationChanged));
	}

	// Token: 0x06002FFF RID: 12287 RVA: 0x0007C551 File Offset: 0x0007A751
	public override void OnDestroy()
	{
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06003000 RID: 12288 RVA: 0x0007C564 File Offset: 0x0007A764
	public override void OnNetworkDespawn()
	{
		this.sentProgressByPlayer.Clear();
		GlobalStateManager.TutorialProgress = default(TutorialProgress);
		base.OnNetworkDespawn();
	}

	// Token: 0x06003001 RID: 12289 RVA: 0x0007C590 File Offset: 0x0007A790
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
	private void Server_SetProgressRpc(TutorialProgress progress, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1333932984U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<TutorialProgress>(progress, default(FastBufferWriter.ForNetworkSerializable));
			base.__endSendRpc(ref fastBufferWriter, 1333932984U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		GlobalStateManager.TutorialProgress = progress;
	}

	// Token: 0x06003002 RID: 12290 RVA: 0x0007C67C File Offset: 0x0007A87C
	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_ReportUIScreenRpc(UIScreen screen, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 893275984U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<UIScreen>(screen, default(FastBufferWriter.ForEnums));
			base.__endSendRpc(ref fastBufferWriter, 893275984U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(rpcParams.Receive.SenderClientId);
		if (playerByClientId != null)
		{
			EventManager.Trigger<PlayerUIScreenReceived>(new PlayerUIScreenReceived(playerByClientId, screen));
		}
	}

	// Token: 0x06003003 RID: 12291 RVA: 0x0007C788 File Offset: 0x0007A988
	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_ReportContinueRpc(int lessonIndex, int objectiveIndex, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2191389990U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(writer, lessonIndex);
			BytePacker.WriteValueBitPacked(writer, objectiveIndex);
			base.__endSendRpc(ref writer, 2191389990U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(rpcParams.Receive.SenderClientId);
		if (playerByClientId != null)
		{
			EventManager.Trigger<PlayerTutorialContinueReceived>(new PlayerTutorialContinueReceived(playerByClientId, lessonIndex, objectiveIndex));
		}
	}

	// Token: 0x06003004 RID: 12292 RVA: 0x0007C894 File Offset: 0x0007AA94
	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_RequestLessonSkipRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 217084740U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 217084740U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(rpcParams.Receive.SenderClientId);
		if (playerByClientId != null)
		{
			EventManager.Trigger<PlayerTutorialLessonSkipRequested>(new PlayerTutorialLessonSkipRequested(playerByClientId));
		}
	}

	// Token: 0x06003005 RID: 12293 RVA: 0x0007C984 File Offset: 0x0007AB84
	private void OnPlayerTutorialProgressChangeRequested(PlayerTutorialProgressChangeRequested message)
	{
		ulong ownerClientId = message.Player.OwnerClientId;
		if (!NetworkManager.Singleton.IsServer || !base.IsSpawned)
		{
			return;
		}
		if (!NetworkManager.Singleton.ConnectedClients.ContainsKey(ownerClientId))
		{
			return;
		}
		TutorialProgress tutorialProgress;
		if (this.sentProgressByPlayer.TryGetValue(message.Player, out tutorialProgress) && tutorialProgress.Equals(message.Progress))
		{
			return;
		}
		this.sentProgressByPlayer[message.Player] = message.Progress;
		this.Server_SetProgressRpc(message.Progress, base.RpcTarget.Single(ownerClientId, RpcTargetUse.Temp));
	}

	// Token: 0x06003006 RID: 12294 RVA: 0x0007CA25 File Offset: 0x0007AC25
	private void OnPlayerDespawned(PlayerDespawned message)
	{
		this.sentProgressByPlayer.Remove(message.Player);
	}

	// Token: 0x06003007 RID: 12295 RVA: 0x0007CA3C File Offset: 0x0007AC3C
	private void OnTutorialContinueRequested(TutorialContinueRequested message)
	{
		if (!base.IsSpawned)
		{
			return;
		}
		this.Client_ReportContinueRpc(message.LessonIndex, message.ObjectiveIndex, default(RpcParams));
	}

	// Token: 0x06003008 RID: 12296 RVA: 0x0007CA70 File Offset: 0x0007AC70
	private void OnTutorialLessonSkipRequested(TutorialLessonSkipRequested message)
	{
		if (!base.IsSpawned)
		{
			return;
		}
		this.Client_RequestLessonSkipRpc(default(RpcParams));
	}

	// Token: 0x06003009 RID: 12297 RVA: 0x0007CA95 File Offset: 0x0007AC95
	private void OnTutorialStepAdjustRequested(TutorialStepAdjustRequested message)
	{
		TutorialObjective openObjective = TutorialLessonCatalog.GetOpenObjective(GlobalStateManager.TutorialProgress);
		if (openObjective == null)
		{
			return;
		}
		openObjective.HandleAdjust(message.Direction);
	}

	// Token: 0x0600300A RID: 12298 RVA: 0x0007CAB4 File Offset: 0x0007ACB4
	private void OnUINavigationChanged(UINavigationChanged message)
	{
		if (!base.IsSpawned || !GlobalStateManager.Server.IsTutorial)
		{
			return;
		}
		UIScreen screen = message.NewUINavigation.Screen;
		if (screen == message.OldUINavigation.Screen)
		{
			return;
		}
		this.Client_ReportUIScreenRpc(screen, default(RpcParams));
	}

	// Token: 0x0600300C RID: 12300 RVA: 0x0007CB2C File Offset: 0x0007AD2C
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x0600300D RID: 12301 RVA: 0x0007CB44 File Offset: 0x0007AD44
	protected override void __initializeRpcs()
	{
		base.__registerRpc(1333932984U, new NetworkBehaviour.RpcReceiveHandler(TutorialProgressManager.__rpc_handler_1333932984), "Server_SetProgressRpc", RpcInvokePermission.Server);
		base.__registerRpc(893275984U, new NetworkBehaviour.RpcReceiveHandler(TutorialProgressManager.__rpc_handler_893275984), "Client_ReportUIScreenRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(2191389990U, new NetworkBehaviour.RpcReceiveHandler(TutorialProgressManager.__rpc_handler_2191389990), "Client_ReportContinueRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(217084740U, new NetworkBehaviour.RpcReceiveHandler(TutorialProgressManager.__rpc_handler_217084740), "Client_RequestLessonSkipRpc", RpcInvokePermission.Everyone);
		base.__initializeRpcs();
	}

	// Token: 0x0600300E RID: 12302 RVA: 0x0007CBE0 File Offset: 0x0007ADE0
	private static void __rpc_handler_1333932984(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		TutorialProgress progress;
		reader.ReadValueSafe<TutorialProgress>(out progress, default(FastBufferWriter.ForNetworkSerializable));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((TutorialProgressManager)target).Server_SetProgressRpc(progress, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x0600300F RID: 12303 RVA: 0x0007CC60 File Offset: 0x0007AE60
	private static void __rpc_handler_893275984(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		UIScreen screen;
		reader.ReadValueSafe<UIScreen>(out screen, default(FastBufferWriter.ForEnums));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((TutorialProgressManager)target).Client_ReportUIScreenRpc(screen, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003010 RID: 12304 RVA: 0x0007CCE0 File Offset: 0x0007AEE0
	private static void __rpc_handler_2191389990(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		int lessonIndex;
		ByteUnpacker.ReadValueBitPacked(reader, out lessonIndex);
		int objectiveIndex;
		ByteUnpacker.ReadValueBitPacked(reader, out objectiveIndex);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((TutorialProgressManager)target).Client_ReportContinueRpc(lessonIndex, objectiveIndex, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003011 RID: 12305 RVA: 0x0007CD64 File Offset: 0x0007AF64
	private static void __rpc_handler_217084740(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((TutorialProgressManager)target).Client_RequestLessonSkipRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06003012 RID: 12306 RVA: 0x0007CDC3 File Offset: 0x0007AFC3
	protected internal override string __getTypeName()
	{
		return "TutorialProgressManager";
	}

	// Token: 0x0400123D RID: 4669
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x0400123E RID: 4670
	private readonly Dictionary<Player, TutorialProgress> sentProgressByPlayer = new Dictionary<Player, TutorialProgress>();
}
