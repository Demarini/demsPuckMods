using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000522 RID: 1314
public readonly struct PlayerTutorialContinueReceived : IServerEvent, IEquatable<PlayerTutorialContinueReceived>
{
	// Token: 0x06002F21 RID: 12065 RVA: 0x0007AB9B File Offset: 0x00078D9B
	public PlayerTutorialContinueReceived(Player Player, int LessonIndex, int ObjectiveIndex)
	{
		this.Player = Player;
		this.LessonIndex = LessonIndex;
		this.ObjectiveIndex = ObjectiveIndex;
	}

	// Token: 0x17000725 RID: 1829
	// (get) Token: 0x06002F22 RID: 12066 RVA: 0x0007ABB2 File Offset: 0x00078DB2
	// (set) Token: 0x06002F23 RID: 12067 RVA: 0x0007ABBA File Offset: 0x00078DBA
	public Player Player { get; set; }

	// Token: 0x17000726 RID: 1830
	// (get) Token: 0x06002F24 RID: 12068 RVA: 0x0007ABC3 File Offset: 0x00078DC3
	// (set) Token: 0x06002F25 RID: 12069 RVA: 0x0007ABCB File Offset: 0x00078DCB
	public int LessonIndex { get; set; }

	// Token: 0x17000727 RID: 1831
	// (get) Token: 0x06002F26 RID: 12070 RVA: 0x0007ABD4 File Offset: 0x00078DD4
	// (set) Token: 0x06002F27 RID: 12071 RVA: 0x0007ABDC File Offset: 0x00078DDC
	public int ObjectiveIndex { get; set; }

	// Token: 0x06002F28 RID: 12072 RVA: 0x0007ABE8 File Offset: 0x00078DE8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerTutorialContinueReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F29 RID: 12073 RVA: 0x0007AC34 File Offset: 0x00078E34
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", LessonIndex = ");
		builder.Append(this.LessonIndex.ToString());
		builder.Append(", ObjectiveIndex = ");
		builder.Append(this.ObjectiveIndex.ToString());
		return true;
	}

	// Token: 0x06002F2A RID: 12074 RVA: 0x0007ACA9 File Offset: 0x00078EA9
	[CompilerGenerated]
	public static bool operator !=(PlayerTutorialContinueReceived left, PlayerTutorialContinueReceived right)
	{
		return !(left == right);
	}

	// Token: 0x06002F2B RID: 12075 RVA: 0x0007ACB5 File Offset: 0x00078EB5
	[CompilerGenerated]
	public static bool operator ==(PlayerTutorialContinueReceived left, PlayerTutorialContinueReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F2C RID: 12076 RVA: 0x0007ACBF File Offset: 0x00078EBF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<LessonIndex>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<ObjectiveIndex>k__BackingField);
	}

	// Token: 0x06002F2D RID: 12077 RVA: 0x0007ACFF File Offset: 0x00078EFF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerTutorialContinueReceived && this.Equals((PlayerTutorialContinueReceived)obj);
	}

	// Token: 0x06002F2E RID: 12078 RVA: 0x0007AD18 File Offset: 0x00078F18
	[CompilerGenerated]
	public bool Equals(PlayerTutorialContinueReceived other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<LessonIndex>k__BackingField, other.<LessonIndex>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<ObjectiveIndex>k__BackingField, other.<ObjectiveIndex>k__BackingField);
	}

	// Token: 0x06002F2F RID: 12079 RVA: 0x0007AD6D File Offset: 0x00078F6D
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int LessonIndex, out int ObjectiveIndex)
	{
		Player = this.Player;
		LessonIndex = this.LessonIndex;
		ObjectiveIndex = this.ObjectiveIndex;
	}
}
