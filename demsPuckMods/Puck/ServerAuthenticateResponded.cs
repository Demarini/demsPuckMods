using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000108 RID: 264
public readonly struct ServerAuthenticateResponded : IEquatable<ServerAuthenticateResponded>
{
	// Token: 0x06000969 RID: 2409 RVA: 0x00014CAC File Offset: 0x00012EAC
	public ServerAuthenticateResponded(ServerAuthenticateRequest Request, ServerAuthenticateResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x0600096A RID: 2410 RVA: 0x00014CBC File Offset: 0x00012EBC
	// (set) Token: 0x0600096B RID: 2411 RVA: 0x00014CC4 File Offset: 0x00012EC4
	public ServerAuthenticateRequest Request { get; set; }

	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x0600096C RID: 2412 RVA: 0x00014CCD File Offset: 0x00012ECD
	// (set) Token: 0x0600096D RID: 2413 RVA: 0x00014CD5 File Offset: 0x00012ED5
	public ServerAuthenticateResponse Response { get; set; }

	// Token: 0x0600096E RID: 2414 RVA: 0x00014CE0 File Offset: 0x00012EE0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerAuthenticateResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x00014D2C File Offset: 0x00012F2C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000970 RID: 2416 RVA: 0x00014D61 File Offset: 0x00012F61
	[CompilerGenerated]
	public static bool operator !=(ServerAuthenticateResponded left, ServerAuthenticateResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x00014D6D File Offset: 0x00012F6D
	[CompilerGenerated]
	public static bool operator ==(ServerAuthenticateResponded left, ServerAuthenticateResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x00014D77 File Offset: 0x00012F77
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerAuthenticateRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<ServerAuthenticateResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x00014DA0 File Offset: 0x00012FA0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerAuthenticateResponded && this.Equals((ServerAuthenticateResponded)obj);
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x00014DB8 File Offset: 0x00012FB8
	[CompilerGenerated]
	public bool Equals(ServerAuthenticateResponded other)
	{
		return EqualityComparer<ServerAuthenticateRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<ServerAuthenticateResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x00014DEA File Offset: 0x00012FEA
	[CompilerGenerated]
	public void Deconstruct(out ServerAuthenticateRequest Request, out ServerAuthenticateResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
