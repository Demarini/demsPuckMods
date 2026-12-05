using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C6 RID: 198
public readonly struct PlayerGroupDataChanged : IEquatable<PlayerGroupDataChanged>
{
	// Token: 0x0600067A RID: 1658 RVA: 0x0000F413 File Offset: 0x0000D613
	public PlayerGroupDataChanged(PlayerGroupData OldPlayerGroupData, PlayerGroupData NewPlayerGroupData)
	{
		this.OldPlayerGroupData = OldPlayerGroupData;
		this.NewPlayerGroupData = NewPlayerGroupData;
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x0600067B RID: 1659 RVA: 0x0000F423 File Offset: 0x0000D623
	// (set) Token: 0x0600067C RID: 1660 RVA: 0x0000F42B File Offset: 0x0000D62B
	public PlayerGroupData OldPlayerGroupData { get; set; }

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x0600067D RID: 1661 RVA: 0x0000F434 File Offset: 0x0000D634
	// (set) Token: 0x0600067E RID: 1662 RVA: 0x0000F43C File Offset: 0x0000D63C
	public PlayerGroupData NewPlayerGroupData { get; set; }

	// Token: 0x0600067F RID: 1663 RVA: 0x0000F448 File Offset: 0x0000D648
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGroupDataChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x0000F494 File Offset: 0x0000D694
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPlayerGroupData = ");
		builder.Append(this.OldPlayerGroupData);
		builder.Append(", NewPlayerGroupData = ");
		builder.Append(this.NewPlayerGroupData);
		return true;
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x0000F4C9 File Offset: 0x0000D6C9
	[CompilerGenerated]
	public static bool operator !=(PlayerGroupDataChanged left, PlayerGroupDataChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000682 RID: 1666 RVA: 0x0000F4D5 File Offset: 0x0000D6D5
	[CompilerGenerated]
	public static bool operator ==(PlayerGroupDataChanged left, PlayerGroupDataChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x0000F4DF File Offset: 0x0000D6DF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerGroupData>.Default.GetHashCode(this.<OldPlayerGroupData>k__BackingField) * -1521134295 + EqualityComparer<PlayerGroupData>.Default.GetHashCode(this.<NewPlayerGroupData>k__BackingField);
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x0000F508 File Offset: 0x0000D708
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGroupDataChanged && this.Equals((PlayerGroupDataChanged)obj);
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x0000F520 File Offset: 0x0000D720
	[CompilerGenerated]
	public bool Equals(PlayerGroupDataChanged other)
	{
		return EqualityComparer<PlayerGroupData>.Default.Equals(this.<OldPlayerGroupData>k__BackingField, other.<OldPlayerGroupData>k__BackingField) && EqualityComparer<PlayerGroupData>.Default.Equals(this.<NewPlayerGroupData>k__BackingField, other.<NewPlayerGroupData>k__BackingField);
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x0000F552 File Offset: 0x0000D752
	[CompilerGenerated]
	public void Deconstruct(out PlayerGroupData OldPlayerGroupData, out PlayerGroupData NewPlayerGroupData)
	{
		OldPlayerGroupData = this.OldPlayerGroupData;
		NewPlayerGroupData = this.NewPlayerGroupData;
	}
}
