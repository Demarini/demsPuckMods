using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A7 RID: 1191
public readonly struct ShowPuckSilhouetteChanged : IEquatable<ShowPuckSilhouetteChanged>
{
	// Token: 0x06002A61 RID: 10849 RVA: 0x0006F7EF File Offset: 0x0006D9EF
	public ShowPuckSilhouetteChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700066B RID: 1643
	// (get) Token: 0x06002A62 RID: 10850 RVA: 0x0006F7FF File Offset: 0x0006D9FF
	// (set) Token: 0x06002A63 RID: 10851 RVA: 0x0006F807 File Offset: 0x0006DA07
	public bool OldValue { get; set; }

	// Token: 0x1700066C RID: 1644
	// (get) Token: 0x06002A64 RID: 10852 RVA: 0x0006F810 File Offset: 0x0006DA10
	// (set) Token: 0x06002A65 RID: 10853 RVA: 0x0006F818 File Offset: 0x0006DA18
	public bool NewValue { get; set; }

	// Token: 0x06002A66 RID: 10854 RVA: 0x0006F824 File Offset: 0x0006DA24
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowPuckSilhouetteChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A67 RID: 10855 RVA: 0x0006F870 File Offset: 0x0006DA70
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A68 RID: 10856 RVA: 0x0006F8CC File Offset: 0x0006DACC
	[CompilerGenerated]
	public static bool operator !=(ShowPuckSilhouetteChanged left, ShowPuckSilhouetteChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A69 RID: 10857 RVA: 0x0006F8D8 File Offset: 0x0006DAD8
	[CompilerGenerated]
	public static bool operator ==(ShowPuckSilhouetteChanged left, ShowPuckSilhouetteChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A6A RID: 10858 RVA: 0x0006F8E2 File Offset: 0x0006DAE2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A6B RID: 10859 RVA: 0x0006F90B File Offset: 0x0006DB0B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowPuckSilhouetteChanged && this.Equals((ShowPuckSilhouetteChanged)obj);
	}

	// Token: 0x06002A6C RID: 10860 RVA: 0x0006F923 File Offset: 0x0006DB23
	[CompilerGenerated]
	public bool Equals(ShowPuckSilhouetteChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A6D RID: 10861 RVA: 0x0006F955 File Offset: 0x0006DB55
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
