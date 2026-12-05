using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000B5 RID: 181
public readonly struct ServerDeployFailed : IEquatable<ServerDeployFailed>
{
	// Token: 0x060005EA RID: 1514 RVA: 0x0000E5D3 File Offset: 0x0000C7D3
	public ServerDeployFailed(string Error)
	{
		this.Error = Error;
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x060005EB RID: 1515 RVA: 0x0000E5DC File Offset: 0x0000C7DC
	// (set) Token: 0x060005EC RID: 1516 RVA: 0x0000E5D3 File Offset: 0x0000C7D3
	public string Error { get; set; }

	// Token: 0x060005ED RID: 1517 RVA: 0x0000E5E4 File Offset: 0x0000C7E4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerDeployFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x0000E630 File Offset: 0x0000C830
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x0000E64C File Offset: 0x0000C84C
	[CompilerGenerated]
	public static bool operator !=(ServerDeployFailed left, ServerDeployFailed right)
	{
		return !(left == right);
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x0000E658 File Offset: 0x0000C858
	[CompilerGenerated]
	public static bool operator ==(ServerDeployFailed left, ServerDeployFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x0000E662 File Offset: 0x0000C862
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x0000E674 File Offset: 0x0000C874
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerDeployFailed && this.Equals((ServerDeployFailed)obj);
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x0000E68C File Offset: 0x0000C88C
	[CompilerGenerated]
	public bool Equals(ServerDeployFailed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
	[CompilerGenerated]
	public void Deconstruct(out string Error)
	{
		Error = this.Error;
	}
}
