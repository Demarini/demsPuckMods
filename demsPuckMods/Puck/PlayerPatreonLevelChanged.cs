using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000334 RID: 820
public readonly struct PlayerPatreonLevelChanged : IEveryoneEvent, IEquatable<PlayerPatreonLevelChanged>
{
	// Token: 0x06001B73 RID: 7027 RVA: 0x000475E7 File Offset: 0x000457E7
	public PlayerPatreonLevelChanged(Player Player, int OldPatreonLevel, int NewPatreonLevel)
	{
		this.Player = Player;
		this.OldPatreonLevel = OldPatreonLevel;
		this.NewPatreonLevel = NewPatreonLevel;
	}

	// Token: 0x17000463 RID: 1123
	// (get) Token: 0x06001B74 RID: 7028 RVA: 0x000475FE File Offset: 0x000457FE
	// (set) Token: 0x06001B75 RID: 7029 RVA: 0x00047606 File Offset: 0x00045806
	public Player Player { get; set; }

	// Token: 0x17000464 RID: 1124
	// (get) Token: 0x06001B76 RID: 7030 RVA: 0x0004760F File Offset: 0x0004580F
	// (set) Token: 0x06001B77 RID: 7031 RVA: 0x00047617 File Offset: 0x00045817
	public int OldPatreonLevel { get; set; }

	// Token: 0x17000465 RID: 1125
	// (get) Token: 0x06001B78 RID: 7032 RVA: 0x00047620 File Offset: 0x00045820
	// (set) Token: 0x06001B79 RID: 7033 RVA: 0x00047628 File Offset: 0x00045828
	public int NewPatreonLevel { get; set; }

	// Token: 0x06001B7A RID: 7034 RVA: 0x00047634 File Offset: 0x00045834
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPatreonLevelChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B7B RID: 7035 RVA: 0x00047680 File Offset: 0x00045880
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldPatreonLevel = ");
		builder.Append(this.OldPatreonLevel.ToString());
		builder.Append(", NewPatreonLevel = ");
		builder.Append(this.NewPatreonLevel.ToString());
		return true;
	}

	// Token: 0x06001B7C RID: 7036 RVA: 0x000476F5 File Offset: 0x000458F5
	[CompilerGenerated]
	public static bool operator !=(PlayerPatreonLevelChanged left, PlayerPatreonLevelChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B7D RID: 7037 RVA: 0x00047701 File Offset: 0x00045901
	[CompilerGenerated]
	public static bool operator ==(PlayerPatreonLevelChanged left, PlayerPatreonLevelChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B7E RID: 7038 RVA: 0x0004770B File Offset: 0x0004590B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldPatreonLevel>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewPatreonLevel>k__BackingField);
	}

	// Token: 0x06001B7F RID: 7039 RVA: 0x0004774B File Offset: 0x0004594B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPatreonLevelChanged && this.Equals((PlayerPatreonLevelChanged)obj);
	}

	// Token: 0x06001B80 RID: 7040 RVA: 0x00047764 File Offset: 0x00045964
	[CompilerGenerated]
	public bool Equals(PlayerPatreonLevelChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldPatreonLevel>k__BackingField, other.<OldPatreonLevel>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewPatreonLevel>k__BackingField, other.<NewPatreonLevel>k__BackingField);
	}

	// Token: 0x06001B81 RID: 7041 RVA: 0x000477B9 File Offset: 0x000459B9
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldPatreonLevel, out int NewPatreonLevel)
	{
		Player = this.Player;
		OldPatreonLevel = this.OldPatreonLevel;
		NewPatreonLevel = this.NewPatreonLevel;
	}
}
