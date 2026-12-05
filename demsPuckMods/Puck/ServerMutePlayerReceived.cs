using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000EB RID: 235
public readonly struct ServerMutePlayerReceived : IEquatable<ServerMutePlayerReceived>
{
	// Token: 0x06000801 RID: 2049 RVA: 0x000128D6 File Offset: 0x00010AD6
	public ServerMutePlayerReceived(ServerMutePlayerMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06000802 RID: 2050 RVA: 0x000128DF File Offset: 0x00010ADF
	// (set) Token: 0x06000803 RID: 2051 RVA: 0x000128D6 File Offset: 0x00010AD6
	public ServerMutePlayerMessage Message { get; set; }

	// Token: 0x06000804 RID: 2052 RVA: 0x000128E8 File Offset: 0x00010AE8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerMutePlayerReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x00012934 File Offset: 0x00010B34
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x00012950 File Offset: 0x00010B50
	[CompilerGenerated]
	public static bool operator !=(ServerMutePlayerReceived left, ServerMutePlayerReceived right)
	{
		return !(left == right);
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x0001295C File Offset: 0x00010B5C
	[CompilerGenerated]
	public static bool operator ==(ServerMutePlayerReceived left, ServerMutePlayerReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x00012966 File Offset: 0x00010B66
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerMutePlayerMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x00012978 File Offset: 0x00010B78
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerMutePlayerReceived && this.Equals((ServerMutePlayerReceived)obj);
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00012990 File Offset: 0x00010B90
	[CompilerGenerated]
	public bool Equals(ServerMutePlayerReceived other)
	{
		return EqualityComparer<ServerMutePlayerMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x000129A8 File Offset: 0x00010BA8
	[CompilerGenerated]
	public void Deconstruct(out ServerMutePlayerMessage Message)
	{
		Message = this.Message;
	}
}
