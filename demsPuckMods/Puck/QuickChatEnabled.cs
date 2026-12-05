using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001C3 RID: 451
public readonly struct QuickChatEnabled : IEquatable<QuickChatEnabled>
{
	// Token: 0x06000D3F RID: 3391 RVA: 0x0001CC2A File Offset: 0x0001AE2A
	public QuickChatEnabled(QuickChatCategory Category, QuickChat[] QuickChats)
	{
		this.Category = Category;
		this.QuickChats = QuickChats;
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x06000D40 RID: 3392 RVA: 0x0001CC3A File Offset: 0x0001AE3A
	// (set) Token: 0x06000D41 RID: 3393 RVA: 0x0001CC42 File Offset: 0x0001AE42
	public QuickChatCategory Category { get; set; }

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0001CC4B File Offset: 0x0001AE4B
	// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0001CC53 File Offset: 0x0001AE53
	public QuickChat[] QuickChats { get; set; }

	// Token: 0x06000D44 RID: 3396 RVA: 0x0001CC5C File Offset: 0x0001AE5C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("QuickChatEnabled");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x0001CCA8 File Offset: 0x0001AEA8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Category = ");
		builder.Append(this.Category.ToString());
		builder.Append(", QuickChats = ");
		builder.Append(this.QuickChats);
		return true;
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x0001CCF6 File Offset: 0x0001AEF6
	[CompilerGenerated]
	public static bool operator !=(QuickChatEnabled left, QuickChatEnabled right)
	{
		return !(left == right);
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x0001CD02 File Offset: 0x0001AF02
	[CompilerGenerated]
	public static bool operator ==(QuickChatEnabled left, QuickChatEnabled right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x0001CD0C File Offset: 0x0001AF0C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<QuickChatCategory>.Default.GetHashCode(this.<Category>k__BackingField) * -1521134295 + EqualityComparer<QuickChat[]>.Default.GetHashCode(this.<QuickChats>k__BackingField);
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x0001CD35 File Offset: 0x0001AF35
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is QuickChatEnabled && this.Equals((QuickChatEnabled)obj);
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x0001CD4D File Offset: 0x0001AF4D
	[CompilerGenerated]
	public bool Equals(QuickChatEnabled other)
	{
		return EqualityComparer<QuickChatCategory>.Default.Equals(this.<Category>k__BackingField, other.<Category>k__BackingField) && EqualityComparer<QuickChat[]>.Default.Equals(this.<QuickChats>k__BackingField, other.<QuickChats>k__BackingField);
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x0001CD7F File Offset: 0x0001AF7F
	[CompilerGenerated]
	public void Deconstruct(out QuickChatCategory Category, out QuickChat[] QuickChats)
	{
		Category = this.Category;
		QuickChats = this.QuickChats;
	}
}
