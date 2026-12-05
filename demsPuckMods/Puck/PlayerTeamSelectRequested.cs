using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000349 RID: 841
public readonly struct PlayerTeamSelectRequested : IServerEvent, IEquatable<PlayerTeamSelectRequested>
{
	// Token: 0x06001CA4 RID: 7332 RVA: 0x00049AC5 File Offset: 0x00047CC5
	public PlayerTeamSelectRequested(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x1700049D RID: 1181
	// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x00049ACE File Offset: 0x00047CCE
	// (set) Token: 0x06001CA6 RID: 7334 RVA: 0x00049AC5 File Offset: 0x00047CC5
	public Player Player { get; set; }

	// Token: 0x06001CA7 RID: 7335 RVA: 0x00049AD8 File Offset: 0x00047CD8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerTeamSelectRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001CA8 RID: 7336 RVA: 0x00049B24 File Offset: 0x00047D24
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06001CA9 RID: 7337 RVA: 0x00049B40 File Offset: 0x00047D40
	[CompilerGenerated]
	public static bool operator !=(PlayerTeamSelectRequested left, PlayerTeamSelectRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001CAA RID: 7338 RVA: 0x00049B4C File Offset: 0x00047D4C
	[CompilerGenerated]
	public static bool operator ==(PlayerTeamSelectRequested left, PlayerTeamSelectRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001CAB RID: 7339 RVA: 0x00049B56 File Offset: 0x00047D56
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06001CAC RID: 7340 RVA: 0x00049B68 File Offset: 0x00047D68
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerTeamSelectRequested && this.Equals((PlayerTeamSelectRequested)obj);
	}

	// Token: 0x06001CAD RID: 7341 RVA: 0x00049B80 File Offset: 0x00047D80
	[CompilerGenerated]
	public bool Equals(PlayerTeamSelectRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001CAE RID: 7342 RVA: 0x00049B98 File Offset: 0x00047D98
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
