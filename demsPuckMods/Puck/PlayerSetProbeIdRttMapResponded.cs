using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F7 RID: 247
public readonly struct PlayerSetProbeIdRttMapResponded : IEquatable<PlayerSetProbeIdRttMapResponded>
{
	// Token: 0x0600088C RID: 2188 RVA: 0x0001365C File Offset: 0x0001185C
	public PlayerSetProbeIdRttMapResponded(PlayerSetProbeIdRttMapRequest Request, PlayerSetProbeIdRttMapResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x0600088D RID: 2189 RVA: 0x0001366C File Offset: 0x0001186C
	// (set) Token: 0x0600088E RID: 2190 RVA: 0x00013674 File Offset: 0x00011874
	public PlayerSetProbeIdRttMapRequest Request { get; set; }

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x0600088F RID: 2191 RVA: 0x0001367D File Offset: 0x0001187D
	// (set) Token: 0x06000890 RID: 2192 RVA: 0x00013685 File Offset: 0x00011885
	public PlayerSetProbeIdRttMapResponse Response { get; set; }

	// Token: 0x06000891 RID: 2193 RVA: 0x00013690 File Offset: 0x00011890
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSetProbeIdRttMapResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x000136DC File Offset: 0x000118DC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x00013711 File Offset: 0x00011911
	[CompilerGenerated]
	public static bool operator !=(PlayerSetProbeIdRttMapResponded left, PlayerSetProbeIdRttMapResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0001371D File Offset: 0x0001191D
	[CompilerGenerated]
	public static bool operator ==(PlayerSetProbeIdRttMapResponded left, PlayerSetProbeIdRttMapResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x00013727 File Offset: 0x00011927
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerSetProbeIdRttMapRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerSetProbeIdRttMapResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x00013750 File Offset: 0x00011950
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerSetProbeIdRttMapResponded && this.Equals((PlayerSetProbeIdRttMapResponded)obj);
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x00013768 File Offset: 0x00011968
	[CompilerGenerated]
	public bool Equals(PlayerSetProbeIdRttMapResponded other)
	{
		return EqualityComparer<PlayerSetProbeIdRttMapRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerSetProbeIdRttMapResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x0001379A File Offset: 0x0001199A
	[CompilerGenerated]
	public void Deconstruct(out PlayerSetProbeIdRttMapRequest Request, out PlayerSetProbeIdRttMapResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
