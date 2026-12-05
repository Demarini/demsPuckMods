using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000523 RID: 1315
public readonly struct PlayerTutorialLessonSkipRequested : IServerEvent, IEquatable<PlayerTutorialLessonSkipRequested>
{
	// Token: 0x06002F30 RID: 12080 RVA: 0x0007AD87 File Offset: 0x00078F87
	public PlayerTutorialLessonSkipRequested(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000728 RID: 1832
	// (get) Token: 0x06002F31 RID: 12081 RVA: 0x0007AD90 File Offset: 0x00078F90
	// (set) Token: 0x06002F32 RID: 12082 RVA: 0x0007AD87 File Offset: 0x00078F87
	public Player Player { get; set; }

	// Token: 0x06002F33 RID: 12083 RVA: 0x0007AD98 File Offset: 0x00078F98
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerTutorialLessonSkipRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F34 RID: 12084 RVA: 0x0007ADE4 File Offset: 0x00078FE4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06002F35 RID: 12085 RVA: 0x0007AE00 File Offset: 0x00079000
	[CompilerGenerated]
	public static bool operator !=(PlayerTutorialLessonSkipRequested left, PlayerTutorialLessonSkipRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002F36 RID: 12086 RVA: 0x0007AE0C File Offset: 0x0007900C
	[CompilerGenerated]
	public static bool operator ==(PlayerTutorialLessonSkipRequested left, PlayerTutorialLessonSkipRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F37 RID: 12087 RVA: 0x0007AE16 File Offset: 0x00079016
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06002F38 RID: 12088 RVA: 0x0007AE28 File Offset: 0x00079028
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerTutorialLessonSkipRequested && this.Equals((PlayerTutorialLessonSkipRequested)obj);
	}

	// Token: 0x06002F39 RID: 12089 RVA: 0x0007AE40 File Offset: 0x00079040
	[CompilerGenerated]
	public bool Equals(PlayerTutorialLessonSkipRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06002F3A RID: 12090 RVA: 0x0007AE58 File Offset: 0x00079058
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
