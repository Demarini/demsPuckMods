using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000105 RID: 261
public readonly struct ServerMatchStartResponded : IEquatable<ServerMatchStartResponded>
{
	// Token: 0x06000942 RID: 2370 RVA: 0x000148BC File Offset: 0x00012ABC
	public ServerMatchStartResponded(ServerMatchStartRequest Request, ServerMatchStartResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x06000943 RID: 2371 RVA: 0x000148CC File Offset: 0x00012ACC
	// (set) Token: 0x06000944 RID: 2372 RVA: 0x000148D4 File Offset: 0x00012AD4
	public ServerMatchStartRequest Request { get; set; }

	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x06000945 RID: 2373 RVA: 0x000148DD File Offset: 0x00012ADD
	// (set) Token: 0x06000946 RID: 2374 RVA: 0x000148E5 File Offset: 0x00012AE5
	public ServerMatchStartResponse Response { get; set; }

	// Token: 0x06000947 RID: 2375 RVA: 0x000148F0 File Offset: 0x00012AF0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerMatchStartResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x0001493C File Offset: 0x00012B3C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x00014971 File Offset: 0x00012B71
	[CompilerGenerated]
	public static bool operator !=(ServerMatchStartResponded left, ServerMatchStartResponded right)
	{
		return !(left == right);
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x0001497D File Offset: 0x00012B7D
	[CompilerGenerated]
	public static bool operator ==(ServerMatchStartResponded left, ServerMatchStartResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x00014987 File Offset: 0x00012B87
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerMatchStartRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<ServerMatchStartResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x000149B0 File Offset: 0x00012BB0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerMatchStartResponded && this.Equals((ServerMatchStartResponded)obj);
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x000149C8 File Offset: 0x00012BC8
	[CompilerGenerated]
	public bool Equals(ServerMatchStartResponded other)
	{
		return EqualityComparer<ServerMatchStartRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<ServerMatchStartResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x000149FA File Offset: 0x00012BFA
	[CompilerGenerated]
	public void Deconstruct(out ServerMatchStartRequest Request, out ServerMatchStartResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
