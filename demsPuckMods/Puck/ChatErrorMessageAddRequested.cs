using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001C8 RID: 456
public readonly struct ChatErrorMessageAddRequested : IEquatable<ChatErrorMessageAddRequested>
{
	// Token: 0x06000D73 RID: 3443 RVA: 0x0001D1B1 File Offset: 0x0001B3B1
	public ChatErrorMessageAddRequested(string Content)
	{
		this.Content = Content;
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0001D1BA File Offset: 0x0001B3BA
	// (set) Token: 0x06000D75 RID: 3445 RVA: 0x0001D1B1 File Offset: 0x0001B3B1
	public string Content { get; set; }

	// Token: 0x06000D76 RID: 3446 RVA: 0x0001D1C4 File Offset: 0x0001B3C4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatErrorMessageAddRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000D77 RID: 3447 RVA: 0x0001D210 File Offset: 0x0001B410
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Content = ");
		builder.Append(this.Content);
		return true;
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x0001D22C File Offset: 0x0001B42C
	[CompilerGenerated]
	public static bool operator !=(ChatErrorMessageAddRequested left, ChatErrorMessageAddRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000D79 RID: 3449 RVA: 0x0001D238 File Offset: 0x0001B438
	[CompilerGenerated]
	public static bool operator ==(ChatErrorMessageAddRequested left, ChatErrorMessageAddRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000D7A RID: 3450 RVA: 0x0001D242 File Offset: 0x0001B442
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Content>k__BackingField);
	}

	// Token: 0x06000D7B RID: 3451 RVA: 0x0001D254 File Offset: 0x0001B454
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ChatErrorMessageAddRequested && this.Equals((ChatErrorMessageAddRequested)obj);
	}

	// Token: 0x06000D7C RID: 3452 RVA: 0x0001D26C File Offset: 0x0001B46C
	[CompilerGenerated]
	public bool Equals(ChatErrorMessageAddRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Content>k__BackingField, other.<Content>k__BackingField);
	}

	// Token: 0x06000D7D RID: 3453 RVA: 0x0001D284 File Offset: 0x0001B484
	[CompilerGenerated]
	public void Deconstruct(out string Content)
	{
		Content = this.Content;
	}
}
