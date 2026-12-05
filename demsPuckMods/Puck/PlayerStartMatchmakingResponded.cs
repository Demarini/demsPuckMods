using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F4 RID: 244
public readonly struct PlayerStartMatchmakingResponded : IEquatable<PlayerStartMatchmakingResponded>
{
	// Token: 0x06000865 RID: 2149 RVA: 0x0001326C File Offset: 0x0001146C
	public PlayerStartMatchmakingResponded(PlayerStartMatchmakingRequest Request, PlayerStartMatchmakingResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x06000866 RID: 2150 RVA: 0x0001327C File Offset: 0x0001147C
	// (set) Token: 0x06000867 RID: 2151 RVA: 0x00013284 File Offset: 0x00011484
	public PlayerStartMatchmakingRequest Request { get; set; }

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x06000868 RID: 2152 RVA: 0x0001328D File Offset: 0x0001148D
	// (set) Token: 0x06000869 RID: 2153 RVA: 0x00013295 File Offset: 0x00011495
	public PlayerStartMatchmakingResponse Response { get; set; }

	// Token: 0x0600086A RID: 2154 RVA: 0x000132A0 File Offset: 0x000114A0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerStartMatchmakingResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x000132EC File Offset: 0x000114EC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x00013321 File Offset: 0x00011521
	[CompilerGenerated]
	public static bool operator !=(PlayerStartMatchmakingResponded left, PlayerStartMatchmakingResponded right)
	{
		return !(left == right);
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x0001332D File Offset: 0x0001152D
	[CompilerGenerated]
	public static bool operator ==(PlayerStartMatchmakingResponded left, PlayerStartMatchmakingResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x00013337 File Offset: 0x00011537
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerStartMatchmakingRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerStartMatchmakingResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x00013360 File Offset: 0x00011560
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerStartMatchmakingResponded && this.Equals((PlayerStartMatchmakingResponded)obj);
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x00013378 File Offset: 0x00011578
	[CompilerGenerated]
	public bool Equals(PlayerStartMatchmakingResponded other)
	{
		return EqualityComparer<PlayerStartMatchmakingRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerStartMatchmakingResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x000133AA File Offset: 0x000115AA
	[CompilerGenerated]
	public void Deconstruct(out PlayerStartMatchmakingRequest Request, out PlayerStartMatchmakingResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
