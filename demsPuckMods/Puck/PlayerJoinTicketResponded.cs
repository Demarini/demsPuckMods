using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F8 RID: 248
public readonly struct PlayerJoinTicketResponded : IEquatable<PlayerJoinTicketResponded>
{
	// Token: 0x06000899 RID: 2201 RVA: 0x000137AC File Offset: 0x000119AC
	public PlayerJoinTicketResponded(PlayerJoinTicketRequest Request, PlayerJoinTicketResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x0600089A RID: 2202 RVA: 0x000137BC File Offset: 0x000119BC
	// (set) Token: 0x0600089B RID: 2203 RVA: 0x000137C4 File Offset: 0x000119C4
	public PlayerJoinTicketRequest Request { get; set; }

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x0600089C RID: 2204 RVA: 0x000137CD File Offset: 0x000119CD
	// (set) Token: 0x0600089D RID: 2205 RVA: 0x000137D5 File Offset: 0x000119D5
	public PlayerJoinTicketResponse Response { get; set; }

	// Token: 0x0600089E RID: 2206 RVA: 0x000137E0 File Offset: 0x000119E0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerJoinTicketResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x0001382C File Offset: 0x00011A2C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x00013861 File Offset: 0x00011A61
	[CompilerGenerated]
	public static bool operator !=(PlayerJoinTicketResponded left, PlayerJoinTicketResponded right)
	{
		return !(left == right);
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x0001386D File Offset: 0x00011A6D
	[CompilerGenerated]
	public static bool operator ==(PlayerJoinTicketResponded left, PlayerJoinTicketResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x00013877 File Offset: 0x00011A77
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerJoinTicketRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerJoinTicketResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x000138A0 File Offset: 0x00011AA0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerJoinTicketResponded && this.Equals((PlayerJoinTicketResponded)obj);
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x000138B8 File Offset: 0x00011AB8
	[CompilerGenerated]
	public bool Equals(PlayerJoinTicketResponded other)
	{
		return EqualityComparer<PlayerJoinTicketRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerJoinTicketResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x000138EA File Offset: 0x00011AEA
	[CompilerGenerated]
	public void Deconstruct(out PlayerJoinTicketRequest Request, out PlayerJoinTicketResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
