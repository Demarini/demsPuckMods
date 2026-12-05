using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001C1 RID: 449
public readonly struct ChatMessageRemoved : IEquatable<ChatMessageRemoved>
{
	// Token: 0x06000D34 RID: 3380 RVA: 0x0001CB4E File Offset: 0x0001AD4E
	public ChatMessageRemoved(ChatMessage ChatMessage)
	{
		this.ChatMessage = ChatMessage;
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06000D35 RID: 3381 RVA: 0x0001CB57 File Offset: 0x0001AD57
	// (set) Token: 0x06000D36 RID: 3382 RVA: 0x0001CB4E File Offset: 0x0001AD4E
	public ChatMessage ChatMessage { get; set; }

	// Token: 0x06000D37 RID: 3383 RVA: 0x0001CB60 File Offset: 0x0001AD60
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatMessageRemoved");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x0001CBAC File Offset: 0x0001ADAC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ChatMessage = ");
		builder.Append(this.ChatMessage);
		return true;
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x0001CBC8 File Offset: 0x0001ADC8
	[CompilerGenerated]
	public static bool operator !=(ChatMessageRemoved left, ChatMessageRemoved right)
	{
		return !(left == right);
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x0001CBD4 File Offset: 0x0001ADD4
	[CompilerGenerated]
	public static bool operator ==(ChatMessageRemoved left, ChatMessageRemoved right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x0001CBDE File Offset: 0x0001ADDE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ChatMessage>.Default.GetHashCode(this.<ChatMessage>k__BackingField);
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x0001CBF0 File Offset: 0x0001ADF0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ChatMessageRemoved && this.Equals((ChatMessageRemoved)obj);
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x0001CC08 File Offset: 0x0001AE08
	[CompilerGenerated]
	public bool Equals(ChatMessageRemoved other)
	{
		return EqualityComparer<ChatMessage>.Default.Equals(this.<ChatMessage>k__BackingField, other.<ChatMessage>k__BackingField);
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x0001CC20 File Offset: 0x0001AE20
	[CompilerGenerated]
	public void Deconstruct(out ChatMessage ChatMessage)
	{
		ChatMessage = this.ChatMessage;
	}
}
