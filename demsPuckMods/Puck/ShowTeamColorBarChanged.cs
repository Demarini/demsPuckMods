using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A8 RID: 1192
public readonly struct ShowTeamColorBarChanged : IEquatable<ShowTeamColorBarChanged>
{
	// Token: 0x06002A6E RID: 10862 RVA: 0x0006F967 File Offset: 0x0006DB67
	public ShowTeamColorBarChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700066D RID: 1645
	// (get) Token: 0x06002A6F RID: 10863 RVA: 0x0006F977 File Offset: 0x0006DB77
	// (set) Token: 0x06002A70 RID: 10864 RVA: 0x0006F97F File Offset: 0x0006DB7F
	public bool OldValue { get; set; }

	// Token: 0x1700066E RID: 1646
	// (get) Token: 0x06002A71 RID: 10865 RVA: 0x0006F988 File Offset: 0x0006DB88
	// (set) Token: 0x06002A72 RID: 10866 RVA: 0x0006F990 File Offset: 0x0006DB90
	public bool NewValue { get; set; }

	// Token: 0x06002A73 RID: 10867 RVA: 0x0006F99C File Offset: 0x0006DB9C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowTeamColorBarChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A74 RID: 10868 RVA: 0x0006F9E8 File Offset: 0x0006DBE8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A75 RID: 10869 RVA: 0x0006FA44 File Offset: 0x0006DC44
	[CompilerGenerated]
	public static bool operator !=(ShowTeamColorBarChanged left, ShowTeamColorBarChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A76 RID: 10870 RVA: 0x0006FA50 File Offset: 0x0006DC50
	[CompilerGenerated]
	public static bool operator ==(ShowTeamColorBarChanged left, ShowTeamColorBarChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A77 RID: 10871 RVA: 0x0006FA5A File Offset: 0x0006DC5A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A78 RID: 10872 RVA: 0x0006FA83 File Offset: 0x0006DC83
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowTeamColorBarChanged && this.Equals((ShowTeamColorBarChanged)obj);
	}

	// Token: 0x06002A79 RID: 10873 RVA: 0x0006FA9B File Offset: 0x0006DC9B
	[CompilerGenerated]
	public bool Equals(ShowTeamColorBarChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A7A RID: 10874 RVA: 0x0006FACD File Offset: 0x0006DCCD
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
