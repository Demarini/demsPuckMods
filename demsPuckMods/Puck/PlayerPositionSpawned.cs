using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000339 RID: 825
public readonly struct PlayerPositionSpawned : IEveryoneEvent, IEquatable<PlayerPositionSpawned>
{
	// Token: 0x06001BBA RID: 7098 RVA: 0x00047E3A File Offset: 0x0004603A
	public PlayerPositionSpawned(PlayerPosition PlayerPosition)
	{
		this.PlayerPosition = PlayerPosition;
	}

	// Token: 0x17000470 RID: 1136
	// (get) Token: 0x06001BBB RID: 7099 RVA: 0x00047E43 File Offset: 0x00046043
	// (set) Token: 0x06001BBC RID: 7100 RVA: 0x00047E3A File Offset: 0x0004603A
	public PlayerPosition PlayerPosition { get; set; }

	// Token: 0x06001BBD RID: 7101 RVA: 0x00047E4C File Offset: 0x0004604C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPositionSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001BBE RID: 7102 RVA: 0x00047E98 File Offset: 0x00046098
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerPosition = ");
		builder.Append(this.PlayerPosition);
		return true;
	}

	// Token: 0x06001BBF RID: 7103 RVA: 0x00047EB4 File Offset: 0x000460B4
	[CompilerGenerated]
	public static bool operator !=(PlayerPositionSpawned left, PlayerPositionSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001BC0 RID: 7104 RVA: 0x00047EC0 File Offset: 0x000460C0
	[CompilerGenerated]
	public static bool operator ==(PlayerPositionSpawned left, PlayerPositionSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001BC1 RID: 7105 RVA: 0x00047ECA File Offset: 0x000460CA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerPosition>.Default.GetHashCode(this.<PlayerPosition>k__BackingField);
	}

	// Token: 0x06001BC2 RID: 7106 RVA: 0x00047EDC File Offset: 0x000460DC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPositionSpawned && this.Equals((PlayerPositionSpawned)obj);
	}

	// Token: 0x06001BC3 RID: 7107 RVA: 0x00047EF4 File Offset: 0x000460F4
	[CompilerGenerated]
	public bool Equals(PlayerPositionSpawned other)
	{
		return EqualityComparer<PlayerPosition>.Default.Equals(this.<PlayerPosition>k__BackingField, other.<PlayerPosition>k__BackingField);
	}

	// Token: 0x06001BC4 RID: 7108 RVA: 0x00047F0C File Offset: 0x0004610C
	[CompilerGenerated]
	public void Deconstruct(out PlayerPosition PlayerPosition)
	{
		PlayerPosition = this.PlayerPosition;
	}
}
