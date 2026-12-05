using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000103 RID: 259
public readonly struct ServerConnectionApprovalResponded : IEquatable<ServerConnectionApprovalResponded>
{
	// Token: 0x06000928 RID: 2344 RVA: 0x0001461C File Offset: 0x0001281C
	public ServerConnectionApprovalResponded(ServerConnectionApprovalRequest Request, ServerConnectionApprovalResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06000929 RID: 2345 RVA: 0x0001462C File Offset: 0x0001282C
	// (set) Token: 0x0600092A RID: 2346 RVA: 0x00014634 File Offset: 0x00012834
	public ServerConnectionApprovalRequest Request { get; set; }

	// Token: 0x170001AD RID: 429
	// (get) Token: 0x0600092B RID: 2347 RVA: 0x0001463D File Offset: 0x0001283D
	// (set) Token: 0x0600092C RID: 2348 RVA: 0x00014645 File Offset: 0x00012845
	public ServerConnectionApprovalResponse Response { get; set; }

	// Token: 0x0600092D RID: 2349 RVA: 0x00014650 File Offset: 0x00012850
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerConnectionApprovalResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0001469C File Offset: 0x0001289C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x000146D1 File Offset: 0x000128D1
	[CompilerGenerated]
	public static bool operator !=(ServerConnectionApprovalResponded left, ServerConnectionApprovalResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x000146DD File Offset: 0x000128DD
	[CompilerGenerated]
	public static bool operator ==(ServerConnectionApprovalResponded left, ServerConnectionApprovalResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x000146E7 File Offset: 0x000128E7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerConnectionApprovalRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<ServerConnectionApprovalResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x00014710 File Offset: 0x00012910
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerConnectionApprovalResponded && this.Equals((ServerConnectionApprovalResponded)obj);
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x00014728 File Offset: 0x00012928
	[CompilerGenerated]
	public bool Equals(ServerConnectionApprovalResponded other)
	{
		return EqualityComparer<ServerConnectionApprovalRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<ServerConnectionApprovalResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x0001475A File Offset: 0x0001295A
	[CompilerGenerated]
	public void Deconstruct(out ServerConnectionApprovalRequest Request, out ServerConnectionApprovalResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
