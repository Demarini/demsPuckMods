using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000B3 RID: 179
public readonly struct ProbeRttMeasurementChanged : IEquatable<ProbeRttMeasurementChanged>
{
	// Token: 0x060005DD RID: 1501 RVA: 0x0000E456 File Offset: 0x0000C656
	public ProbeRttMeasurementChanged(ProbeRttMeasurement OldProbeRttMeasurement, ProbeRttMeasurement NewProbeRttMeasurement)
	{
		this.OldProbeRttMeasurement = OldProbeRttMeasurement;
		this.NewProbeRttMeasurement = NewProbeRttMeasurement;
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x060005DE RID: 1502 RVA: 0x0000E466 File Offset: 0x0000C666
	// (set) Token: 0x060005DF RID: 1503 RVA: 0x0000E46E File Offset: 0x0000C66E
	public ProbeRttMeasurement OldProbeRttMeasurement { get; set; }

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0000E477 File Offset: 0x0000C677
	// (set) Token: 0x060005E1 RID: 1505 RVA: 0x0000E47F File Offset: 0x0000C67F
	public ProbeRttMeasurement NewProbeRttMeasurement { get; set; }

	// Token: 0x060005E2 RID: 1506 RVA: 0x0000E488 File Offset: 0x0000C688
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ProbeRttMeasurementChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x0000E4D4 File Offset: 0x0000C6D4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldProbeRttMeasurement = ");
		builder.Append(this.OldProbeRttMeasurement.ToString());
		builder.Append(", NewProbeRttMeasurement = ");
		builder.Append(this.NewProbeRttMeasurement.ToString());
		return true;
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x0000E530 File Offset: 0x0000C730
	[CompilerGenerated]
	public static bool operator !=(ProbeRttMeasurementChanged left, ProbeRttMeasurementChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x0000E53C File Offset: 0x0000C73C
	[CompilerGenerated]
	public static bool operator ==(ProbeRttMeasurementChanged left, ProbeRttMeasurementChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x0000E546 File Offset: 0x0000C746
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ProbeRttMeasurement>.Default.GetHashCode(this.<OldProbeRttMeasurement>k__BackingField) * -1521134295 + EqualityComparer<ProbeRttMeasurement>.Default.GetHashCode(this.<NewProbeRttMeasurement>k__BackingField);
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x0000E56F File Offset: 0x0000C76F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ProbeRttMeasurementChanged && this.Equals((ProbeRttMeasurementChanged)obj);
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0000E587 File Offset: 0x0000C787
	[CompilerGenerated]
	public bool Equals(ProbeRttMeasurementChanged other)
	{
		return EqualityComparer<ProbeRttMeasurement>.Default.Equals(this.<OldProbeRttMeasurement>k__BackingField, other.<OldProbeRttMeasurement>k__BackingField) && EqualityComparer<ProbeRttMeasurement>.Default.Equals(this.<NewProbeRttMeasurement>k__BackingField, other.<NewProbeRttMeasurement>k__BackingField);
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x0000E5B9 File Offset: 0x0000C7B9
	[CompilerGenerated]
	public void Deconstruct(out ProbeRttMeasurement OldProbeRttMeasurement, out ProbeRttMeasurement NewProbeRttMeasurement)
	{
		OldProbeRttMeasurement = this.OldProbeRttMeasurement;
		NewProbeRttMeasurement = this.NewProbeRttMeasurement;
	}
}
