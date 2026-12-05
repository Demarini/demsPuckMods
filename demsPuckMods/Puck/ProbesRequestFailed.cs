using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000B0 RID: 176
public readonly struct ProbesRequestFailed : IEquatable<ProbesRequestFailed>
{
	// Token: 0x060005C7 RID: 1479 RVA: 0x0000E29E File Offset: 0x0000C49E
	public ProbesRequestFailed(string Error)
	{
		this.Error = Error;
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0000E2A7 File Offset: 0x0000C4A7
	// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0000E29E File Offset: 0x0000C49E
	public string Error { get; set; }

	// Token: 0x060005CA RID: 1482 RVA: 0x0000E2B0 File Offset: 0x0000C4B0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ProbesRequestFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060005CB RID: 1483 RVA: 0x0000E2FC File Offset: 0x0000C4FC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x060005CC RID: 1484 RVA: 0x0000E318 File Offset: 0x0000C518
	[CompilerGenerated]
	public static bool operator !=(ProbesRequestFailed left, ProbesRequestFailed right)
	{
		return !(left == right);
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x0000E324 File Offset: 0x0000C524
	[CompilerGenerated]
	public static bool operator ==(ProbesRequestFailed left, ProbesRequestFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x060005CE RID: 1486 RVA: 0x0000E32E File Offset: 0x0000C52E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x0000E340 File Offset: 0x0000C540
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ProbesRequestFailed && this.Equals((ProbesRequestFailed)obj);
	}

	// Token: 0x060005D0 RID: 1488 RVA: 0x0000E358 File Offset: 0x0000C558
	[CompilerGenerated]
	public bool Equals(ProbesRequestFailed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x060005D1 RID: 1489 RVA: 0x0000E370 File Offset: 0x0000C570
	[CompilerGenerated]
	public void Deconstruct(out string Error)
	{
		Error = this.Error;
	}
}
