using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001C7 RID: 455
public readonly struct ChatMessageSendRequested : IEquatable<ChatMessageSendRequested>
{
	// Token: 0x06000D66 RID: 3430 RVA: 0x0001D04A File Offset: 0x0001B24A
	public ChatMessageSendRequested(string Content, bool IsTeamChat)
	{
		this.Content = Content;
		this.IsTeamChat = IsTeamChat;
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06000D67 RID: 3431 RVA: 0x0001D05A File Offset: 0x0001B25A
	// (set) Token: 0x06000D68 RID: 3432 RVA: 0x0001D062 File Offset: 0x0001B262
	public string Content { get; set; }

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0001D06B File Offset: 0x0001B26B
	// (set) Token: 0x06000D6A RID: 3434 RVA: 0x0001D073 File Offset: 0x0001B273
	public bool IsTeamChat { get; set; }

	// Token: 0x06000D6B RID: 3435 RVA: 0x0001D07C File Offset: 0x0001B27C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatMessageSendRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x0001D0C8 File Offset: 0x0001B2C8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Content = ");
		builder.Append(this.Content);
		builder.Append(", IsTeamChat = ");
		builder.Append(this.IsTeamChat.ToString());
		return true;
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x0001D116 File Offset: 0x0001B316
	[CompilerGenerated]
	public static bool operator !=(ChatMessageSendRequested left, ChatMessageSendRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x0001D122 File Offset: 0x0001B322
	[CompilerGenerated]
	public static bool operator ==(ChatMessageSendRequested left, ChatMessageSendRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x0001D12C File Offset: 0x0001B32C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Content>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsTeamChat>k__BackingField);
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x0001D155 File Offset: 0x0001B355
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ChatMessageSendRequested && this.Equals((ChatMessageSendRequested)obj);
	}

	// Token: 0x06000D71 RID: 3441 RVA: 0x0001D16D File Offset: 0x0001B36D
	[CompilerGenerated]
	public bool Equals(ChatMessageSendRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Content>k__BackingField, other.<Content>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsTeamChat>k__BackingField, other.<IsTeamChat>k__BackingField);
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x0001D19F File Offset: 0x0001B39F
	[CompilerGenerated]
	public void Deconstruct(out string Content, out bool IsTeamChat)
	{
		Content = this.Content;
		IsTeamChat = this.IsTeamChat;
	}
}
