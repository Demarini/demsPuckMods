using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000449 RID: 1097
public readonly struct DisplayIndexChanged : IEquatable<DisplayIndexChanged>
{
	// Token: 0x060025F9 RID: 9721 RVA: 0x0006863B File Offset: 0x0006683B
	public DisplayIndexChanged(int OldValue, int NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005DE RID: 1502
	// (get) Token: 0x060025FA RID: 9722 RVA: 0x0006864B File Offset: 0x0006684B
	// (set) Token: 0x060025FB RID: 9723 RVA: 0x00068653 File Offset: 0x00066853
	public int OldValue { get; set; }

	// Token: 0x170005DF RID: 1503
	// (get) Token: 0x060025FC RID: 9724 RVA: 0x0006865C File Offset: 0x0006685C
	// (set) Token: 0x060025FD RID: 9725 RVA: 0x00068664 File Offset: 0x00066864
	public int NewValue { get; set; }

	// Token: 0x060025FE RID: 9726 RVA: 0x00068670 File Offset: 0x00066870
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DisplayIndexChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060025FF RID: 9727 RVA: 0x000686BC File Offset: 0x000668BC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002600 RID: 9728 RVA: 0x00068718 File Offset: 0x00066918
	[CompilerGenerated]
	public static bool operator !=(DisplayIndexChanged left, DisplayIndexChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002601 RID: 9729 RVA: 0x00068724 File Offset: 0x00066924
	[CompilerGenerated]
	public static bool operator ==(DisplayIndexChanged left, DisplayIndexChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002602 RID: 9730 RVA: 0x0006872E File Offset: 0x0006692E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002603 RID: 9731 RVA: 0x00068757 File Offset: 0x00066957
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is DisplayIndexChanged && this.Equals((DisplayIndexChanged)obj);
	}

	// Token: 0x06002604 RID: 9732 RVA: 0x0006876F File Offset: 0x0006696F
	[CompilerGenerated]
	public bool Equals(DisplayIndexChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002605 RID: 9733 RVA: 0x000687A1 File Offset: 0x000669A1
	[CompilerGenerated]
	public void Deconstruct(out int OldValue, out int NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
