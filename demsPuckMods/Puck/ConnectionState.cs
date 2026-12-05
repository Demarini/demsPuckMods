using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001F2 RID: 498
public readonly struct ConnectionState : IEquatable<ConnectionState>
{
	// Token: 0x1700029A RID: 666
	// (get) Token: 0x06000EDF RID: 3807 RVA: 0x000201E6 File Offset: 0x0001E3E6
	// (set) Token: 0x06000EE0 RID: 3808 RVA: 0x000201EE File Offset: 0x0001E3EE
	public Connection Connection { get; set; }

	// Token: 0x1700029B RID: 667
	// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x000201F7 File Offset: 0x0001E3F7
	// (set) Token: 0x06000EE2 RID: 3810 RVA: 0x000201FF File Offset: 0x0001E3FF
	public ConnectionPhase Phase { get; set; }

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x00020208 File Offset: 0x0001E408
	public bool IsConnecting
	{
		get
		{
			return this.Phase == ConnectionPhase.RequestingTicket || this.Phase == ConnectionPhase.Connecting || this.Phase == ConnectionPhase.Synchronizing;
		}
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x00020227 File Offset: 0x0001E427
	public ConnectionState()
	{
		this.Connection = null;
		this.Phase = ConnectionPhase.Disconnected;
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x00020238 File Offset: 0x0001E438
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ConnectionState");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x00020284 File Offset: 0x0001E484
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Connection = ");
		builder.Append(this.Connection);
		builder.Append(", Phase = ");
		builder.Append(this.Phase.ToString());
		builder.Append(", IsConnecting = ");
		builder.Append(this.IsConnecting.ToString());
		return true;
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x000202F9 File Offset: 0x0001E4F9
	[CompilerGenerated]
	public static bool operator !=(ConnectionState left, ConnectionState right)
	{
		return !(left == right);
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x00020305 File Offset: 0x0001E505
	[CompilerGenerated]
	public static bool operator ==(ConnectionState left, ConnectionState right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x0002030F File Offset: 0x0001E50F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Connection>.Default.GetHashCode(this.<Connection>k__BackingField) * -1521134295 + EqualityComparer<ConnectionPhase>.Default.GetHashCode(this.<Phase>k__BackingField);
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x00020338 File Offset: 0x0001E538
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ConnectionState && this.Equals((ConnectionState)obj);
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x00020350 File Offset: 0x0001E550
	[CompilerGenerated]
	public bool Equals(ConnectionState other)
	{
		return EqualityComparer<Connection>.Default.Equals(this.<Connection>k__BackingField, other.<Connection>k__BackingField) && EqualityComparer<ConnectionPhase>.Default.Equals(this.<Phase>k__BackingField, other.<Phase>k__BackingField);
	}
}
