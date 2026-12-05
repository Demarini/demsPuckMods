using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000343 RID: 835
public readonly struct PlayerHandednessChangeRequested : IServerEvent, IEquatable<PlayerHandednessChangeRequested>
{
	// Token: 0x06001C58 RID: 7256 RVA: 0x000492FA File Offset: 0x000474FA
	public PlayerHandednessChangeRequested(Player Player, PlayerHandedness Handedness)
	{
		this.Player = Player;
		this.Handedness = Handedness;
	}

	// Token: 0x17000492 RID: 1170
	// (get) Token: 0x06001C59 RID: 7257 RVA: 0x0004930A File Offset: 0x0004750A
	// (set) Token: 0x06001C5A RID: 7258 RVA: 0x00049312 File Offset: 0x00047512
	public Player Player { get; set; }

	// Token: 0x17000493 RID: 1171
	// (get) Token: 0x06001C5B RID: 7259 RVA: 0x0004931B File Offset: 0x0004751B
	// (set) Token: 0x06001C5C RID: 7260 RVA: 0x00049323 File Offset: 0x00047523
	public PlayerHandedness Handedness { get; set; }

	// Token: 0x06001C5D RID: 7261 RVA: 0x0004932C File Offset: 0x0004752C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerHandednessChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C5E RID: 7262 RVA: 0x00049378 File Offset: 0x00047578
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Handedness = ");
		builder.Append(this.Handedness.ToString());
		return true;
	}

	// Token: 0x06001C5F RID: 7263 RVA: 0x000493C6 File Offset: 0x000475C6
	[CompilerGenerated]
	public static bool operator !=(PlayerHandednessChangeRequested left, PlayerHandednessChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001C60 RID: 7264 RVA: 0x000493D2 File Offset: 0x000475D2
	[CompilerGenerated]
	public static bool operator ==(PlayerHandednessChangeRequested left, PlayerHandednessChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C61 RID: 7265 RVA: 0x000493DC File Offset: 0x000475DC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PlayerHandedness>.Default.GetHashCode(this.<Handedness>k__BackingField);
	}

	// Token: 0x06001C62 RID: 7266 RVA: 0x00049405 File Offset: 0x00047605
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerHandednessChangeRequested && this.Equals((PlayerHandednessChangeRequested)obj);
	}

	// Token: 0x06001C63 RID: 7267 RVA: 0x0004941D File Offset: 0x0004761D
	[CompilerGenerated]
	public bool Equals(PlayerHandednessChangeRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PlayerHandedness>.Default.Equals(this.<Handedness>k__BackingField, other.<Handedness>k__BackingField);
	}

	// Token: 0x06001C64 RID: 7268 RVA: 0x0004944F File Offset: 0x0004764F
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PlayerHandedness Handedness)
	{
		Player = this.Player;
		Handedness = this.Handedness;
	}
}
