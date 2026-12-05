using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001DB RID: 475
public readonly struct ConnectionRejected : IClientEvent, IEquatable<ConnectionRejected>
{
	// Token: 0x06000E20 RID: 3616 RVA: 0x0001EC63 File Offset: 0x0001CE63
	public ConnectionRejected(ConnectionRejection ConnectionRejection)
	{
		this.ConnectionRejection = ConnectionRejection;
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06000E21 RID: 3617 RVA: 0x0001EC6C File Offset: 0x0001CE6C
	// (set) Token: 0x06000E22 RID: 3618 RVA: 0x0001EC63 File Offset: 0x0001CE63
	public ConnectionRejection ConnectionRejection { get; set; }

	// Token: 0x06000E23 RID: 3619 RVA: 0x0001EC74 File Offset: 0x0001CE74
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ConnectionRejected");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x0001ECC0 File Offset: 0x0001CEC0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ConnectionRejection = ");
		builder.Append(this.ConnectionRejection);
		return true;
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x0001ECDC File Offset: 0x0001CEDC
	[CompilerGenerated]
	public static bool operator !=(ConnectionRejected left, ConnectionRejected right)
	{
		return !(left == right);
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x0001ECE8 File Offset: 0x0001CEE8
	[CompilerGenerated]
	public static bool operator ==(ConnectionRejected left, ConnectionRejected right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x0001ECF2 File Offset: 0x0001CEF2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ConnectionRejection>.Default.GetHashCode(this.<ConnectionRejection>k__BackingField);
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x0001ED04 File Offset: 0x0001CF04
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ConnectionRejected && this.Equals((ConnectionRejected)obj);
	}

	// Token: 0x06000E29 RID: 3625 RVA: 0x0001ED1C File Offset: 0x0001CF1C
	[CompilerGenerated]
	public bool Equals(ConnectionRejected other)
	{
		return EqualityComparer<ConnectionRejection>.Default.Equals(this.<ConnectionRejection>k__BackingField, other.<ConnectionRejection>k__BackingField);
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x0001ED34 File Offset: 0x0001CF34
	[CompilerGenerated]
	public void Deconstruct(out ConnectionRejection ConnectionRejection)
	{
		ConnectionRejection = this.ConnectionRejection;
	}
}
