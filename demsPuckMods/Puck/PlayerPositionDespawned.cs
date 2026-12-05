using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000338 RID: 824
public readonly struct PlayerPositionDespawned : IEveryoneEvent, IEquatable<PlayerPositionDespawned>
{
	// Token: 0x06001BAF RID: 7087 RVA: 0x00047D5F File Offset: 0x00045F5F
	public PlayerPositionDespawned(PlayerPosition PlayerPosition)
	{
		this.PlayerPosition = PlayerPosition;
	}

	// Token: 0x1700046F RID: 1135
	// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x00047D68 File Offset: 0x00045F68
	// (set) Token: 0x06001BB1 RID: 7089 RVA: 0x00047D5F File Offset: 0x00045F5F
	public PlayerPosition PlayerPosition { get; set; }

	// Token: 0x06001BB2 RID: 7090 RVA: 0x00047D70 File Offset: 0x00045F70
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPositionDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001BB3 RID: 7091 RVA: 0x00047DBC File Offset: 0x00045FBC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerPosition = ");
		builder.Append(this.PlayerPosition);
		return true;
	}

	// Token: 0x06001BB4 RID: 7092 RVA: 0x00047DD8 File Offset: 0x00045FD8
	[CompilerGenerated]
	public static bool operator !=(PlayerPositionDespawned left, PlayerPositionDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001BB5 RID: 7093 RVA: 0x00047DE4 File Offset: 0x00045FE4
	[CompilerGenerated]
	public static bool operator ==(PlayerPositionDespawned left, PlayerPositionDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001BB6 RID: 7094 RVA: 0x00047DEE File Offset: 0x00045FEE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerPosition>.Default.GetHashCode(this.<PlayerPosition>k__BackingField);
	}

	// Token: 0x06001BB7 RID: 7095 RVA: 0x00047E00 File Offset: 0x00046000
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPositionDespawned && this.Equals((PlayerPositionDespawned)obj);
	}

	// Token: 0x06001BB8 RID: 7096 RVA: 0x00047E18 File Offset: 0x00046018
	[CompilerGenerated]
	public bool Equals(PlayerPositionDespawned other)
	{
		return EqualityComparer<PlayerPosition>.Default.Equals(this.<PlayerPosition>k__BackingField, other.<PlayerPosition>k__BackingField);
	}

	// Token: 0x06001BB9 RID: 7097 RVA: 0x00047E30 File Offset: 0x00046030
	[CompilerGenerated]
	public void Deconstruct(out PlayerPosition PlayerPosition)
	{
		PlayerPosition = this.PlayerPosition;
	}
}
