using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000E9 RID: 233
public readonly struct ServerDataReceived : IEquatable<ServerDataReceived>
{
	// Token: 0x060007EB RID: 2027 RVA: 0x0001271E File Offset: 0x0001091E
	public ServerDataReceived(ServerDataMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x060007EC RID: 2028 RVA: 0x00012727 File Offset: 0x00010927
	// (set) Token: 0x060007ED RID: 2029 RVA: 0x0001271E File Offset: 0x0001091E
	public ServerDataMessage Message { get; set; }

	// Token: 0x060007EE RID: 2030 RVA: 0x00012730 File Offset: 0x00010930
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerDataReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x0001277C File Offset: 0x0001097C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00012798 File Offset: 0x00010998
	[CompilerGenerated]
	public static bool operator !=(ServerDataReceived left, ServerDataReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x000127A4 File Offset: 0x000109A4
	[CompilerGenerated]
	public static bool operator ==(ServerDataReceived left, ServerDataReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x000127AE File Offset: 0x000109AE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerDataMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x000127C0 File Offset: 0x000109C0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerDataReceived && this.Equals((ServerDataReceived)obj);
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x000127D8 File Offset: 0x000109D8
	[CompilerGenerated]
	public bool Equals(ServerDataReceived other)
	{
		return EqualityComparer<ServerDataMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x000127F0 File Offset: 0x000109F0
	[CompilerGenerated]
	public void Deconstruct(out ServerDataMessage Message)
	{
		Message = this.Message;
	}
}
