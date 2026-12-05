using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A6 RID: 1190
public readonly struct ShowPuckOutlineChanged : IEquatable<ShowPuckOutlineChanged>
{
	// Token: 0x06002A54 RID: 10836 RVA: 0x0006F677 File Offset: 0x0006D877
	public ShowPuckOutlineChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000669 RID: 1641
	// (get) Token: 0x06002A55 RID: 10837 RVA: 0x0006F687 File Offset: 0x0006D887
	// (set) Token: 0x06002A56 RID: 10838 RVA: 0x0006F68F File Offset: 0x0006D88F
	public bool OldValue { get; set; }

	// Token: 0x1700066A RID: 1642
	// (get) Token: 0x06002A57 RID: 10839 RVA: 0x0006F698 File Offset: 0x0006D898
	// (set) Token: 0x06002A58 RID: 10840 RVA: 0x0006F6A0 File Offset: 0x0006D8A0
	public bool NewValue { get; set; }

	// Token: 0x06002A59 RID: 10841 RVA: 0x0006F6AC File Offset: 0x0006D8AC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowPuckOutlineChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A5A RID: 10842 RVA: 0x0006F6F8 File Offset: 0x0006D8F8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A5B RID: 10843 RVA: 0x0006F754 File Offset: 0x0006D954
	[CompilerGenerated]
	public static bool operator !=(ShowPuckOutlineChanged left, ShowPuckOutlineChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A5C RID: 10844 RVA: 0x0006F760 File Offset: 0x0006D960
	[CompilerGenerated]
	public static bool operator ==(ShowPuckOutlineChanged left, ShowPuckOutlineChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A5D RID: 10845 RVA: 0x0006F76A File Offset: 0x0006D96A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A5E RID: 10846 RVA: 0x0006F793 File Offset: 0x0006D993
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowPuckOutlineChanged && this.Equals((ShowPuckOutlineChanged)obj);
	}

	// Token: 0x06002A5F RID: 10847 RVA: 0x0006F7AB File Offset: 0x0006D9AB
	[CompilerGenerated]
	public bool Equals(ShowPuckOutlineChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A60 RID: 10848 RVA: 0x0006F7DD File Offset: 0x0006D9DD
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
