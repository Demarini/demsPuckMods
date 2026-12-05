using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000333 RID: 819
public readonly struct PlayerNumberChanged : IEveryoneEvent, IEquatable<PlayerNumberChanged>
{
	// Token: 0x06001B64 RID: 7012 RVA: 0x000473FB File Offset: 0x000455FB
	public PlayerNumberChanged(Player Player, int OldNumber, int NewNumber)
	{
		this.Player = Player;
		this.OldNumber = OldNumber;
		this.NewNumber = NewNumber;
	}

	// Token: 0x17000460 RID: 1120
	// (get) Token: 0x06001B65 RID: 7013 RVA: 0x00047412 File Offset: 0x00045612
	// (set) Token: 0x06001B66 RID: 7014 RVA: 0x0004741A File Offset: 0x0004561A
	public Player Player { get; set; }

	// Token: 0x17000461 RID: 1121
	// (get) Token: 0x06001B67 RID: 7015 RVA: 0x00047423 File Offset: 0x00045623
	// (set) Token: 0x06001B68 RID: 7016 RVA: 0x0004742B File Offset: 0x0004562B
	public int OldNumber { get; set; }

	// Token: 0x17000462 RID: 1122
	// (get) Token: 0x06001B69 RID: 7017 RVA: 0x00047434 File Offset: 0x00045634
	// (set) Token: 0x06001B6A RID: 7018 RVA: 0x0004743C File Offset: 0x0004563C
	public int NewNumber { get; set; }

	// Token: 0x06001B6B RID: 7019 RVA: 0x00047448 File Offset: 0x00045648
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerNumberChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B6C RID: 7020 RVA: 0x00047494 File Offset: 0x00045694
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldNumber = ");
		builder.Append(this.OldNumber.ToString());
		builder.Append(", NewNumber = ");
		builder.Append(this.NewNumber.ToString());
		return true;
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x00047509 File Offset: 0x00045709
	[CompilerGenerated]
	public static bool operator !=(PlayerNumberChanged left, PlayerNumberChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x00047515 File Offset: 0x00045715
	[CompilerGenerated]
	public static bool operator ==(PlayerNumberChanged left, PlayerNumberChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B6F RID: 7023 RVA: 0x0004751F File Offset: 0x0004571F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldNumber>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewNumber>k__BackingField);
	}

	// Token: 0x06001B70 RID: 7024 RVA: 0x0004755F File Offset: 0x0004575F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerNumberChanged && this.Equals((PlayerNumberChanged)obj);
	}

	// Token: 0x06001B71 RID: 7025 RVA: 0x00047578 File Offset: 0x00045778
	[CompilerGenerated]
	public bool Equals(PlayerNumberChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldNumber>k__BackingField, other.<OldNumber>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewNumber>k__BackingField, other.<NewNumber>k__BackingField);
	}

	// Token: 0x06001B72 RID: 7026 RVA: 0x000475CD File Offset: 0x000457CD
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldNumber, out int NewNumber)
	{
		Player = this.Player;
		OldNumber = this.OldNumber;
		NewNumber = this.NewNumber;
	}
}
