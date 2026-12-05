using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000524 RID: 1316
public readonly struct PlayerTutorialProgressChangeRequested : IServerEvent, IEquatable<PlayerTutorialProgressChangeRequested>
{
	// Token: 0x06002F3B RID: 12091 RVA: 0x0007AE62 File Offset: 0x00079062
	public PlayerTutorialProgressChangeRequested(Player Player, TutorialProgress Progress)
	{
		this.Player = Player;
		this.Progress = Progress;
	}

	// Token: 0x17000729 RID: 1833
	// (get) Token: 0x06002F3C RID: 12092 RVA: 0x0007AE72 File Offset: 0x00079072
	// (set) Token: 0x06002F3D RID: 12093 RVA: 0x0007AE7A File Offset: 0x0007907A
	public Player Player { get; set; }

	// Token: 0x1700072A RID: 1834
	// (get) Token: 0x06002F3E RID: 12094 RVA: 0x0007AE83 File Offset: 0x00079083
	// (set) Token: 0x06002F3F RID: 12095 RVA: 0x0007AE8B File Offset: 0x0007908B
	public TutorialProgress Progress { get; set; }

	// Token: 0x06002F40 RID: 12096 RVA: 0x0007AE94 File Offset: 0x00079094
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerTutorialProgressChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F41 RID: 12097 RVA: 0x0007AEE0 File Offset: 0x000790E0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Progress = ");
		builder.Append(this.Progress.ToString());
		return true;
	}

	// Token: 0x06002F42 RID: 12098 RVA: 0x0007AF2E File Offset: 0x0007912E
	[CompilerGenerated]
	public static bool operator !=(PlayerTutorialProgressChangeRequested left, PlayerTutorialProgressChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002F43 RID: 12099 RVA: 0x0007AF3A File Offset: 0x0007913A
	[CompilerGenerated]
	public static bool operator ==(PlayerTutorialProgressChangeRequested left, PlayerTutorialProgressChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F44 RID: 12100 RVA: 0x0007AF44 File Offset: 0x00079144
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<TutorialProgress>.Default.GetHashCode(this.<Progress>k__BackingField);
	}

	// Token: 0x06002F45 RID: 12101 RVA: 0x0007AF6D File Offset: 0x0007916D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerTutorialProgressChangeRequested && this.Equals((PlayerTutorialProgressChangeRequested)obj);
	}

	// Token: 0x06002F46 RID: 12102 RVA: 0x0007AF85 File Offset: 0x00079185
	[CompilerGenerated]
	public bool Equals(PlayerTutorialProgressChangeRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<TutorialProgress>.Default.Equals(this.<Progress>k__BackingField, other.<Progress>k__BackingField);
	}

	// Token: 0x06002F47 RID: 12103 RVA: 0x0007AFB7 File Offset: 0x000791B7
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out TutorialProgress Progress)
	{
		Player = this.Player;
		Progress = this.Progress;
	}
}
