using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class InteractableRelay : NetworkBehaviour
{
	private readonly List<Interactable> interactables = new List<Interactable>();

	private void Awake()
	{
		GetComponentsInChildren(includeInactive: true, interactables);
		interactables.RemoveAll((Interactable interactable) => interactable.GetComponentInParent<InteractableRelay>(includeInactive: true) != this);
		for (int num = 0; num < interactables.Count; num++)
		{
			interactables[num].UseRequested += OnInteractableUseRequested;
		}
	}

	private void OnInteractableUseRequested(Interactable interactable)
	{
		if (base.IsSpawned)
		{
			Client_UseRpc(interactables.IndexOf(interactable));
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_UseRpc(int interactableIndex, RpcParams rpcParams = default(RpcParams))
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
			FastBufferWriter bufferWriter = __beginSendRpc(1471630825u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(bufferWriter, interactableIndex);
			__endSendRpc(ref bufferWriter, 1471630825u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			return;
		}
		__rpc_exec_stage = __RpcExecStage.Send;
		if (interactableIndex < 0 || interactableIndex >= interactables.Count)
		{
			return;
		}
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(rpcParams.Receive.SenderClientId);
		if ((bool)playerByClientId && !playerByClientId.IsReplay)
		{
			Interactable interactable = interactables[interactableIndex];
			if (interactable.IsAvailable && InteractionUtils.IsWithinReach(playerByClientId, interactable))
			{
				interactable.Server_Use(playerByClientId);
			}
		}
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(1471630825u, __rpc_handler_1471630825, "Client_UseRpc", RpcInvokePermission.Everyone);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_1471630825(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out int value);
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((InteractableRelay)target).Client_UseRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "InteractableRelay";
	}
}
