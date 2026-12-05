using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000326 RID: 806
public readonly struct PlayerAdminLevelChanged : IEveryoneEvent, IEquatable<PlayerAdminLevelChanged>
{
	// Token: 0x06001AB1 RID: 6833 RVA: 0x00045F47 File Offset: 0x00044147
	public PlayerAdminLevelChanged(Player Player, int OldAdminLevel, int NewAdminLevel)
	{
		this.Player = Player;
		this.OldAdminLevel = OldAdminLevel;
		this.NewAdminLevel = NewAdminLevel;
	}

	// Token: 0x17000441 RID: 1089
	// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x00045F5E File Offset: 0x0004415E
	// (set) Token: 0x06001AB3 RID: 6835 RVA: 0x00045F66 File Offset: 0x00044166
	public Player Player { get; set; }

	// Token: 0x17000442 RID: 1090
	// (get) Token: 0x06001AB4 RID: 6836 RVA: 0x00045F6F File Offset: 0x0004416F
	// (set) Token: 0x06001AB5 RID: 6837 RVA: 0x00045F77 File Offset: 0x00044177
	public int OldAdminLevel { get; set; }

	// Token: 0x17000443 RID: 1091
	// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x00045F80 File Offset: 0x00044180
	// (set) Token: 0x06001AB7 RID: 6839 RVA: 0x00045F88 File Offset: 0x00044188
	public int NewAdminLevel { get; set; }

	// Token: 0x06001AB8 RID: 6840 RVA: 0x00045F94 File Offset: 0x00044194
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerAdminLevelChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001AB9 RID: 6841 RVA: 0x00045FE0 File Offset: 0x000441E0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldAdminLevel = ");
		builder.Append(this.OldAdminLevel.ToString());
		builder.Append(", NewAdminLevel = ");
		builder.Append(this.NewAdminLevel.ToString());
		return true;
	}

	// Token: 0x06001ABA RID: 6842 RVA: 0x00046055 File Offset: 0x00044255
	[CompilerGenerated]
	public static bool operator !=(PlayerAdminLevelChanged left, PlayerAdminLevelChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x00046061 File Offset: 0x00044261
	[CompilerGenerated]
	public static bool operator ==(PlayerAdminLevelChanged left, PlayerAdminLevelChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001ABC RID: 6844 RVA: 0x0004606B File Offset: 0x0004426B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldAdminLevel>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewAdminLevel>k__BackingField);
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x000460AB File Offset: 0x000442AB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerAdminLevelChanged && this.Equals((PlayerAdminLevelChanged)obj);
	}

	// Token: 0x06001ABE RID: 6846 RVA: 0x000460C4 File Offset: 0x000442C4
	[CompilerGenerated]
	public bool Equals(PlayerAdminLevelChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldAdminLevel>k__BackingField, other.<OldAdminLevel>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewAdminLevel>k__BackingField, other.<NewAdminLevel>k__BackingField);
	}

	// Token: 0x06001ABF RID: 6847 RVA: 0x00046119 File Offset: 0x00044319
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldAdminLevel, out int NewAdminLevel)
	{
		Player = this.Player;
		OldAdminLevel = this.OldAdminLevel;
		NewAdminLevel = this.NewAdminLevel;
	}
}
