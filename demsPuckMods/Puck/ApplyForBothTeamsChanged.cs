using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000443 RID: 1091
public readonly struct ApplyForBothTeamsChanged : IEquatable<ApplyForBothTeamsChanged>
{
	// Token: 0x060025AB RID: 9643 RVA: 0x00067D6B File Offset: 0x00065F6B
	public ApplyForBothTeamsChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005D2 RID: 1490
	// (get) Token: 0x060025AC RID: 9644 RVA: 0x00067D7B File Offset: 0x00065F7B
	// (set) Token: 0x060025AD RID: 9645 RVA: 0x00067D83 File Offset: 0x00065F83
	public bool OldValue { get; set; }

	// Token: 0x170005D3 RID: 1491
	// (get) Token: 0x060025AE RID: 9646 RVA: 0x00067D8C File Offset: 0x00065F8C
	// (set) Token: 0x060025AF RID: 9647 RVA: 0x00067D94 File Offset: 0x00065F94
	public bool NewValue { get; set; }

	// Token: 0x060025B0 RID: 9648 RVA: 0x00067DA0 File Offset: 0x00065FA0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ApplyForBothTeamsChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060025B1 RID: 9649 RVA: 0x00067DEC File Offset: 0x00065FEC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060025B2 RID: 9650 RVA: 0x00067E48 File Offset: 0x00066048
	[CompilerGenerated]
	public static bool operator !=(ApplyForBothTeamsChanged left, ApplyForBothTeamsChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060025B3 RID: 9651 RVA: 0x00067E54 File Offset: 0x00066054
	[CompilerGenerated]
	public static bool operator ==(ApplyForBothTeamsChanged left, ApplyForBothTeamsChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060025B4 RID: 9652 RVA: 0x00067E5E File Offset: 0x0006605E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060025B5 RID: 9653 RVA: 0x00067E87 File Offset: 0x00066087
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ApplyForBothTeamsChanged && this.Equals((ApplyForBothTeamsChanged)obj);
	}

	// Token: 0x060025B6 RID: 9654 RVA: 0x00067E9F File Offset: 0x0006609F
	[CompilerGenerated]
	public bool Equals(ApplyForBothTeamsChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060025B7 RID: 9655 RVA: 0x00067ED1 File Offset: 0x000660D1
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
