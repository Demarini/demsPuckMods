using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004AB RID: 1195
public readonly struct StickSkinIDChanged : IEquatable<StickSkinIDChanged>
{
	// Token: 0x06002A9D RID: 10909 RVA: 0x0006FFD8 File Offset: 0x0006E1D8
	public StickSkinIDChanged(PlayerTeam Team, PlayerRole Role, int OldValue, int NewValue)
	{
		this.Team = Team;
		this.Role = Role;
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000677 RID: 1655
	// (get) Token: 0x06002A9E RID: 10910 RVA: 0x0006FFF7 File Offset: 0x0006E1F7
	// (set) Token: 0x06002A9F RID: 10911 RVA: 0x0006FFFF File Offset: 0x0006E1FF
	public PlayerTeam Team { get; set; }

	// Token: 0x17000678 RID: 1656
	// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x00070008 File Offset: 0x0006E208
	// (set) Token: 0x06002AA1 RID: 10913 RVA: 0x00070010 File Offset: 0x0006E210
	public PlayerRole Role { get; set; }

	// Token: 0x17000679 RID: 1657
	// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x00070019 File Offset: 0x0006E219
	// (set) Token: 0x06002AA3 RID: 10915 RVA: 0x00070021 File Offset: 0x0006E221
	public int OldValue { get; set; }

	// Token: 0x1700067A RID: 1658
	// (get) Token: 0x06002AA4 RID: 10916 RVA: 0x0007002A File Offset: 0x0006E22A
	// (set) Token: 0x06002AA5 RID: 10917 RVA: 0x00070032 File Offset: 0x0006E232
	public int NewValue { get; set; }

	// Token: 0x06002AA6 RID: 10918 RVA: 0x0007003C File Offset: 0x0006E23C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StickSkinIDChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002AA7 RID: 10919 RVA: 0x00070088 File Offset: 0x0006E288
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Team = ");
		builder.Append(this.Team.ToString());
		builder.Append(", Role = ");
		builder.Append(this.Role.ToString());
		builder.Append(", OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002AA8 RID: 10920 RVA: 0x00070132 File Offset: 0x0006E332
	[CompilerGenerated]
	public static bool operator !=(StickSkinIDChanged left, StickSkinIDChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002AA9 RID: 10921 RVA: 0x0007013E File Offset: 0x0006E33E
	[CompilerGenerated]
	public static bool operator ==(StickSkinIDChanged left, StickSkinIDChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002AAA RID: 10922 RVA: 0x00070148 File Offset: 0x0006E348
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField) * -1521134295 + EqualityComparer<PlayerRole>.Default.GetHashCode(this.<Role>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002AAB RID: 10923 RVA: 0x000701AA File Offset: 0x0006E3AA
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is StickSkinIDChanged && this.Equals((StickSkinIDChanged)obj);
	}

	// Token: 0x06002AAC RID: 10924 RVA: 0x000701C4 File Offset: 0x0006E3C4
	[CompilerGenerated]
	public bool Equals(StickSkinIDChanged other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<PlayerRole>.Default.Equals(this.<Role>k__BackingField, other.<Role>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002AAD RID: 10925 RVA: 0x00070231 File Offset: 0x0006E431
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam Team, out PlayerRole Role, out int OldValue, out int NewValue)
	{
		Team = this.Team;
		Role = this.Role;
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
