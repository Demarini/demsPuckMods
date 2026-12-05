using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000102 RID: 258
public readonly struct PlayerGetServerBrowserEndPointsResponded : IEquatable<PlayerGetServerBrowserEndPointsResponded>
{
	// Token: 0x0600091B RID: 2331 RVA: 0x000144CC File Offset: 0x000126CC
	public PlayerGetServerBrowserEndPointsResponded(PlayerGetServerBrowserEndPointsRequest Request, ServerBrowserEndPointsResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x0600091C RID: 2332 RVA: 0x000144DC File Offset: 0x000126DC
	// (set) Token: 0x0600091D RID: 2333 RVA: 0x000144E4 File Offset: 0x000126E4
	public PlayerGetServerBrowserEndPointsRequest Request { get; set; }

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x0600091E RID: 2334 RVA: 0x000144ED File Offset: 0x000126ED
	// (set) Token: 0x0600091F RID: 2335 RVA: 0x000144F5 File Offset: 0x000126F5
	public ServerBrowserEndPointsResponse Response { get; set; }

	// Token: 0x06000920 RID: 2336 RVA: 0x00014500 File Offset: 0x00012700
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGetServerBrowserEndPointsResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000921 RID: 2337 RVA: 0x0001454C File Offset: 0x0001274C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000922 RID: 2338 RVA: 0x00014581 File Offset: 0x00012781
	[CompilerGenerated]
	public static bool operator !=(PlayerGetServerBrowserEndPointsResponded left, PlayerGetServerBrowserEndPointsResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x0001458D File Offset: 0x0001278D
	[CompilerGenerated]
	public static bool operator ==(PlayerGetServerBrowserEndPointsResponded left, PlayerGetServerBrowserEndPointsResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000924 RID: 2340 RVA: 0x00014597 File Offset: 0x00012797
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerGetServerBrowserEndPointsRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<ServerBrowserEndPointsResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x000145C0 File Offset: 0x000127C0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGetServerBrowserEndPointsResponded && this.Equals((PlayerGetServerBrowserEndPointsResponded)obj);
	}

	// Token: 0x06000926 RID: 2342 RVA: 0x000145D8 File Offset: 0x000127D8
	[CompilerGenerated]
	public bool Equals(PlayerGetServerBrowserEndPointsResponded other)
	{
		return EqualityComparer<PlayerGetServerBrowserEndPointsRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<ServerBrowserEndPointsResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000927 RID: 2343 RVA: 0x0001460A File Offset: 0x0001280A
	[CompilerGenerated]
	public void Deconstruct(out PlayerGetServerBrowserEndPointsRequest Request, out ServerBrowserEndPointsResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
