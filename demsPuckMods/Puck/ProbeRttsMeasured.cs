using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000B2 RID: 178
public readonly struct ProbeRttsMeasured : IEquatable<ProbeRttsMeasured>
{
	// Token: 0x060005D2 RID: 1490 RVA: 0x0000E37A File Offset: 0x0000C57A
	public ProbeRttsMeasured(IReadOnlyDictionary<string, int> ProbeIdRttMap)
	{
		this.ProbeIdRttMap = ProbeIdRttMap;
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0000E383 File Offset: 0x0000C583
	// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0000E37A File Offset: 0x0000C57A
	public IReadOnlyDictionary<string, int> ProbeIdRttMap { get; set; }

	// Token: 0x060005D5 RID: 1493 RVA: 0x0000E38C File Offset: 0x0000C58C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ProbeRttsMeasured");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x0000E3D8 File Offset: 0x0000C5D8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ProbeIdRttMap = ");
		builder.Append(this.ProbeIdRttMap);
		return true;
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x0000E3F4 File Offset: 0x0000C5F4
	[CompilerGenerated]
	public static bool operator !=(ProbeRttsMeasured left, ProbeRttsMeasured right)
	{
		return !(left == right);
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x0000E400 File Offset: 0x0000C600
	[CompilerGenerated]
	public static bool operator ==(ProbeRttsMeasured left, ProbeRttsMeasured right)
	{
		return left.Equals(right);
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x0000E40A File Offset: 0x0000C60A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<IReadOnlyDictionary<string, int>>.Default.GetHashCode(this.<ProbeIdRttMap>k__BackingField);
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x0000E41C File Offset: 0x0000C61C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ProbeRttsMeasured && this.Equals((ProbeRttsMeasured)obj);
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x0000E434 File Offset: 0x0000C634
	[CompilerGenerated]
	public bool Equals(ProbeRttsMeasured other)
	{
		return EqualityComparer<IReadOnlyDictionary<string, int>>.Default.Equals(this.<ProbeIdRttMap>k__BackingField, other.<ProbeIdRttMap>k__BackingField);
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x0000E44C File Offset: 0x0000C64C
	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<string, int> ProbeIdRttMap)
	{
		ProbeIdRttMap = this.ProbeIdRttMap;
	}
}
