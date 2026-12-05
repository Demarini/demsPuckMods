using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000331 RID: 817
public readonly struct PlayerHandednessChanged : IEveryoneEvent, IEquatable<PlayerHandednessChanged>
{
	// Token: 0x06001B46 RID: 6982 RVA: 0x00047023 File Offset: 0x00045223
	public PlayerHandednessChanged(Player Player, PlayerHandedness OldHandedness, PlayerHandedness NewHandedness)
	{
		this.Player = Player;
		this.OldHandedness = OldHandedness;
		this.NewHandedness = NewHandedness;
	}

	// Token: 0x1700045A RID: 1114
	// (get) Token: 0x06001B47 RID: 6983 RVA: 0x0004703A File Offset: 0x0004523A
	// (set) Token: 0x06001B48 RID: 6984 RVA: 0x00047042 File Offset: 0x00045242
	public Player Player { get; set; }

	// Token: 0x1700045B RID: 1115
	// (get) Token: 0x06001B49 RID: 6985 RVA: 0x0004704B File Offset: 0x0004524B
	// (set) Token: 0x06001B4A RID: 6986 RVA: 0x00047053 File Offset: 0x00045253
	public PlayerHandedness OldHandedness { get; set; }

	// Token: 0x1700045C RID: 1116
	// (get) Token: 0x06001B4B RID: 6987 RVA: 0x0004705C File Offset: 0x0004525C
	// (set) Token: 0x06001B4C RID: 6988 RVA: 0x00047064 File Offset: 0x00045264
	public PlayerHandedness NewHandedness { get; set; }

	// Token: 0x06001B4D RID: 6989 RVA: 0x00047070 File Offset: 0x00045270
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerHandednessChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B4E RID: 6990 RVA: 0x000470BC File Offset: 0x000452BC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldHandedness = ");
		builder.Append(this.OldHandedness.ToString());
		builder.Append(", NewHandedness = ");
		builder.Append(this.NewHandedness.ToString());
		return true;
	}

	// Token: 0x06001B4F RID: 6991 RVA: 0x00047131 File Offset: 0x00045331
	[CompilerGenerated]
	public static bool operator !=(PlayerHandednessChanged left, PlayerHandednessChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B50 RID: 6992 RVA: 0x0004713D File Offset: 0x0004533D
	[CompilerGenerated]
	public static bool operator ==(PlayerHandednessChanged left, PlayerHandednessChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B51 RID: 6993 RVA: 0x00047147 File Offset: 0x00045347
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PlayerHandedness>.Default.GetHashCode(this.<OldHandedness>k__BackingField)) * -1521134295 + EqualityComparer<PlayerHandedness>.Default.GetHashCode(this.<NewHandedness>k__BackingField);
	}

	// Token: 0x06001B52 RID: 6994 RVA: 0x00047187 File Offset: 0x00045387
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerHandednessChanged && this.Equals((PlayerHandednessChanged)obj);
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x000471A0 File Offset: 0x000453A0
	[CompilerGenerated]
	public bool Equals(PlayerHandednessChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PlayerHandedness>.Default.Equals(this.<OldHandedness>k__BackingField, other.<OldHandedness>k__BackingField) && EqualityComparer<PlayerHandedness>.Default.Equals(this.<NewHandedness>k__BackingField, other.<NewHandedness>k__BackingField);
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x000471F5 File Offset: 0x000453F5
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PlayerHandedness OldHandedness, out PlayerHandedness NewHandedness)
	{
		Player = this.Player;
		OldHandedness = this.OldHandedness;
		NewHandedness = this.NewHandedness;
	}
}
