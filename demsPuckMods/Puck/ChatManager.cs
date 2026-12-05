using System;
using System.Collections.Generic;
using System.Text;
using AYellowpaper.SerializedCollections;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x020001CA RID: 458
public class ChatManager : NetworkBehaviourSingleton<ChatManager>
{
	// Token: 0x06000D7E RID: 3454 RVA: 0x0001D28E File Offset: 0x0001B48E
	public void AddChatMessage(ChatMessage chatMessage)
	{
		if (ChatRegistry.ChatMessages.Count >= this.maxChatMessages)
		{
			this.RemoveChatMessage(ChatRegistry.ChatMessages[0]);
		}
		ChatRegistry.Add(chatMessage);
		EventManager.Trigger<ChatMessageAdded>(new ChatMessageAdded(chatMessage));
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x0001D2C4 File Offset: 0x0001B4C4
	public void RemoveChatMessage(ChatMessage chatMessage)
	{
		ChatRegistry.Remove(chatMessage);
		EventManager.Trigger<ChatMessageRemoved>(new ChatMessageRemoved(chatMessage));
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x0001D2D7 File Offset: 0x0001B4D7
	public void ClearChatMessages()
	{
		ChatRegistry.Clear();
		EventManager.Trigger<ChatMessagesCleared>();
	}

	// Token: 0x06000D81 RID: 3457 RVA: 0x0001D2E3 File Offset: 0x0001B4E3
	private string ParseChatMessageContent(string content)
	{
		content = StringUtils.FlattenToSingleLine(content).Trim();
		if (content.Length > this.maxChatMessageLength)
		{
			content = content.Substring(0, this.maxChatMessageLength);
		}
		return content;
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x0001D310 File Offset: 0x0001B510
	private void OpenQuickChat(QuickChatCategory category)
	{
		if (!this.quickChats.ContainsKey(category))
		{
			this.CloseQuickChat();
			return;
		}
		ChatRegistry.OpenQuickChat(category, this.quickChats[category]);
		EventManager.Trigger<QuickChatEnabled>(new QuickChatEnabled(category, this.quickChats[category]));
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0001D350 File Offset: 0x0001B550
	private void CloseQuickChat()
	{
		ChatRegistry.CloseQuickChat();
		EventManager.Trigger<QuickChatDisabled>();
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0001D35C File Offset: 0x0001B55C
	private void Client_SendChatMessage(string content, bool isQuickChat, bool isTeamChat)
	{
		content = this.ParseChatMessageContent(content);
		if (string.IsNullOrEmpty(content))
		{
			return;
		}
		this.Client_SendChatMessageRpc(content, isQuickChat, isTeamChat, default(RpcParams));
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0001D390 File Offset: 0x0001B590
	private void Client_QuickChatAction(int index)
	{
		if (!InputUtils.IsGameplayInputAllowed())
		{
			return;
		}
		QuickChatCategory? openQuickChatCategory = ChatRegistry.OpenQuickChatCategory;
		if (openQuickChatCategory != null)
		{
			QuickChatCategory valueOrDefault = openQuickChatCategory.GetValueOrDefault();
			if (index < 0 || index >= this.quickChats[valueOrDefault].Length)
			{
				return;
			}
			QuickChat quickChat = this.quickChats[valueOrDefault][index];
			this.CloseQuickChat();
			this.Client_SendChatMessageRpc(quickChat.Content, true, quickChat.IsTeamChat, default(RpcParams));
			return;
		}
		else
		{
			if (!Enum.IsDefined(typeof(QuickChatCategory), index))
			{
				return;
			}
			this.OpenQuickChat((QuickChatCategory)index);
			this.quickChatTimeout.Run(new Action(this.CloseQuickChat));
			return;
		}
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0001D440 File Offset: 0x0001B640
	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_SendChatMessageRpc(string content, bool isQuickChat, bool isTeamChat, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3638797367U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bool flag = content != null;
			fastBufferWriter.WriteValueSafe<bool>(flag, default(FastBufferWriter.ForPrimitives));
			if (flag)
			{
				fastBufferWriter.WriteValueSafe(content, false);
			}
			fastBufferWriter.WriteValueSafe<bool>(isQuickChat, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe<bool>(isTeamChat, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 3638797367U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		content = this.ParseChatMessageContent(content.ToString());
		if (string.IsNullOrEmpty(content.ToString()))
		{
			return;
		}
		ulong senderClientId = rpcParams.Receive.SenderClientId;
		Player component = NetworkManager.Singleton.ConnectedClients[senderClientId].PlayerObject.GetComponent<Player>();
		if (!component)
		{
			return;
		}
		if (!component.IsChatAvailable)
		{
			this.Server_SendChatMessage("Chat timeout", "#e74c3c", new ulong[]
			{
				senderClientId
			});
			return;
		}
		component.Server_ConsumeChatTicket();
		ChatManager.Logger.Info(string.Format("Received chat message from player {0} ({1}): {2}", component.Username, senderClientId, content));
		if (content[0] == '/')
		{
			EventManager.Trigger<ChatCommandReceived>(ChatUtils.ParseCommand(senderClientId, content.ToString()));
			return;
		}
		if (component.IsMuted)
		{
			this.Server_SendChatMessage("Chat disabled", "#e74c3c", new ulong[]
			{
				senderClientId
			});
			return;
		}
		EventManager.Trigger<ChatMessageReceived>(new ChatMessageReceived(new ChatMessage
		{
			SteamID = new FixedString32Bytes?(component.SteamId),
			Username = new FixedString32Bytes?(component.Username),
			Number = component.Number,
			Team = new PlayerTeam?(component.Team),
			Content = content,
			Timestamp = TimeUtils.GetTimestamp(),
			IsQuickChat = isQuickChat,
			IsTeamChat = isTeamChat,
			IsSystem = false
		}));
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x0001D6DB File Offset: 0x0001B8DB
	public void Server_SendChatMessage(ChatMessage chatMessage, params ulong[] clientIds)
	{
		if (!base.IsSpawned)
		{
			return;
		}
		this.Server_SendChatMessageRpc(chatMessage, base.RpcTarget.Group(clientIds, RpcTargetUse.Temp));
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0001D700 File Offset: 0x0001B900
	public void Server_SendChatMessage(string content, string color, params ulong[] clientIds)
	{
		ChatMessage chatMessage = ChatMessage.CreateSystem(StringUtils.WrapInColor(content, color));
		this.Server_SendChatMessage(chatMessage, clientIds);
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x0001D722 File Offset: 0x0001B922
	public void Server_SendErrorMessage(string content, ulong clientId)
	{
		this.Server_SendChatMessage(content, "#e74c3c", new ulong[]
		{
			clientId
		});
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x0001D73C File Offset: 0x0001B93C
	public void Server_SendChunkedChatMessage(List<string> lines, string color, ulong clientId)
	{
		int byteCount = Encoding.UTF8.GetByteCount(StringUtils.WrapInColor(string.Empty, color));
		foreach (string content in StringUtils.ChunkLinesByByteBudget(lines, 509 - byteCount))
		{
			this.Server_SendChatMessage(content, color, new ulong[]
			{
				clientId
			});
		}
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0001D7B8 File Offset: 0x0001B9B8
	public void Server_BroadcastChatMessage(ChatMessage chatMessage)
	{
		if (!base.IsSpawned)
		{
			return;
		}
		this.Server_SendChatMessageRpc(chatMessage, base.RpcTarget.Everyone);
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x0001D7DC File Offset: 0x0001B9DC
	public void Server_BroadcastChatMessage(string content, string color = null)
	{
		ChatMessage chatMessage = ChatMessage.CreateSystem((color == null) ? content : StringUtils.WrapInColor(content, color));
		this.Server_BroadcastChatMessage(chatMessage);
	}

	// Token: 0x06000D8D RID: 3469 RVA: 0x0001D804 File Offset: 0x0001BA04
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_SendChatMessageRpc(ChatMessage chatMessage, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 846499610U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			bool flag = chatMessage != null;
			fastBufferWriter.WriteValueSafe<bool>(flag, default(FastBufferWriter.ForPrimitives));
			if (flag)
			{
				fastBufferWriter.WriteValueSafe<ChatMessage>(chatMessage, default(FastBufferWriter.ForNetworkSerializable));
			}
			base.__endSendRpc(ref fastBufferWriter, 846499610U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.AddChatMessage(chatMessage);
	}

	// Token: 0x06000D8E RID: 3470 RVA: 0x0001D930 File Offset: 0x0001BB30
	public override void Awake()
	{
		base.Awake();
		ChatRegistry.Clear();
		ChatRegistry.CloseQuickChat();
		InputManager.QuickChat1Action.performed += this.OnQuickChatAction1Performed;
		InputManager.QuickChat2Action.performed += this.OnQuickChatAction2Performed;
		InputManager.QuickChat3Action.performed += this.OnQuickChatAction3Performed;
		InputManager.QuickChat4Action.performed += this.OnQuickChatAction4Performed;
		InputManager.QuickChat5Action.performed += this.OnQuickChatAction5Performed;
		this.eventListener.Subscribe<ChatMessageSendRequested>(new Action<ChatMessageSendRequested>(this.OnChatMessageSendRequested));
		this.eventListener.Subscribe<QuickChatCancelRequested>(new Action<QuickChatCancelRequested>(this.OnQuickChatCancelRequested));
		this.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(this.OnClientStopped));
		this.eventListener.Subscribe<ChatMessageReceived>(new Action<ChatMessageReceived>(this.OnChatMessageReceived));
		this.eventListener.Subscribe<PlayerAnnouncementReceived>(new Action<PlayerAnnouncementReceived>(this.OnPlayerAnnouncementReceived));
		this.eventListener.Subscribe<ChatErrorMessageAddRequested>(new Action<ChatErrorMessageAddRequested>(this.OnChatErrorMessageAddRequested));
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x0001DA48 File Offset: 0x0001BC48
	public override void OnDestroy()
	{
		InputManager.QuickChat1Action.performed -= this.OnQuickChatAction1Performed;
		InputManager.QuickChat2Action.performed -= this.OnQuickChatAction2Performed;
		InputManager.QuickChat3Action.performed -= this.OnQuickChatAction3Performed;
		InputManager.QuickChat4Action.performed -= this.OnQuickChatAction4Performed;
		InputManager.QuickChat5Action.performed -= this.OnQuickChatAction5Performed;
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x0001DAD4 File Offset: 0x0001BCD4
	private void OnQuickChatAction1Performed(InputAction.CallbackContext context)
	{
		this.Client_QuickChatAction(0);
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x0001DADD File Offset: 0x0001BCDD
	private void OnQuickChatAction2Performed(InputAction.CallbackContext context)
	{
		this.Client_QuickChatAction(1);
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x0001DAE6 File Offset: 0x0001BCE6
	private void OnQuickChatAction3Performed(InputAction.CallbackContext context)
	{
		this.Client_QuickChatAction(2);
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0001DAEF File Offset: 0x0001BCEF
	private void OnQuickChatAction4Performed(InputAction.CallbackContext context)
	{
		this.Client_QuickChatAction(3);
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x0001DAF8 File Offset: 0x0001BCF8
	private void OnQuickChatAction5Performed(InputAction.CallbackContext context)
	{
		this.Client_QuickChatAction(4);
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x0001DB04 File Offset: 0x0001BD04
	private void OnChatMessageSendRequested(ChatMessageSendRequested message)
	{
		bool isTeamChat = message.IsTeamChat;
		this.Client_SendChatMessage(message.Content, false, isTeamChat);
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x0001DB28 File Offset: 0x0001BD28
	private void OnQuickChatCancelRequested(QuickChatCancelRequested message)
	{
		this.CloseQuickChat();
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x0001DB30 File Offset: 0x0001BD30
	private void OnClientStopped(ClientStopped message)
	{
		this.ClearChatMessages();
		this.quickChatTimeout.Cancel();
		this.CloseQuickChat();
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x0001DB4C File Offset: 0x0001BD4C
	private void OnChatMessageReceived(ChatMessageReceived message)
	{
		ChatMessage chatMessage = message.ChatMessage;
		if (!chatMessage.IsTeamChat)
		{
			this.Server_BroadcastChatMessage(chatMessage);
			return;
		}
		if (chatMessage.Team == null)
		{
			return;
		}
		List<ulong> list = new List<ulong>();
		if (chatMessage.Team.Value == PlayerTeam.Spectator || chatMessage.Team.Value == PlayerTeam.None)
		{
			list.AddRange(PlayerRegistry.GetPlayersByTeams(new PlayerTeam[]
			{
				PlayerTeam.None,
				PlayerTeam.Spectator
			}, false).ConvertAll<ulong>((Player player) => player.OwnerClientId));
		}
		else
		{
			list.AddRange(PlayerRegistry.GetPlayersByTeam(chatMessage.Team.Value, false).ConvertAll<ulong>((Player player) => player.OwnerClientId));
		}
		this.Server_SendChatMessage(chatMessage, list.ToArray());
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x0001DC28 File Offset: 0x0001BE28
	private void OnPlayerAnnouncementReceived(PlayerAnnouncementReceived message)
	{
		ChatMessage chatMessage = ChatMessage.CreateSystem(message.Message.message);
		this.AddChatMessage(chatMessage);
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x0001DC4E File Offset: 0x0001BE4E
	private void OnChatErrorMessageAddRequested(ChatErrorMessageAddRequested message)
	{
		this.AddChatMessage(ChatMessage.CreateSystem(StringUtils.WrapInColor(message.Content, "#e74c3c")));
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x0001DCCC File Offset: 0x0001BECC
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0001DCE4 File Offset: 0x0001BEE4
	protected override void __initializeRpcs()
	{
		base.__registerRpc(3638797367U, new NetworkBehaviour.RpcReceiveHandler(ChatManager.__rpc_handler_3638797367), "Client_SendChatMessageRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(846499610U, new NetworkBehaviour.RpcReceiveHandler(ChatManager.__rpc_handler_846499610), "Server_SendChatMessageRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x0001DD3C File Offset: 0x0001BF3C
	private static void __rpc_handler_3638797367(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool flag;
		reader.ReadValueSafe<bool>(out flag, default(FastBufferWriter.ForPrimitives));
		string content = null;
		if (flag)
		{
			reader.ReadValueSafe(out content, false);
		}
		bool isQuickChat;
		reader.ReadValueSafe<bool>(out isQuickChat, default(FastBufferWriter.ForPrimitives));
		bool isTeamChat;
		reader.ReadValueSafe<bool>(out isTeamChat, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((ChatManager)target).Client_SendChatMessageRpc(content, isQuickChat, isTeamChat, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x0001DE18 File Offset: 0x0001C018
	private static void __rpc_handler_846499610(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool flag;
		reader.ReadValueSafe<bool>(out flag, default(FastBufferWriter.ForPrimitives));
		ChatMessage chatMessage = null;
		if (flag)
		{
			reader.ReadValueSafe<ChatMessage>(out chatMessage, default(FastBufferWriter.ForNetworkSerializable));
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((ChatManager)target).Server_SendChatMessageRpc(chatMessage, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x0001DEC0 File Offset: 0x0001C0C0
	protected internal override string __getTypeName()
	{
		return "ChatManager";
	}

	// Token: 0x040004A4 RID: 1188
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040004A5 RID: 1189
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ChatManager");

	// Token: 0x040004A6 RID: 1190
	[Header("Settings")]
	[SerializeField]
	private int maxChatMessageLength = 128;

	// Token: 0x040004A7 RID: 1191
	[SerializeField]
	private int maxChatMessages = 100;

	// Token: 0x040004A8 RID: 1192
	[SerializeField]
	private SerializedDictionary<QuickChatCategory, QuickChat[]> quickChats = new SerializedDictionary<QuickChatCategory, QuickChat[]>();

	// Token: 0x040004A9 RID: 1193
	private readonly Debouncer quickChatTimeout = new Debouncer(5f);
}
