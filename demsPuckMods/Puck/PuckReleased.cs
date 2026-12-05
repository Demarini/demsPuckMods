using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x020003B4 RID: 948
public readonly struct PuckReleased : IServerEvent, IEquatable<PuckReleased>
{
	// Token: 0x06002152 RID: 8530 RVA: 0x0005A926 File Offset: 0x00058B26
	public PuckReleased(Puck Puck, Player Player, bool IsStick, Vector3 Position, Vector3 Velocity, float ReleasedAt)
	{
		this.Puck = Puck;
		this.Player = Player;
		this.IsStick = IsStick;
		this.Position = Position;
		this.Velocity = Velocity;
		this.ReleasedAt = ReleasedAt;
	}

	// Token: 0x1700054C RID: 1356
	// (get) Token: 0x06002153 RID: 8531 RVA: 0x0005A955 File Offset: 0x00058B55
	// (set) Token: 0x06002154 RID: 8532 RVA: 0x0005A95D File Offset: 0x00058B5D
	public Puck Puck { get; set; }

	// Token: 0x1700054D RID: 1357
	// (get) Token: 0x06002155 RID: 8533 RVA: 0x0005A966 File Offset: 0x00058B66
	// (set) Token: 0x06002156 RID: 8534 RVA: 0x0005A96E File Offset: 0x00058B6E
	public Player Player { get; set; }

	// Token: 0x1700054E RID: 1358
	// (get) Token: 0x06002157 RID: 8535 RVA: 0x0005A977 File Offset: 0x00058B77
	// (set) Token: 0x06002158 RID: 8536 RVA: 0x0005A97F File Offset: 0x00058B7F
	public bool IsStick { get; set; }

	// Token: 0x1700054F RID: 1359
	// (get) Token: 0x06002159 RID: 8537 RVA: 0x0005A988 File Offset: 0x00058B88
	// (set) Token: 0x0600215A RID: 8538 RVA: 0x0005A990 File Offset: 0x00058B90
	public Vector3 Position { get; set; }

	// Token: 0x17000550 RID: 1360
	// (get) Token: 0x0600215B RID: 8539 RVA: 0x0005A999 File Offset: 0x00058B99
	// (set) Token: 0x0600215C RID: 8540 RVA: 0x0005A9A1 File Offset: 0x00058BA1
	public Vector3 Velocity { get; set; }

	// Token: 0x17000551 RID: 1361
	// (get) Token: 0x0600215D RID: 8541 RVA: 0x0005A9AA File Offset: 0x00058BAA
	// (set) Token: 0x0600215E RID: 8542 RVA: 0x0005A9B2 File Offset: 0x00058BB2
	public float ReleasedAt { get; set; }

	// Token: 0x0600215F RID: 8543 RVA: 0x0005A9BC File Offset: 0x00058BBC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckReleased");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002160 RID: 8544 RVA: 0x0005AA08 File Offset: 0x00058C08
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Puck = ");
		builder.Append(this.Puck);
		builder.Append(", Player = ");
		builder.Append(this.Player);
		builder.Append(", IsStick = ");
		builder.Append(this.IsStick.ToString());
		builder.Append(", Position = ");
		builder.Append(this.Position.ToString());
		builder.Append(", Velocity = ");
		builder.Append(this.Velocity.ToString());
		builder.Append(", ReleasedAt = ");
		builder.Append(this.ReleasedAt.ToString());
		return true;
	}

	// Token: 0x06002161 RID: 8545 RVA: 0x0005AAE4 File Offset: 0x00058CE4
	[CompilerGenerated]
	public static bool operator !=(PuckReleased left, PuckReleased right)
	{
		return !(left == right);
	}

	// Token: 0x06002162 RID: 8546 RVA: 0x0005AAF0 File Offset: 0x00058CF0
	[CompilerGenerated]
	public static bool operator ==(PuckReleased left, PuckReleased right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002163 RID: 8547 RVA: 0x0005AAFC File Offset: 0x00058CFC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsStick>k__BackingField)) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(this.<Position>k__BackingField)) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(this.<Velocity>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<ReleasedAt>k__BackingField);
	}

	// Token: 0x06002164 RID: 8548 RVA: 0x0005AB8C File Offset: 0x00058D8C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckReleased && this.Equals((PuckReleased)obj);
	}

	// Token: 0x06002165 RID: 8549 RVA: 0x0005ABA4 File Offset: 0x00058DA4
	[CompilerGenerated]
	public bool Equals(PuckReleased other)
	{
		return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsStick>k__BackingField, other.<IsStick>k__BackingField) && EqualityComparer<Vector3>.Default.Equals(this.<Position>k__BackingField, other.<Position>k__BackingField) && EqualityComparer<Vector3>.Default.Equals(this.<Velocity>k__BackingField, other.<Velocity>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<ReleasedAt>k__BackingField, other.<ReleasedAt>k__BackingField);
	}

	// Token: 0x06002166 RID: 8550 RVA: 0x0005AC41 File Offset: 0x00058E41
	[CompilerGenerated]
	public void Deconstruct(out Puck Puck, out Player Player, out bool IsStick, out Vector3 Position, out Vector3 Velocity, out float ReleasedAt)
	{
		Puck = this.Puck;
		Player = this.Player;
		IsStick = this.IsStick;
		Position = this.Position;
		Velocity = this.Velocity;
		ReleasedAt = this.ReleasedAt;
	}
}
