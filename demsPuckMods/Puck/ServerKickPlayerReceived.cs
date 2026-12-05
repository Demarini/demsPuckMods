using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000EA RID: 234
public readonly struct ServerKickPlayerReceived : IEquatable<ServerKickPlayerReceived>
{
	// Token: 0x060007F6 RID: 2038 RVA: 0x000127FA File Offset: 0x000109FA
	public ServerKickPlayerReceived(ServerKickPlayerMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00012803 File Offset: 0x00010A03
	// (set) Token: 0x060007F8 RID: 2040 RVA: 0x000127FA File Offset: 0x000109FA
	public ServerKickPlayerMessage Message { get; set; }

	// Token: 0x060007F9 RID: 2041 RVA: 0x0001280C File Offset: 0x00010A0C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerKickPlayerReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00012858 File Offset: 0x00010A58
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00012874 File Offset: 0x00010A74
	[CompilerGenerated]
	public static bool operator !=(ServerKickPlayerReceived left, ServerKickPlayerReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x00012880 File Offset: 0x00010A80
	[CompilerGenerated]
	public static bool operator ==(ServerKickPlayerReceived left, ServerKickPlayerReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x0001288A File Offset: 0x00010A8A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerKickPlayerMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x0001289C File Offset: 0x00010A9C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerKickPlayerReceived && this.Equals((ServerKickPlayerReceived)obj);
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x000128B4 File Offset: 0x00010AB4
	[CompilerGenerated]
	public bool Equals(ServerKickPlayerReceived other)
	{
		return EqualityComparer<ServerKickPlayerMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x000128CC File Offset: 0x00010ACC
	[CompilerGenerated]
	public void Deconstruct(out ServerKickPlayerMessage Message)
	{
		Message = this.Message;
	}
}
