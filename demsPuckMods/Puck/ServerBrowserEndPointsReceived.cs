using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000403 RID: 1027
public readonly struct ServerBrowserEndPointsReceived : IEquatable<ServerBrowserEndPointsReceived>
{
	// Token: 0x060023A2 RID: 9122 RVA: 0x0006285B File Offset: 0x00060A5B
	public ServerBrowserEndPointsReceived(EndPoint[] EndPoints)
	{
		this.EndPoints = EndPoints;
	}

	// Token: 0x17000590 RID: 1424
	// (get) Token: 0x060023A3 RID: 9123 RVA: 0x00062864 File Offset: 0x00060A64
	// (set) Token: 0x060023A4 RID: 9124 RVA: 0x0006285B File Offset: 0x00060A5B
	public EndPoint[] EndPoints { get; set; }

	// Token: 0x060023A5 RID: 9125 RVA: 0x0006286C File Offset: 0x00060A6C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerBrowserEndPointsReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060023A6 RID: 9126 RVA: 0x000628B8 File Offset: 0x00060AB8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("EndPoints = ");
		builder.Append(this.EndPoints);
		return true;
	}

	// Token: 0x060023A7 RID: 9127 RVA: 0x000628D4 File Offset: 0x00060AD4
	[CompilerGenerated]
	public static bool operator !=(ServerBrowserEndPointsReceived left, ServerBrowserEndPointsReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060023A8 RID: 9128 RVA: 0x000628E0 File Offset: 0x00060AE0
	[CompilerGenerated]
	public static bool operator ==(ServerBrowserEndPointsReceived left, ServerBrowserEndPointsReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060023A9 RID: 9129 RVA: 0x000628EA File Offset: 0x00060AEA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<EndPoint[]>.Default.GetHashCode(this.<EndPoints>k__BackingField);
	}

	// Token: 0x060023AA RID: 9130 RVA: 0x000628FC File Offset: 0x00060AFC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerBrowserEndPointsReceived && this.Equals((ServerBrowserEndPointsReceived)obj);
	}

	// Token: 0x060023AB RID: 9131 RVA: 0x00062914 File Offset: 0x00060B14
	[CompilerGenerated]
	public bool Equals(ServerBrowserEndPointsReceived other)
	{
		return EqualityComparer<EndPoint[]>.Default.Equals(this.<EndPoints>k__BackingField, other.<EndPoints>k__BackingField);
	}

	// Token: 0x060023AC RID: 9132 RVA: 0x0006292C File Offset: 0x00060B2C
	[CompilerGenerated]
	public void Deconstruct(out EndPoint[] EndPoints)
	{
		EndPoints = this.EndPoints;
	}
}
