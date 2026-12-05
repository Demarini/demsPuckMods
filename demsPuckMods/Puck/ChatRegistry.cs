using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020001CD RID: 461
public static class ChatRegistry
{
	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0001E225 File Offset: 0x0001C425
	public static IReadOnlyList<ChatMessage> ChatMessages
	{
		get
		{
			return ChatRegistry.chatMessages;
		}
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0001E22C File Offset: 0x0001C42C
	// (set) Token: 0x06000DAE RID: 3502 RVA: 0x0001E233 File Offset: 0x0001C433
	[AutoStaticsCleanup]
	public static QuickChatCategory? OpenQuickChatCategory { get; private set; }

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x06000DAF RID: 3503 RVA: 0x0001E23B File Offset: 0x0001C43B
	// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x0001E242 File Offset: 0x0001C442
	[AutoStaticsCleanup]
	public static IReadOnlyList<QuickChat> OpenQuickChats { get; private set; } = Array.Empty<QuickChat>();

	// Token: 0x06000DB1 RID: 3505 RVA: 0x0001E24A File Offset: 0x0001C44A
	public static void Add(ChatMessage chatMessage)
	{
		ChatRegistry.chatMessages.Add(chatMessage);
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x0001E258 File Offset: 0x0001C458
	public static void Remove(ChatMessage chatMessage)
	{
		for (int i = 0; i < ChatRegistry.chatMessages.Count; i++)
		{
			if (ChatRegistry.chatMessages[i] == chatMessage)
			{
				ChatRegistry.chatMessages.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x0001E294 File Offset: 0x0001C494
	public static void Clear()
	{
		ChatRegistry.chatMessages.Clear();
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x0001E2A0 File Offset: 0x0001C4A0
	public static void OpenQuickChat(QuickChatCategory category, QuickChat[] quickChats)
	{
		ChatRegistry.OpenQuickChatCategory = new QuickChatCategory?(category);
		ChatRegistry.OpenQuickChats = quickChats;
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x0001E2B4 File Offset: 0x0001C4B4
	public static void CloseQuickChat()
	{
		ChatRegistry.OpenQuickChatCategory = null;
		ChatRegistry.OpenQuickChats = Array.Empty<QuickChat>();
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x0001E2DC File Offset: 0x0001C4DC
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		ChatRegistry.chatMessages.Clear();
		ChatRegistry.OpenQuickChatCategory = null;
		ChatRegistry.OpenQuickChats = Array.Empty<QuickChat>();
	}

	// Token: 0x040004B6 RID: 1206
	[AutoStaticsCleanup]
	private static readonly List<ChatMessage> chatMessages = new List<ChatMessage>();

	// Token: 0x040004B9 RID: 1209
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(ChatRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "ChatRegistry");
}
