using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C7 RID: 199
public readonly struct PlayerLineupServerDataChanged : IEquatable<PlayerLineupServerDataChanged>
{
	// Token: 0x06000687 RID: 1671 RVA: 0x0000F564 File Offset: 0x0000D764
	public PlayerLineupServerDataChanged(PlayerLineupServerData OldPlayerLineupServerData, PlayerLineupServerData NewPlayerLineupServerData)
	{
		this.OldPlayerLineupServerData = OldPlayerLineupServerData;
		this.NewPlayerLineupServerData = NewPlayerLineupServerData;
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000688 RID: 1672 RVA: 0x0000F574 File Offset: 0x0000D774
	// (set) Token: 0x06000689 RID: 1673 RVA: 0x0000F57C File Offset: 0x0000D77C
	public PlayerLineupServerData OldPlayerLineupServerData { get; set; }

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x0600068A RID: 1674 RVA: 0x0000F585 File Offset: 0x0000D785
	// (set) Token: 0x0600068B RID: 1675 RVA: 0x0000F58D File Offset: 0x0000D78D
	public PlayerLineupServerData NewPlayerLineupServerData { get; set; }

	// Token: 0x0600068C RID: 1676 RVA: 0x0000F598 File Offset: 0x0000D798
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerLineupServerDataChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x0000F5E4 File Offset: 0x0000D7E4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPlayerLineupServerData = ");
		builder.Append(this.OldPlayerLineupServerData);
		builder.Append(", NewPlayerLineupServerData = ");
		builder.Append(this.NewPlayerLineupServerData);
		return true;
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0000F619 File Offset: 0x0000D819
	[CompilerGenerated]
	public static bool operator !=(PlayerLineupServerDataChanged left, PlayerLineupServerDataChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x0000F625 File Offset: 0x0000D825
	[CompilerGenerated]
	public static bool operator ==(PlayerLineupServerDataChanged left, PlayerLineupServerDataChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0000F62F File Offset: 0x0000D82F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerLineupServerData>.Default.GetHashCode(this.<OldPlayerLineupServerData>k__BackingField) * -1521134295 + EqualityComparer<PlayerLineupServerData>.Default.GetHashCode(this.<NewPlayerLineupServerData>k__BackingField);
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0000F658 File Offset: 0x0000D858
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerLineupServerDataChanged && this.Equals((PlayerLineupServerDataChanged)obj);
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0000F670 File Offset: 0x0000D870
	[CompilerGenerated]
	public bool Equals(PlayerLineupServerDataChanged other)
	{
		return EqualityComparer<PlayerLineupServerData>.Default.Equals(this.<OldPlayerLineupServerData>k__BackingField, other.<OldPlayerLineupServerData>k__BackingField) && EqualityComparer<PlayerLineupServerData>.Default.Equals(this.<NewPlayerLineupServerData>k__BackingField, other.<NewPlayerLineupServerData>k__BackingField);
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0000F6A2 File Offset: 0x0000D8A2
	[CompilerGenerated]
	public void Deconstruct(out PlayerLineupServerData OldPlayerLineupServerData, out PlayerLineupServerData NewPlayerLineupServerData)
	{
		OldPlayerLineupServerData = this.OldPlayerLineupServerData;
		NewPlayerLineupServerData = this.NewPlayerLineupServerData;
	}
}
