using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001C0 RID: 448
public readonly struct ChatMessageAdded : IEquatable<ChatMessageAdded>
{
	// Token: 0x06000D29 RID: 3369 RVA: 0x0001CA73 File Offset: 0x0001AC73
	public ChatMessageAdded(ChatMessage ChatMessage)
	{
		this.ChatMessage = ChatMessage;
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0001CA7C File Offset: 0x0001AC7C
	// (set) Token: 0x06000D2B RID: 3371 RVA: 0x0001CA73 File Offset: 0x0001AC73
	public ChatMessage ChatMessage { get; set; }

	// Token: 0x06000D2C RID: 3372 RVA: 0x0001CA84 File Offset: 0x0001AC84
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatMessageAdded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000D2D RID: 3373 RVA: 0x0001CAD0 File Offset: 0x0001ACD0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ChatMessage = ");
		builder.Append(this.ChatMessage);
		return true;
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x0001CAEC File Offset: 0x0001ACEC
	[CompilerGenerated]
	public static bool operator !=(ChatMessageAdded left, ChatMessageAdded right)
	{
		return !(left == right);
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x0001CAF8 File Offset: 0x0001ACF8
	[CompilerGenerated]
	public static bool operator ==(ChatMessageAdded left, ChatMessageAdded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x0001CB02 File Offset: 0x0001AD02
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ChatMessage>.Default.GetHashCode(this.<ChatMessage>k__BackingField);
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x0001CB14 File Offset: 0x0001AD14
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ChatMessageAdded && this.Equals((ChatMessageAdded)obj);
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x0001CB2C File Offset: 0x0001AD2C
	[CompilerGenerated]
	public bool Equals(ChatMessageAdded other)
	{
		return EqualityComparer<ChatMessage>.Default.Equals(this.<ChatMessage>k__BackingField, other.<ChatMessage>k__BackingField);
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x0001CB44 File Offset: 0x0001AD44
	[CompilerGenerated]
	public void Deconstruct(out ChatMessage ChatMessage)
	{
		ChatMessage = this.ChatMessage;
	}
}
