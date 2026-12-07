using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class TutorialProgressManager : NetworkBehaviourSingleton<TutorialProgressManager>
{
	private readonly EventListener eventListener = new EventListener();

	private readonly Dictionary<Player, TutorialProgress> sentProgressByPlayer = new Dictionary<Player, TutorialProgress>();

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<PlayerTutorialProgressChangeRequested>(OnPlayerTutorialProgressChangeRequested);
		eventListener.Subscribe<PlayerDespawned>(OnPlayerDespawned);
		eventListener.Subscribe<TutorialContinueRequested>(OnTutorialContinueRequested);
		eventListener.Subscribe<TutorialLessonSkipRequested>(OnTutorialLessonSkipRequested);
		eventListener.Subscribe<TutorialStepAdjustRequested>(OnTutorialStepAdjustRequested);
		eventListener.Subscribe<UINavigationChanged>(OnUINavigationChanged);
	}

	public override void OnDestroy()
	{
		eventListener.Dispose();
		base.OnDestroy();
	}

	public override void OnNetworkDespawn()
	{
		sentProgressByPlayer.Clear();
		GlobalStateManager.TutorialProgress = default(TutorialProgress);
		base.OnNetworkDespawn();
	}

	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
	private void Server_SetProgressRpc(TutorialProgress progress, RpcParams rpcParams = default(RpcParams))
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
			FastBufferWriter bufferWriter = __beginSendRpc(1333932984u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in progress, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 1333932984u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			GlobalStateManager.TutorialProgress = progress;
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_ReportUIScreenRpc(UIScreen screen, RpcParams rpcParams = default(RpcParams))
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
			FastBufferWriter bufferWriter = __beginSendRpc(893275984u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in screen, default(FastBufferWriter.ForEnums));
			__endSendRpc(ref bufferWriter, 893275984u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			Player playerByClientId = PlayerRegistry.GetPlayerByClientId(rpcParams.Receive.SenderClientId);
			if (playerByClientId != null)
			{
				EventManager.Trigger(new PlayerUIScreenReceived(playerByClientId, screen));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_ReportContinueRpc(int lessonIndex, int objectiveIndex, RpcParams rpcParams = default(RpcParams))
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
			FastBufferWriter bufferWriter = __beginSendRpc(2191389990u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(bufferWriter, lessonIndex);
			BytePacker.WriteValueBitPacked(bufferWriter, objectiveIndex);
			__endSendRpc(ref bufferWriter, 2191389990u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			Player playerByClientId = PlayerRegistry.GetPlayerByClientId(rpcParams.Receive.SenderClientId);
			if (playerByClientId != null)
			{
				EventManager.Trigger(new PlayerTutorialContinueReceived(playerByClientId, lessonIndex, objectiveIndex));
			}
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_RequestLessonSkipRpc(RpcParams rpcParams = default(RpcParams))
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
			FastBufferWriter bufferWriter = __beginSendRpc(217084740u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			__endSendRpc(ref bufferWriter, 217084740u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			Player playerByClientId = PlayerRegistry.GetPlayerByClientId(rpcParams.Receive.SenderClientId);
			if (playerByClientId != null)
			{
				EventManager.Trigger(new PlayerTutorialLessonSkipRequested(playerByClientId));
			}
		}
	}

	private void OnPlayerTutorialProgressChangeRequested(PlayerTutorialProgressChangeRequested message)
	{
		ulong ownerClientId = message.Player.OwnerClientId;
		if (NetworkManager.Singleton.IsServer && base.IsSpawned && NetworkManager.Singleton.ConnectedClients.ContainsKey(ownerClientId) && (!sentProgressByPlayer.TryGetValue(message.Player, out var value) || !value.Equals(message.Progress)))
		{
			sentProgressByPlayer[message.Player] = message.Progress;
			Server_SetProgressRpc(message.Progress, base.RpcTarget.Single(ownerClientId, RpcTargetUse.Temp));
		}
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		sentProgressByPlayer.Remove(message.Player);
	}

	private void OnTutorialContinueRequested(TutorialContinueRequested message)
	{
		if (base.IsSpawned)
		{
			Client_ReportContinueRpc(message.LessonIndex, message.ObjectiveIndex);
		}
	}

	private void OnTutorialLessonSkipRequested(TutorialLessonSkipRequested message)
	{
		if (base.IsSpawned)
		{
			Client_RequestLessonSkipRpc();
		}
	}

	private void OnTutorialStepAdjustRequested(TutorialStepAdjustRequested message)
	{
		TutorialLessonCatalog.GetOpenObjective(GlobalStateManager.TutorialProgress)?.HandleAdjust(message.Direction);
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		if (base.IsSpawned && GlobalStateManager.Server.IsTutorial)
		{
			UIScreen screen = message.NewUINavigation.Screen;
			if (screen != message.OldUINavigation.Screen)
			{
				Client_ReportUIScreenRpc(screen);
			}
		}
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(1333932984u, __rpc_handler_1333932984, "Server_SetProgressRpc", RpcInvokePermission.Server);
		__registerRpc(893275984u, __rpc_handler_893275984, "Client_ReportUIScreenRpc", RpcInvokePermission.Everyone);
		__registerRpc(2191389990u, __rpc_handler_2191389990, "Client_ReportContinueRpc", RpcInvokePermission.Everyone);
		__registerRpc(217084740u, __rpc_handler_217084740, "Client_RequestLessonSkipRpc", RpcInvokePermission.Everyone);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_1333932984(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out TutorialProgress value, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((TutorialProgressManager)target).Server_SetProgressRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_893275984(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out UIScreen value, default(FastBufferWriter.ForEnums));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((TutorialProgressManager)target).Client_ReportUIScreenRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_2191389990(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out int value);
			ByteUnpacker.ReadValueBitPacked(reader, out int value2);
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((TutorialProgressManager)target).Client_ReportContinueRpc(value, value2, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_217084740(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((TutorialProgressManager)target).Client_RequestLessonSkipRpc(ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "TutorialProgressManager";
	}
}
