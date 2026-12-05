using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020002AC RID: 684
public class InteractableRelay : NetworkBehaviour
{
	// Token: 0x06001628 RID: 5672 RVA: 0x00035CA4 File Offset: 0x00033EA4
	private void Awake()
	{
		base.GetComponentsInChildren<Interactable>(true, this.interactables);
		this.interactables.RemoveAll((Interactable interactable) => interactable.GetComponentInParent<InteractableRelay>(true) != this);
		for (int i = 0; i < this.interactables.Count; i++)
		{
			this.interactables[i].UseRequested += this.OnInteractableUseRequested;
		}
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x00035D0C File Offset: 0x00033F0C
	private void OnInteractableUseRequested(Interactable interactable)
	{
		if (!base.IsSpawned)
		{
			return;
		}
		this.Client_UseRpc(this.interactables.IndexOf(interactable), default(RpcParams));
	}

	// Token: 0x0600162A RID: 5674 RVA: 0x00035D40 File Offset: 0x00033F40
	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_UseRpc(int interactableIndex, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1471630825U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(writer, interactableIndex);
			base.__endSendRpc(ref writer, 1471630825U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (interactableIndex < 0 || interactableIndex >= this.interactables.Count)
		{
			return;
		}
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(rpcParams.Receive.SenderClientId);
		if (!playerByClientId || playerByClientId.IsReplay)
		{
			return;
		}
		Interactable interactable = this.interactables[interactableIndex];
		if (!interactable.IsAvailable || !InteractionUtils.IsWithinReach(playerByClientId, interactable))
		{
			return;
		}
		interactable.Server_Use(playerByClientId);
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x00035E94 File Offset: 0x00034094
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x00035EAA File Offset: 0x000340AA
	protected override void __initializeRpcs()
	{
		base.__registerRpc(1471630825U, new NetworkBehaviour.RpcReceiveHandler(InteractableRelay.__rpc_handler_1471630825), "Client_UseRpc", RpcInvokePermission.Everyone);
		base.__initializeRpcs();
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x00035ED8 File Offset: 0x000340D8
	private static void __rpc_handler_1471630825(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		int interactableIndex;
		ByteUnpacker.ReadValueBitPacked(reader, out interactableIndex);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((InteractableRelay)target).Client_UseRpc(interactableIndex, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x00035F48 File Offset: 0x00034148
	protected internal override string __getTypeName()
	{
		return "InteractableRelay";
	}

	// Token: 0x04000834 RID: 2100
	private readonly List<Interactable> interactables = new List<Interactable>();
}
