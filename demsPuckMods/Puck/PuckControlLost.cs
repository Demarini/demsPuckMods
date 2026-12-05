using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003B1 RID: 945
public readonly struct PuckControlLost : IServerEvent, IEquatable<PuckControlLost>
{
	// Token: 0x0600212D RID: 8493 RVA: 0x0005A590 File Offset: 0x00058790
	public PuckControlLost(Puck Puck, Player Player, PuckControlLossReason Reason)
	{
		this.Puck = Puck;
		this.Player = Player;
		this.Reason = Reason;
	}

	// Token: 0x17000547 RID: 1351
	// (get) Token: 0x0600212E RID: 8494 RVA: 0x0005A5A7 File Offset: 0x000587A7
	// (set) Token: 0x0600212F RID: 8495 RVA: 0x0005A5AF File Offset: 0x000587AF
	public Puck Puck { get; set; }

	// Token: 0x17000548 RID: 1352
	// (get) Token: 0x06002130 RID: 8496 RVA: 0x0005A5B8 File Offset: 0x000587B8
	// (set) Token: 0x06002131 RID: 8497 RVA: 0x0005A5C0 File Offset: 0x000587C0
	public Player Player { get; set; }

	// Token: 0x17000549 RID: 1353
	// (get) Token: 0x06002132 RID: 8498 RVA: 0x0005A5C9 File Offset: 0x000587C9
	// (set) Token: 0x06002133 RID: 8499 RVA: 0x0005A5D1 File Offset: 0x000587D1
	public PuckControlLossReason Reason { get; set; }

	// Token: 0x06002134 RID: 8500 RVA: 0x0005A5DC File Offset: 0x000587DC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckControlLost");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002135 RID: 8501 RVA: 0x0005A628 File Offset: 0x00058828
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Puck = ");
		builder.Append(this.Puck);
		builder.Append(", Player = ");
		builder.Append(this.Player);
		builder.Append(", Reason = ");
		builder.Append(this.Reason.ToString());
		return true;
	}

	// Token: 0x06002136 RID: 8502 RVA: 0x0005A68F File Offset: 0x0005888F
	[CompilerGenerated]
	public static bool operator !=(PuckControlLost left, PuckControlLost right)
	{
		return !(left == right);
	}

	// Token: 0x06002137 RID: 8503 RVA: 0x0005A69B File Offset: 0x0005889B
	[CompilerGenerated]
	public static bool operator ==(PuckControlLost left, PuckControlLost right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002138 RID: 8504 RVA: 0x0005A6A5 File Offset: 0x000588A5
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField)) * -1521134295 + EqualityComparer<PuckControlLossReason>.Default.GetHashCode(this.<Reason>k__BackingField);
	}

	// Token: 0x06002139 RID: 8505 RVA: 0x0005A6E5 File Offset: 0x000588E5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckControlLost && this.Equals((PuckControlLost)obj);
	}

	// Token: 0x0600213A RID: 8506 RVA: 0x0005A700 File Offset: 0x00058900
	[CompilerGenerated]
	public bool Equals(PuckControlLost other)
	{
		return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PuckControlLossReason>.Default.Equals(this.<Reason>k__BackingField, other.<Reason>k__BackingField);
	}

	// Token: 0x0600213B RID: 8507 RVA: 0x0005A755 File Offset: 0x00058955
	[CompilerGenerated]
	public void Deconstruct(out Puck Puck, out Player Player, out PuckControlLossReason Reason)
	{
		Puck = this.Puck;
		Player = this.Player;
		Reason = this.Reason;
	}
}
