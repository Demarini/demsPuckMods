using System;
using System.Collections.Generic;
using System.Text;
using AYellowpaper.SerializedCollections;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChatManager : NetworkBehaviourSingleton<ChatManager>
{
	private readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ChatManager");

	[Header("Settings")]
	[SerializeField]
	private int maxChatMessageLength = 128;

	[SerializeField]
	private int maxChatMessages = 100;

	[SerializeField]
	private SerializedDictionary<QuickChatCategory, QuickChat[]> quickChats = new SerializedDictionary<QuickChatCategory, QuickChat[]>();

	private readonly Debouncer quickChatTimeout = new Debouncer(5f, Clock.App);

	public void AddChatMessage(ChatMessage chatMessage)
	{
		if (ChatRegistry.ChatMessages.Count >= maxChatMessages)
		{
			RemoveChatMessage(ChatRegistry.ChatMessages[0]);
		}
		ChatRegistry.Add(chatMessage);
		EventManager.Trigger(new ChatMessageAdded(chatMessage));
	}

	public void RemoveChatMessage(ChatMessage chatMessage)
	{
		ChatRegistry.Remove(chatMessage);
		EventManager.Trigger(new ChatMessageRemoved(chatMessage));
	}

	public void ClearChatMessages()
	{
		ChatRegistry.Clear();
		EventManager.Trigger<ChatMessagesCleared>();
	}

	private string ParseChatMessageContent(string content)
	{
		content = StringUtils.FlattenToSingleLine(content).Trim();
		if (content.Length > maxChatMessageLength)
		{
			content = content.Substring(0, maxChatMessageLength);
		}
		return content;
	}

	private void OpenQuickChat(QuickChatCategory category)
	{
		if (!quickChats.ContainsKey(category))
		{
			CloseQuickChat();
			return;
		}
		ChatRegistry.OpenQuickChat(category, quickChats[category]);
		EventManager.Trigger(new QuickChatEnabled(category, quickChats[category]));
	}

	private void CloseQuickChat()
	{
		ChatRegistry.CloseQuickChat();
		EventManager.Trigger<QuickChatDisabled>();
	}

	private void Client_SendChatMessage(string content, bool isQuickChat, bool isTeamChat)
	{
		content = ParseChatMessageContent(content);
		if (!string.IsNullOrEmpty(content))
		{
			Client_SendChatMessageRpc(content, isQuickChat, isTeamChat);
		}
	}

	private void Client_QuickChatAction(int index)
	{
		if (!InputUtils.IsGameplayInputAllowed())
		{
			return;
		}
		QuickChatCategory? openQuickChatCategory = ChatRegistry.OpenQuickChatCategory;
		if (openQuickChatCategory.HasValue)
		{
			QuickChatCategory valueOrDefault = openQuickChatCategory.GetValueOrDefault();
			if (index >= 0 && index < quickChats[valueOrDefault].Length)
			{
				QuickChat quickChat = quickChats[valueOrDefault][index];
				CloseQuickChat();
				Client_SendChatMessageRpc(quickChat.Content, isQuickChat: true, quickChat.IsTeamChat);
			}
		}
		else if (Enum.IsDefined(typeof(QuickChatCategory), index))
		{
			OpenQuickChat((QuickChatCategory)index);
			quickChatTimeout.Run(CloseQuickChat);
		}
	}

	[Rpc(SendTo.Server, DeferLocal = true)]
	private void Client_SendChatMessageRpc(string content, bool isQuickChat, bool isTeamChat, RpcParams rpcParams = default(RpcParams))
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
			FastBufferWriter bufferWriter = __beginSendRpc(3638797367u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			bool value = content != null;
			bufferWriter.WriteValueSafe(in value, default(FastBufferWriter.ForPrimitives));
			if (value)
			{
				bufferWriter.WriteValueSafe(content);
			}
			bufferWriter.WriteValueSafe(in isQuickChat, default(FastBufferWriter.ForPrimitives));
			bufferWriter.WriteValueSafe(in isTeamChat, default(FastBufferWriter.ForPrimitives));
			__endSendRpc(ref bufferWriter, 3638797367u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			return;
		}
		__rpc_exec_stage = __RpcExecStage.Send;
		content = ParseChatMessageContent(content.ToString());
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
			Server_SendChatMessage("Chat timeout", "#e74c3c", senderClientId);
			return;
		}
		component.Server_ConsumeChatTicket();
		Logger.Info($"Received chat message from player {component.Username} ({senderClientId}): {content}");
		if (content[0] == '/')
		{
			EventManager.Trigger(ChatUtils.ParseCommand(senderClientId, content.ToString()));
			return;
		}
		if (component.IsMuted)
		{
			Server_SendChatMessage("Chat disabled", "#e74c3c", senderClientId);
			return;
		}
		EventManager.Trigger(new ChatMessageReceived(new ChatMessage
		{
			SteamID = component.SteamId,
			Username = component.Username,
			Number = component.Number,
			Team = component.Team,
			Content = content,
			Timestamp = TimeUtils.GetTimestamp(),
			IsQuickChat = isQuickChat,
			IsTeamChat = isTeamChat,
			IsSystem = false
		}));
	}

	public void Server_SendChatMessage(ChatMessage chatMessage, params ulong[] clientIds)
	{
		if (base.IsSpawned)
		{
			Server_SendChatMessageRpc(chatMessage, base.RpcTarget.Group(clientIds, RpcTargetUse.Temp));
		}
	}

	public void Server_SendChatMessage(string content, string color, params ulong[] clientIds)
	{
		ChatMessage chatMessage = ChatMessage.CreateSystem(StringUtils.WrapInColor(content, color));
		Server_SendChatMessage(chatMessage, clientIds);
	}

	public void Server_SendErrorMessage(string content, ulong clientId)
	{
		Server_SendChatMessage(content, "#e74c3c", clientId);
	}

	public void Server_SendChunkedChatMessage(List<string> lines, string color, ulong clientId)
	{
		int byteCount = Encoding.UTF8.GetByteCount(StringUtils.WrapInColor(string.Empty, color));
		foreach (string item in StringUtils.ChunkLinesByByteBudget(lines, 509 - byteCount))
		{
			Server_SendChatMessage(item, color, clientId);
		}
	}

	public void Server_BroadcastChatMessage(ChatMessage chatMessage)
	{
		if (base.IsSpawned)
		{
			Server_SendChatMessageRpc(chatMessage, base.RpcTarget.Everyone);
		}
	}

	public void Server_BroadcastChatMessage(string content, string color = null)
	{
		ChatMessage chatMessage = ChatMessage.CreateSystem((color == null) ? content : StringUtils.WrapInColor(content, color));
		Server_BroadcastChatMessage(chatMessage);
	}

	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_SendChatMessageRpc(ChatMessage chatMessage, RpcParams rpcParams = default(RpcParams))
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
			FastBufferWriter bufferWriter = __beginSendRpc(846499610u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			bool value = chatMessage != null;
			bufferWriter.WriteValueSafe(in value, default(FastBufferWriter.ForPrimitives));
			if (value)
			{
				bufferWriter.WriteValueSafe(in chatMessage, default(FastBufferWriter.ForNetworkSerializable));
			}
			__endSendRpc(ref bufferWriter, 846499610u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (!IsFromMutedPlayer(chatMessage))
			{
				AddChatMessage(chatMessage);
			}
		}
	}

	private static bool IsFromMutedPlayer(ChatMessage chatMessage)
	{
		FixedString32Bytes? steamID = chatMessage.SteamID;
		if (steamID.HasValue)
		{
			return MuteListManager.IsMuted(steamID.GetValueOrDefault().ToString());
		}
		return false;
	}

	public override void Awake()
	{
		base.Awake();
		ChatRegistry.Clear();
		ChatRegistry.CloseQuickChat();
		InputManager.QuickChat1Action.performed += OnQuickChatAction1Performed;
		InputManager.QuickChat2Action.performed += OnQuickChatAction2Performed;
		InputManager.QuickChat3Action.performed += OnQuickChatAction3Performed;
		InputManager.QuickChat4Action.performed += OnQuickChatAction4Performed;
		InputManager.QuickChat5Action.performed += OnQuickChatAction5Performed;
		eventListener.Subscribe<ChatMessageSendRequested>(OnChatMessageSendRequested);
		eventListener.Subscribe<QuickChatCancelRequested>(OnQuickChatCancelRequested);
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
		eventListener.Subscribe<ChatMessageReceived>(OnChatMessageReceived);
		eventListener.Subscribe<PlayerAnnouncementReceived>(OnPlayerAnnouncementReceived);
		eventListener.Subscribe<ChatErrorMessageAddRequested>(OnChatErrorMessageAddRequested);
	}

	public override void OnDestroy()
	{
		InputManager.QuickChat1Action.performed -= OnQuickChatAction1Performed;
		InputManager.QuickChat2Action.performed -= OnQuickChatAction2Performed;
		InputManager.QuickChat3Action.performed -= OnQuickChatAction3Performed;
		InputManager.QuickChat4Action.performed -= OnQuickChatAction4Performed;
		InputManager.QuickChat5Action.performed -= OnQuickChatAction5Performed;
		eventListener.Dispose();
		base.OnDestroy();
	}

	private void OnQuickChatAction1Performed(InputAction.CallbackContext context)
	{
		Client_QuickChatAction(0);
	}

	private void OnQuickChatAction2Performed(InputAction.CallbackContext context)
	{
		Client_QuickChatAction(1);
	}

	private void OnQuickChatAction3Performed(InputAction.CallbackContext context)
	{
		Client_QuickChatAction(2);
	}

	private void OnQuickChatAction4Performed(InputAction.CallbackContext context)
	{
		Client_QuickChatAction(3);
	}

	private void OnQuickChatAction5Performed(InputAction.CallbackContext context)
	{
		Client_QuickChatAction(4);
	}

	private void OnChatMessageSendRequested(ChatMessageSendRequested message)
	{
		bool isTeamChat = message.IsTeamChat;
		Client_SendChatMessage(message.Content, isQuickChat: false, isTeamChat);
	}

	private void OnQuickChatCancelRequested(QuickChatCancelRequested message)
	{
		CloseQuickChat();
	}

	private void OnClientStopped(ClientStopped message)
	{
		ClearChatMessages();
		quickChatTimeout.Cancel();
		CloseQuickChat();
	}

	private void OnChatMessageReceived(ChatMessageReceived message)
	{
		ChatMessage chatMessage = message.ChatMessage;
		if (chatMessage.IsTeamChat)
		{
			if (!chatMessage.Team.HasValue)
			{
				return;
			}
			List<ulong> list = new List<ulong>();
			if (chatMessage.Team.Value == PlayerTeam.Spectator || chatMessage.Team.Value == PlayerTeam.None)
			{
				list.AddRange(PlayerRegistry.GetPlayersByTeams(new PlayerTeam[2]
				{
					PlayerTeam.None,
					PlayerTeam.Spectator
				}).ConvertAll((Player player) => player.OwnerClientId));
			}
			else
			{
				list.AddRange(PlayerRegistry.GetPlayersByTeam(chatMessage.Team.Value).ConvertAll((Player player) => player.OwnerClientId));
			}
			Server_SendChatMessage(chatMessage, list.ToArray());
		}
		else
		{
			Server_BroadcastChatMessage(chatMessage);
		}
	}

	private void OnPlayerAnnouncementReceived(PlayerAnnouncementReceived message)
	{
		ChatMessage chatMessage = ChatMessage.CreateSystem(message.Message.message);
		AddChatMessage(chatMessage);
	}

	private void OnChatErrorMessageAddRequested(ChatErrorMessageAddRequested message)
	{
		AddChatMessage(ChatMessage.CreateSystem(StringUtils.WrapInColor(message.Content, "#e74c3c")));
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(3638797367u, __rpc_handler_3638797367, "Client_SendChatMessageRpc", RpcInvokePermission.Everyone);
		__registerRpc(846499610u, __rpc_handler_846499610, "Server_SendChatMessageRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_3638797367(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out bool value, default(FastBufferWriter.ForPrimitives));
			string s = null;
			if (value)
			{
				reader.ReadValueSafe(out s, false);
			}
			reader.ReadValueSafe(out bool value2, default(FastBufferWriter.ForPrimitives));
			reader.ReadValueSafe(out bool value3, default(FastBufferWriter.ForPrimitives));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((ChatManager)target).Client_SendChatMessageRpc(s, value2, value3, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_846499610(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out bool value, default(FastBufferWriter.ForPrimitives));
			ChatMessage value2 = null;
			if (value)
			{
				reader.ReadValueSafe(out value2, default(FastBufferWriter.ForNetworkSerializable));
			}
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((ChatManager)target).Server_SendChatMessageRpc(value2, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "ChatManager";
	}
}
