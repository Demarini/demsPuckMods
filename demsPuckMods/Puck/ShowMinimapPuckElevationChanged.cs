using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A2 RID: 1186
public readonly struct ShowMinimapPuckElevationChanged : IEquatable<ShowMinimapPuckElevationChanged>
{
	// Token: 0x06002A20 RID: 10784 RVA: 0x0006F097 File Offset: 0x0006D297
	public ShowMinimapPuckElevationChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000661 RID: 1633
	// (get) Token: 0x06002A21 RID: 10785 RVA: 0x0006F0A7 File Offset: 0x0006D2A7
	// (set) Token: 0x06002A22 RID: 10786 RVA: 0x0006F0AF File Offset: 0x0006D2AF
	public bool OldValue { get; set; }

	// Token: 0x17000662 RID: 1634
	// (get) Token: 0x06002A23 RID: 10787 RVA: 0x0006F0B8 File Offset: 0x0006D2B8
	// (set) Token: 0x06002A24 RID: 10788 RVA: 0x0006F0C0 File Offset: 0x0006D2C0
	public bool NewValue { get; set; }

	// Token: 0x06002A25 RID: 10789 RVA: 0x0006F0CC File Offset: 0x0006D2CC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowMinimapPuckElevationChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A26 RID: 10790 RVA: 0x0006F118 File Offset: 0x0006D318
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A27 RID: 10791 RVA: 0x0006F174 File Offset: 0x0006D374
	[CompilerGenerated]
	public static bool operator !=(ShowMinimapPuckElevationChanged left, ShowMinimapPuckElevationChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A28 RID: 10792 RVA: 0x0006F180 File Offset: 0x0006D380
	[CompilerGenerated]
	public static bool operator ==(ShowMinimapPuckElevationChanged left, ShowMinimapPuckElevationChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A29 RID: 10793 RVA: 0x0006F18A File Offset: 0x0006D38A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A2A RID: 10794 RVA: 0x0006F1B3 File Offset: 0x0006D3B3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowMinimapPuckElevationChanged && this.Equals((ShowMinimapPuckElevationChanged)obj);
	}

	// Token: 0x06002A2B RID: 10795 RVA: 0x0006F1CB File Offset: 0x0006D3CB
	[CompilerGenerated]
	public bool Equals(ShowMinimapPuckElevationChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A2C RID: 10796 RVA: 0x0006F1FD File Offset: 0x0006D3FD
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
