using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F5 RID: 245
public readonly struct PlayerStopMatchmakingResponded : IEquatable<PlayerStopMatchmakingResponded>
{
	// Token: 0x06000872 RID: 2162 RVA: 0x000133BC File Offset: 0x000115BC
	public PlayerStopMatchmakingResponded(PlayerStopMatchmakingRequest Request, PlayerStopMatchmakingResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x06000873 RID: 2163 RVA: 0x000133CC File Offset: 0x000115CC
	// (set) Token: 0x06000874 RID: 2164 RVA: 0x000133D4 File Offset: 0x000115D4
	public PlayerStopMatchmakingRequest Request { get; set; }

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x06000875 RID: 2165 RVA: 0x000133DD File Offset: 0x000115DD
	// (set) Token: 0x06000876 RID: 2166 RVA: 0x000133E5 File Offset: 0x000115E5
	public PlayerStopMatchmakingResponse Response { get; set; }

	// Token: 0x06000877 RID: 2167 RVA: 0x000133F0 File Offset: 0x000115F0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerStopMatchmakingResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0001343C File Offset: 0x0001163C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x00013471 File Offset: 0x00011671
	[CompilerGenerated]
	public static bool operator !=(PlayerStopMatchmakingResponded left, PlayerStopMatchmakingResponded right)
	{
		return !(left == right);
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x0001347D File Offset: 0x0001167D
	[CompilerGenerated]
	public static bool operator ==(PlayerStopMatchmakingResponded left, PlayerStopMatchmakingResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x00013487 File Offset: 0x00011687
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerStopMatchmakingRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerStopMatchmakingResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x000134B0 File Offset: 0x000116B0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerStopMatchmakingResponded && this.Equals((PlayerStopMatchmakingResponded)obj);
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x000134C8 File Offset: 0x000116C8
	[CompilerGenerated]
	public bool Equals(PlayerStopMatchmakingResponded other)
	{
		return EqualityComparer<PlayerStopMatchmakingRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerStopMatchmakingResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x000134FA File Offset: 0x000116FA
	[CompilerGenerated]
	public void Deconstruct(out PlayerStopMatchmakingRequest Request, out PlayerStopMatchmakingResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
