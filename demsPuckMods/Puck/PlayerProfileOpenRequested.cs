using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004DB RID: 1243
public readonly struct PlayerProfileOpenRequested : IEquatable<PlayerProfileOpenRequested>
{
	// Token: 0x06002D2B RID: 11563 RVA: 0x00075442 File Offset: 0x00073642
	public PlayerProfileOpenRequested(string SteamId)
	{
		this.SteamId = SteamId;
	}

	// Token: 0x170006E6 RID: 1766
	// (get) Token: 0x06002D2C RID: 11564 RVA: 0x0007544B File Offset: 0x0007364B
	// (set) Token: 0x06002D2D RID: 11565 RVA: 0x00075442 File Offset: 0x00073642
	public string SteamId { get; set; }

	// Token: 0x06002D2E RID: 11566 RVA: 0x00075454 File Offset: 0x00073654
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerProfileOpenRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D2F RID: 11567 RVA: 0x000754A0 File Offset: 0x000736A0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SteamId = ");
		builder.Append(this.SteamId);
		return true;
	}

	// Token: 0x06002D30 RID: 11568 RVA: 0x000754BC File Offset: 0x000736BC
	[CompilerGenerated]
	public static bool operator !=(PlayerProfileOpenRequested left, PlayerProfileOpenRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002D31 RID: 11569 RVA: 0x000754C8 File Offset: 0x000736C8
	[CompilerGenerated]
	public static bool operator ==(PlayerProfileOpenRequested left, PlayerProfileOpenRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D32 RID: 11570 RVA: 0x000754D2 File Offset: 0x000736D2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<SteamId>k__BackingField);
	}

	// Token: 0x06002D33 RID: 11571 RVA: 0x000754E4 File Offset: 0x000736E4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerProfileOpenRequested && this.Equals((PlayerProfileOpenRequested)obj);
	}

	// Token: 0x06002D34 RID: 11572 RVA: 0x000754FC File Offset: 0x000736FC
	[CompilerGenerated]
	public bool Equals(PlayerProfileOpenRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<SteamId>k__BackingField, other.<SteamId>k__BackingField);
	}

	// Token: 0x06002D35 RID: 11573 RVA: 0x00075514 File Offset: 0x00073714
	[CompilerGenerated]
	public void Deconstruct(out string SteamId)
	{
		SteamId = this.SteamId;
	}
}
