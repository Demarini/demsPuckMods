using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A5 RID: 1189
public readonly struct ShowPuckElevationChanged : IEquatable<ShowPuckElevationChanged>
{
	// Token: 0x06002A47 RID: 10823 RVA: 0x0006F4FF File Offset: 0x0006D6FF
	public ShowPuckElevationChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000667 RID: 1639
	// (get) Token: 0x06002A48 RID: 10824 RVA: 0x0006F50F File Offset: 0x0006D70F
	// (set) Token: 0x06002A49 RID: 10825 RVA: 0x0006F517 File Offset: 0x0006D717
	public bool OldValue { get; set; }

	// Token: 0x17000668 RID: 1640
	// (get) Token: 0x06002A4A RID: 10826 RVA: 0x0006F520 File Offset: 0x0006D720
	// (set) Token: 0x06002A4B RID: 10827 RVA: 0x0006F528 File Offset: 0x0006D728
	public bool NewValue { get; set; }

	// Token: 0x06002A4C RID: 10828 RVA: 0x0006F534 File Offset: 0x0006D734
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowPuckElevationChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A4D RID: 10829 RVA: 0x0006F580 File Offset: 0x0006D780
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A4E RID: 10830 RVA: 0x0006F5DC File Offset: 0x0006D7DC
	[CompilerGenerated]
	public static bool operator !=(ShowPuckElevationChanged left, ShowPuckElevationChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A4F RID: 10831 RVA: 0x0006F5E8 File Offset: 0x0006D7E8
	[CompilerGenerated]
	public static bool operator ==(ShowPuckElevationChanged left, ShowPuckElevationChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A50 RID: 10832 RVA: 0x0006F5F2 File Offset: 0x0006D7F2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A51 RID: 10833 RVA: 0x0006F61B File Offset: 0x0006D81B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowPuckElevationChanged && this.Equals((ShowPuckElevationChanged)obj);
	}

	// Token: 0x06002A52 RID: 10834 RVA: 0x0006F633 File Offset: 0x0006D833
	[CompilerGenerated]
	public bool Equals(ShowPuckElevationChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A53 RID: 10835 RVA: 0x0006F665 File Offset: 0x0006D865
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
