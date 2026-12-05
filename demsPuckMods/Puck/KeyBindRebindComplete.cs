using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200028E RID: 654
public readonly struct KeyBindRebindComplete : IEquatable<KeyBindRebindComplete>
{
	// Token: 0x060014F4 RID: 5364 RVA: 0x00032256 File Offset: 0x00030456
	public KeyBindRebindComplete(string ActionName)
	{
		this.ActionName = ActionName;
	}

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x060014F5 RID: 5365 RVA: 0x0003225F File Offset: 0x0003045F
	// (set) Token: 0x060014F6 RID: 5366 RVA: 0x00032256 File Offset: 0x00030456
	public string ActionName { get; set; }

	// Token: 0x060014F7 RID: 5367 RVA: 0x00032268 File Offset: 0x00030468
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindRebindComplete");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x000322B4 File Offset: 0x000304B4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ActionName = ");
		builder.Append(this.ActionName);
		return true;
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x000322D0 File Offset: 0x000304D0
	[CompilerGenerated]
	public static bool operator !=(KeyBindRebindComplete left, KeyBindRebindComplete right)
	{
		return !(left == right);
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x000322DC File Offset: 0x000304DC
	[CompilerGenerated]
	public static bool operator ==(KeyBindRebindComplete left, KeyBindRebindComplete right)
	{
		return left.Equals(right);
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x000322E6 File Offset: 0x000304E6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ActionName>k__BackingField);
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x000322F8 File Offset: 0x000304F8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindRebindComplete && this.Equals((KeyBindRebindComplete)obj);
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x00032310 File Offset: 0x00030510
	[CompilerGenerated]
	public bool Equals(KeyBindRebindComplete other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ActionName>k__BackingField, other.<ActionName>k__BackingField);
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x00032328 File Offset: 0x00030528
	[CompilerGenerated]
	public void Deconstruct(out string ActionName)
	{
		ActionName = this.ActionName;
	}
}
