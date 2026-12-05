using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000107 RID: 263
public readonly struct ServerMatchCancelResponded : IEquatable<ServerMatchCancelResponded>
{
	// Token: 0x0600095C RID: 2396 RVA: 0x00014B5C File Offset: 0x00012D5C
	public ServerMatchCancelResponded(ServerMatchCancelRequest Request, ServerMatchCancelResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x0600095D RID: 2397 RVA: 0x00014B6C File Offset: 0x00012D6C
	// (set) Token: 0x0600095E RID: 2398 RVA: 0x00014B74 File Offset: 0x00012D74
	public ServerMatchCancelRequest Request { get; set; }

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x0600095F RID: 2399 RVA: 0x00014B7D File Offset: 0x00012D7D
	// (set) Token: 0x06000960 RID: 2400 RVA: 0x00014B85 File Offset: 0x00012D85
	public ServerMatchCancelResponse Response { get; set; }

	// Token: 0x06000961 RID: 2401 RVA: 0x00014B90 File Offset: 0x00012D90
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerMatchCancelResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x00014BDC File Offset: 0x00012DDC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x00014C11 File Offset: 0x00012E11
	[CompilerGenerated]
	public static bool operator !=(ServerMatchCancelResponded left, ServerMatchCancelResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x00014C1D File Offset: 0x00012E1D
	[CompilerGenerated]
	public static bool operator ==(ServerMatchCancelResponded left, ServerMatchCancelResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x00014C27 File Offset: 0x00012E27
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerMatchCancelRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<ServerMatchCancelResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x00014C50 File Offset: 0x00012E50
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerMatchCancelResponded && this.Equals((ServerMatchCancelResponded)obj);
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x00014C68 File Offset: 0x00012E68
	[CompilerGenerated]
	public bool Equals(ServerMatchCancelResponded other)
	{
		return EqualityComparer<ServerMatchCancelRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<ServerMatchCancelResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x00014C9A File Offset: 0x00012E9A
	[CompilerGenerated]
	public void Deconstruct(out ServerMatchCancelRequest Request, out ServerMatchCancelResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
