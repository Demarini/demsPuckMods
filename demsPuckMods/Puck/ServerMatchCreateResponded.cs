using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000104 RID: 260
public readonly struct ServerMatchCreateResponded : IEquatable<ServerMatchCreateResponded>
{
	// Token: 0x06000935 RID: 2357 RVA: 0x0001476C File Offset: 0x0001296C
	public ServerMatchCreateResponded(ServerMatchCreateRequest Request, ServerMatchCreateResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x06000936 RID: 2358 RVA: 0x0001477C File Offset: 0x0001297C
	// (set) Token: 0x06000937 RID: 2359 RVA: 0x00014784 File Offset: 0x00012984
	public ServerMatchCreateRequest Request { get; set; }

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x06000938 RID: 2360 RVA: 0x0001478D File Offset: 0x0001298D
	// (set) Token: 0x06000939 RID: 2361 RVA: 0x00014795 File Offset: 0x00012995
	public ServerMatchCreateResponse Response { get; set; }

	// Token: 0x0600093A RID: 2362 RVA: 0x000147A0 File Offset: 0x000129A0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerMatchCreateResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600093B RID: 2363 RVA: 0x000147EC File Offset: 0x000129EC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x0600093C RID: 2364 RVA: 0x00014821 File Offset: 0x00012A21
	[CompilerGenerated]
	public static bool operator !=(ServerMatchCreateResponded left, ServerMatchCreateResponded right)
	{
		return !(left == right);
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x0001482D File Offset: 0x00012A2D
	[CompilerGenerated]
	public static bool operator ==(ServerMatchCreateResponded left, ServerMatchCreateResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600093E RID: 2366 RVA: 0x00014837 File Offset: 0x00012A37
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerMatchCreateRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<ServerMatchCreateResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x0600093F RID: 2367 RVA: 0x00014860 File Offset: 0x00012A60
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerMatchCreateResponded && this.Equals((ServerMatchCreateResponded)obj);
	}

	// Token: 0x06000940 RID: 2368 RVA: 0x00014878 File Offset: 0x00012A78
	[CompilerGenerated]
	public bool Equals(ServerMatchCreateResponded other)
	{
		return EqualityComparer<ServerMatchCreateRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<ServerMatchCreateResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x000148AA File Offset: 0x00012AAA
	[CompilerGenerated]
	public void Deconstruct(out ServerMatchCreateRequest Request, out ServerMatchCreateResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
