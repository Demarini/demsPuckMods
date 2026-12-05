using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000106 RID: 262
public readonly struct ServerMatchEndResponded : IEquatable<ServerMatchEndResponded>
{
	// Token: 0x0600094F RID: 2383 RVA: 0x00014A0C File Offset: 0x00012C0C
	public ServerMatchEndResponded(ServerMatchEndRequest Request, ServerMatchEndResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x06000950 RID: 2384 RVA: 0x00014A1C File Offset: 0x00012C1C
	// (set) Token: 0x06000951 RID: 2385 RVA: 0x00014A24 File Offset: 0x00012C24
	public ServerMatchEndRequest Request { get; set; }

	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x06000952 RID: 2386 RVA: 0x00014A2D File Offset: 0x00012C2D
	// (set) Token: 0x06000953 RID: 2387 RVA: 0x00014A35 File Offset: 0x00012C35
	public ServerMatchEndResponse Response { get; set; }

	// Token: 0x06000954 RID: 2388 RVA: 0x00014A40 File Offset: 0x00012C40
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerMatchEndResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x00014A8C File Offset: 0x00012C8C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x00014AC1 File Offset: 0x00012CC1
	[CompilerGenerated]
	public static bool operator !=(ServerMatchEndResponded left, ServerMatchEndResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x00014ACD File Offset: 0x00012CCD
	[CompilerGenerated]
	public static bool operator ==(ServerMatchEndResponded left, ServerMatchEndResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x00014AD7 File Offset: 0x00012CD7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerMatchEndRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<ServerMatchEndResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x00014B00 File Offset: 0x00012D00
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerMatchEndResponded && this.Equals((ServerMatchEndResponded)obj);
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x00014B18 File Offset: 0x00012D18
	[CompilerGenerated]
	public bool Equals(ServerMatchEndResponded other)
	{
		return EqualityComparer<ServerMatchEndRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<ServerMatchEndResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x00014B4A File Offset: 0x00012D4A
	[CompilerGenerated]
	public void Deconstruct(out ServerMatchEndRequest Request, out ServerMatchEndResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
