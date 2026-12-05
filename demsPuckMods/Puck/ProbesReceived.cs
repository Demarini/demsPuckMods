using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000AF RID: 175
public readonly struct ProbesReceived : IEquatable<ProbesReceived>
{
	// Token: 0x060005BC RID: 1468 RVA: 0x0000E1C1 File Offset: 0x0000C3C1
	public ProbesReceived(Probe[] Probes)
	{
		this.Probes = Probes;
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x060005BD RID: 1469 RVA: 0x0000E1CA File Offset: 0x0000C3CA
	// (set) Token: 0x060005BE RID: 1470 RVA: 0x0000E1C1 File Offset: 0x0000C3C1
	public Probe[] Probes { get; set; }

	// Token: 0x060005BF RID: 1471 RVA: 0x0000E1D4 File Offset: 0x0000C3D4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ProbesReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x0000E220 File Offset: 0x0000C420
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Probes = ");
		builder.Append(this.Probes);
		return true;
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x0000E23C File Offset: 0x0000C43C
	[CompilerGenerated]
	public static bool operator !=(ProbesReceived left, ProbesReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x0000E248 File Offset: 0x0000C448
	[CompilerGenerated]
	public static bool operator ==(ProbesReceived left, ProbesReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x0000E252 File Offset: 0x0000C452
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Probe[]>.Default.GetHashCode(this.<Probes>k__BackingField);
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x0000E264 File Offset: 0x0000C464
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ProbesReceived && this.Equals((ProbesReceived)obj);
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x0000E27C File Offset: 0x0000C47C
	[CompilerGenerated]
	public bool Equals(ProbesReceived other)
	{
		return EqualityComparer<Probe[]>.Default.Equals(this.<Probes>k__BackingField, other.<Probes>k__BackingField);
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x0000E294 File Offset: 0x0000C494
	[CompilerGenerated]
	public void Deconstruct(out Probe[] Probes)
	{
		Probes = this.Probes;
	}
}
