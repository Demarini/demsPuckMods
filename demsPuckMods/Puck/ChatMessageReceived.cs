using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001C6 RID: 454
public readonly struct ChatMessageReceived : IServerEvent, IEquatable<ChatMessageReceived>
{
	// Token: 0x06000D5B RID: 3419 RVA: 0x0001CF6F File Offset: 0x0001B16F
	public ChatMessageReceived(ChatMessage ChatMessage)
	{
		this.ChatMessage = ChatMessage;
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0001CF78 File Offset: 0x0001B178
	// (set) Token: 0x06000D5D RID: 3421 RVA: 0x0001CF6F File Offset: 0x0001B16F
	public ChatMessage ChatMessage { get; set; }

	// Token: 0x06000D5E RID: 3422 RVA: 0x0001CF80 File Offset: 0x0001B180
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatMessageReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000D5F RID: 3423 RVA: 0x0001CFCC File Offset: 0x0001B1CC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ChatMessage = ");
		builder.Append(this.ChatMessage);
		return true;
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x0001CFE8 File Offset: 0x0001B1E8
	[CompilerGenerated]
	public static bool operator !=(ChatMessageReceived left, ChatMessageReceived right)
	{
		return !(left == right);
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x0001CFF4 File Offset: 0x0001B1F4
	[CompilerGenerated]
	public static bool operator ==(ChatMessageReceived left, ChatMessageReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x0001CFFE File Offset: 0x0001B1FE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ChatMessage>.Default.GetHashCode(this.<ChatMessage>k__BackingField);
	}

	// Token: 0x06000D63 RID: 3427 RVA: 0x0001D010 File Offset: 0x0001B210
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ChatMessageReceived && this.Equals((ChatMessageReceived)obj);
	}

	// Token: 0x06000D64 RID: 3428 RVA: 0x0001D028 File Offset: 0x0001B228
	[CompilerGenerated]
	public bool Equals(ChatMessageReceived other)
	{
		return EqualityComparer<ChatMessage>.Default.Equals(this.<ChatMessage>k__BackingField, other.<ChatMessage>k__BackingField);
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x0001D040 File Offset: 0x0001B240
	[CompilerGenerated]
	public void Deconstruct(out ChatMessage ChatMessage)
	{
		ChatMessage = this.ChatMessage;
	}
}
