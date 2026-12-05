using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000EC RID: 236
public readonly struct ServerUnmutePlayerReceived : IEquatable<ServerUnmutePlayerReceived>
{
	// Token: 0x0600080C RID: 2060 RVA: 0x000129B2 File Offset: 0x00010BB2
	public ServerUnmutePlayerReceived(ServerUnmutePlayerMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x0600080D RID: 2061 RVA: 0x000129BB File Offset: 0x00010BBB
	// (set) Token: 0x0600080E RID: 2062 RVA: 0x000129B2 File Offset: 0x00010BB2
	public ServerUnmutePlayerMessage Message { get; set; }

	// Token: 0x0600080F RID: 2063 RVA: 0x000129C4 File Offset: 0x00010BC4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerUnmutePlayerReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x00012A10 File Offset: 0x00010C10
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x00012A2C File Offset: 0x00010C2C
	[CompilerGenerated]
	public static bool operator !=(ServerUnmutePlayerReceived left, ServerUnmutePlayerReceived right)
	{
		return !(left == right);
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x00012A38 File Offset: 0x00010C38
	[CompilerGenerated]
	public static bool operator ==(ServerUnmutePlayerReceived left, ServerUnmutePlayerReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00012A42 File Offset: 0x00010C42
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerUnmutePlayerMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x00012A54 File Offset: 0x00010C54
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerUnmutePlayerReceived && this.Equals((ServerUnmutePlayerReceived)obj);
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x00012A6C File Offset: 0x00010C6C
	[CompilerGenerated]
	public bool Equals(ServerUnmutePlayerReceived other)
	{
		return EqualityComparer<ServerUnmutePlayerMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x00012A84 File Offset: 0x00010C84
	[CompilerGenerated]
	public void Deconstruct(out ServerUnmutePlayerMessage Message)
	{
		Message = this.Message;
	}
}
