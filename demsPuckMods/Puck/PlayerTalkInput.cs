using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200028C RID: 652
public readonly struct PlayerTalkInput : IEveryoneEvent, IEquatable<PlayerTalkInput>
{
	// Token: 0x060014DC RID: 5340 RVA: 0x00032011 File Offset: 0x00030211
	public PlayerTalkInput(Player Player, bool Value)
	{
		this.Player = Player;
		this.Value = Value;
	}

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x060014DD RID: 5341 RVA: 0x00032021 File Offset: 0x00030221
	// (set) Token: 0x060014DE RID: 5342 RVA: 0x00032029 File Offset: 0x00030229
	public Player Player { get; set; }

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x060014DF RID: 5343 RVA: 0x00032032 File Offset: 0x00030232
	// (set) Token: 0x060014E0 RID: 5344 RVA: 0x0003203A File Offset: 0x0003023A
	public bool Value { get; set; }

	// Token: 0x060014E1 RID: 5345 RVA: 0x00032044 File Offset: 0x00030244
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerTalkInput");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x00032090 File Offset: 0x00030290
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x000320DE File Offset: 0x000302DE
	[CompilerGenerated]
	public static bool operator !=(PlayerTalkInput left, PlayerTalkInput right)
	{
		return !(left == right);
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x000320EA File Offset: 0x000302EA
	[CompilerGenerated]
	public static bool operator ==(PlayerTalkInput left, PlayerTalkInput right)
	{
		return left.Equals(right);
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x000320F4 File Offset: 0x000302F4
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x0003211D File Offset: 0x0003031D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerTalkInput && this.Equals((PlayerTalkInput)obj);
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00032135 File Offset: 0x00030335
	[CompilerGenerated]
	public bool Equals(PlayerTalkInput other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x00032167 File Offset: 0x00030367
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out bool Value)
	{
		Player = this.Player;
		Value = this.Value;
	}
}
