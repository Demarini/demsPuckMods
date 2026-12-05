using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000109 RID: 265
public readonly struct ServerUnauthenticateResponded : IEquatable<ServerUnauthenticateResponded>
{
	// Token: 0x06000976 RID: 2422 RVA: 0x00014DFC File Offset: 0x00012FFC
	public ServerUnauthenticateResponded(ServerUnauthenticateRequest Request, ServerUnauthenticateResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x06000977 RID: 2423 RVA: 0x00014E0C File Offset: 0x0001300C
	// (set) Token: 0x06000978 RID: 2424 RVA: 0x00014E14 File Offset: 0x00013014
	public ServerUnauthenticateRequest Request { get; set; }

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x06000979 RID: 2425 RVA: 0x00014E1D File Offset: 0x0001301D
	// (set) Token: 0x0600097A RID: 2426 RVA: 0x00014E25 File Offset: 0x00013025
	public ServerUnauthenticateResponse Response { get; set; }

	// Token: 0x0600097B RID: 2427 RVA: 0x00014E30 File Offset: 0x00013030
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerUnauthenticateResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x00014E7C File Offset: 0x0001307C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x00014EB1 File Offset: 0x000130B1
	[CompilerGenerated]
	public static bool operator !=(ServerUnauthenticateResponded left, ServerUnauthenticateResponded right)
	{
		return !(left == right);
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x00014EBD File Offset: 0x000130BD
	[CompilerGenerated]
	public static bool operator ==(ServerUnauthenticateResponded left, ServerUnauthenticateResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x00014EC7 File Offset: 0x000130C7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerUnauthenticateRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<ServerUnauthenticateResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x00014EF0 File Offset: 0x000130F0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerUnauthenticateResponded && this.Equals((ServerUnauthenticateResponded)obj);
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x00014F08 File Offset: 0x00013108
	[CompilerGenerated]
	public bool Equals(ServerUnauthenticateResponded other)
	{
		return EqualityComparer<ServerUnauthenticateRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<ServerUnauthenticateResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x00014F3A File Offset: 0x0001313A
	[CompilerGenerated]
	public void Deconstruct(out ServerUnauthenticateRequest Request, out ServerUnauthenticateResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
