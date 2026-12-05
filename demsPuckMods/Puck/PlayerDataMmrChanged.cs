using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C5 RID: 197
public readonly struct PlayerDataMmrChanged : IEquatable<PlayerDataMmrChanged>
{
	// Token: 0x0600066D RID: 1645 RVA: 0x0000F29C File Offset: 0x0000D49C
	public PlayerDataMmrChanged(int OldMmr, int NewMmr)
	{
		this.OldMmr = OldMmr;
		this.NewMmr = NewMmr;
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x0600066E RID: 1646 RVA: 0x0000F2AC File Offset: 0x0000D4AC
	// (set) Token: 0x0600066F RID: 1647 RVA: 0x0000F2B4 File Offset: 0x0000D4B4
	public int OldMmr { get; set; }

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06000670 RID: 1648 RVA: 0x0000F2BD File Offset: 0x0000D4BD
	// (set) Token: 0x06000671 RID: 1649 RVA: 0x0000F2C5 File Offset: 0x0000D4C5
	public int NewMmr { get; set; }

	// Token: 0x06000672 RID: 1650 RVA: 0x0000F2D0 File Offset: 0x0000D4D0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerDataMmrChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x0000F31C File Offset: 0x0000D51C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldMmr = ");
		builder.Append(this.OldMmr.ToString());
		builder.Append(", NewMmr = ");
		builder.Append(this.NewMmr.ToString());
		return true;
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x0000F378 File Offset: 0x0000D578
	[CompilerGenerated]
	public static bool operator !=(PlayerDataMmrChanged left, PlayerDataMmrChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0000F384 File Offset: 0x0000D584
	[CompilerGenerated]
	public static bool operator ==(PlayerDataMmrChanged left, PlayerDataMmrChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x0000F38E File Offset: 0x0000D58E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldMmr>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewMmr>k__BackingField);
	}

	// Token: 0x06000677 RID: 1655 RVA: 0x0000F3B7 File Offset: 0x0000D5B7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerDataMmrChanged && this.Equals((PlayerDataMmrChanged)obj);
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x0000F3CF File Offset: 0x0000D5CF
	[CompilerGenerated]
	public bool Equals(PlayerDataMmrChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldMmr>k__BackingField, other.<OldMmr>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewMmr>k__BackingField, other.<NewMmr>k__BackingField);
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x0000F401 File Offset: 0x0000D601
	[CompilerGenerated]
	public void Deconstruct(out int OldMmr, out int NewMmr)
	{
		OldMmr = this.OldMmr;
		NewMmr = this.NewMmr;
	}
}
