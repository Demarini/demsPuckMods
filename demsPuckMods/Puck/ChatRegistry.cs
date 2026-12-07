using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ChatRegistry
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<ChatMessage> chatMessages = new List<ChatMessage>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		chatMessages.Clear();
		OpenQuickChatCategory = null;
		OpenQuickChats = Array.Empty<QuickChat>();
	}, "ChatRegistry");

	public static IReadOnlyList<ChatMessage> ChatMessages => chatMessages;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static QuickChatCategory? OpenQuickChatCategory { get; private set; }

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static IReadOnlyList<QuickChat> OpenQuickChats { get; private set; } = Array.Empty<QuickChat>();

	public static void Add(ChatMessage chatMessage)
	{
		chatMessages.Add(chatMessage);
	}

	public static void Remove(ChatMessage chatMessage)
	{
		for (int i = 0; i < chatMessages.Count; i++)
		{
			if (chatMessages[i] == chatMessage)
			{
				chatMessages.RemoveAt(i);
				break;
			}
		}
	}

	public static void Clear()
	{
		chatMessages.Clear();
	}

	public static void OpenQuickChat(QuickChatCategory category, QuickChat[] quickChats)
	{
		OpenQuickChatCategory = category;
		OpenQuickChats = quickChats;
	}

	public static void CloseQuickChat()
	{
		OpenQuickChatCategory = null;
		OpenQuickChats = Array.Empty<QuickChat>();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		chatMessages.Clear();
		OpenQuickChatCategory = null;
		OpenQuickChats = Array.Empty<QuickChat>();
	}
}
