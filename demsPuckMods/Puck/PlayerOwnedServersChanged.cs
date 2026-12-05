using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C8 RID: 200
public readonly struct PlayerOwnedServersChanged : IEquatable<PlayerOwnedServersChanged>
{
	// Token: 0x06000694 RID: 1684 RVA: 0x0000F6B4 File Offset: 0x0000D8B4
	public PlayerOwnedServersChanged(IReadOnlyList<PlayerOwnedServerData> OldPlayerOwnedServers, IReadOnlyList<PlayerOwnedServerData> NewPlayerOwnedServers)
	{
		this.OldPlayerOwnedServers = OldPlayerOwnedServers;
		this.NewPlayerOwnedServers = NewPlayerOwnedServers;
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000695 RID: 1685 RVA: 0x0000F6C4 File Offset: 0x0000D8C4
	// (set) Token: 0x06000696 RID: 1686 RVA: 0x0000F6CC File Offset: 0x0000D8CC
	public IReadOnlyList<PlayerOwnedServerData> OldPlayerOwnedServers { get; set; }

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000697 RID: 1687 RVA: 0x0000F6D5 File Offset: 0x0000D8D5
	// (set) Token: 0x06000698 RID: 1688 RVA: 0x0000F6DD File Offset: 0x0000D8DD
	public IReadOnlyList<PlayerOwnedServerData> NewPlayerOwnedServers { get; set; }

	// Token: 0x06000699 RID: 1689 RVA: 0x0000F6E8 File Offset: 0x0000D8E8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerOwnedServersChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600069A RID: 1690 RVA: 0x0000F734 File Offset: 0x0000D934
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPlayerOwnedServers = ");
		builder.Append(this.OldPlayerOwnedServers);
		builder.Append(", NewPlayerOwnedServers = ");
		builder.Append(this.NewPlayerOwnedServers);
		return true;
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x0000F769 File Offset: 0x0000D969
	[CompilerGenerated]
	public static bool operator !=(PlayerOwnedServersChanged left, PlayerOwnedServersChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x0000F775 File Offset: 0x0000D975
	[CompilerGenerated]
	public static bool operator ==(PlayerOwnedServersChanged left, PlayerOwnedServersChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x0000F77F File Offset: 0x0000D97F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<IReadOnlyList<PlayerOwnedServerData>>.Default.GetHashCode(this.<OldPlayerOwnedServers>k__BackingField) * -1521134295 + EqualityComparer<IReadOnlyList<PlayerOwnedServerData>>.Default.GetHashCode(this.<NewPlayerOwnedServers>k__BackingField);
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x0000F7A8 File Offset: 0x0000D9A8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerOwnedServersChanged && this.Equals((PlayerOwnedServersChanged)obj);
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0000F7C0 File Offset: 0x0000D9C0
	[CompilerGenerated]
	public bool Equals(PlayerOwnedServersChanged other)
	{
		return EqualityComparer<IReadOnlyList<PlayerOwnedServerData>>.Default.Equals(this.<OldPlayerOwnedServers>k__BackingField, other.<OldPlayerOwnedServers>k__BackingField) && EqualityComparer<IReadOnlyList<PlayerOwnedServerData>>.Default.Equals(this.<NewPlayerOwnedServers>k__BackingField, other.<NewPlayerOwnedServers>k__BackingField);
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0000F7F2 File Offset: 0x0000D9F2
	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<PlayerOwnedServerData> OldPlayerOwnedServers, out IReadOnlyList<PlayerOwnedServerData> NewPlayerOwnedServers)
	{
		OldPlayerOwnedServers = this.OldPlayerOwnedServers;
		NewPlayerOwnedServers = this.NewPlayerOwnedServers;
	}
}
