using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C4 RID: 196
public readonly struct PlayerDataChanged : IEquatable<PlayerDataChanged>
{
	// Token: 0x06000660 RID: 1632 RVA: 0x0000F14B File Offset: 0x0000D34B
	public PlayerDataChanged(PlayerData OldPlayerData, PlayerData NewPlayerData)
	{
		this.OldPlayerData = OldPlayerData;
		this.NewPlayerData = NewPlayerData;
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x06000661 RID: 1633 RVA: 0x0000F15B File Offset: 0x0000D35B
	// (set) Token: 0x06000662 RID: 1634 RVA: 0x0000F163 File Offset: 0x0000D363
	public PlayerData OldPlayerData { get; set; }

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06000663 RID: 1635 RVA: 0x0000F16C File Offset: 0x0000D36C
	// (set) Token: 0x06000664 RID: 1636 RVA: 0x0000F174 File Offset: 0x0000D374
	public PlayerData NewPlayerData { get; set; }

	// Token: 0x06000665 RID: 1637 RVA: 0x0000F180 File Offset: 0x0000D380
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerDataChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x0000F1CC File Offset: 0x0000D3CC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPlayerData = ");
		builder.Append(this.OldPlayerData);
		builder.Append(", NewPlayerData = ");
		builder.Append(this.NewPlayerData);
		return true;
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x0000F201 File Offset: 0x0000D401
	[CompilerGenerated]
	public static bool operator !=(PlayerDataChanged left, PlayerDataChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x0000F20D File Offset: 0x0000D40D
	[CompilerGenerated]
	public static bool operator ==(PlayerDataChanged left, PlayerDataChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x0000F217 File Offset: 0x0000D417
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerData>.Default.GetHashCode(this.<OldPlayerData>k__BackingField) * -1521134295 + EqualityComparer<PlayerData>.Default.GetHashCode(this.<NewPlayerData>k__BackingField);
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x0000F240 File Offset: 0x0000D440
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerDataChanged && this.Equals((PlayerDataChanged)obj);
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x0000F258 File Offset: 0x0000D458
	[CompilerGenerated]
	public bool Equals(PlayerDataChanged other)
	{
		return EqualityComparer<PlayerData>.Default.Equals(this.<OldPlayerData>k__BackingField, other.<OldPlayerData>k__BackingField) && EqualityComparer<PlayerData>.Default.Equals(this.<NewPlayerData>k__BackingField, other.<NewPlayerData>k__BackingField);
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x0000F28A File Offset: 0x0000D48A
	[CompilerGenerated]
	public void Deconstruct(out PlayerData OldPlayerData, out PlayerData NewPlayerData)
	{
		OldPlayerData = this.OldPlayerData;
		NewPlayerData = this.NewPlayerData;
	}
}
