using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002C8 RID: 712
public readonly struct AreaMarkersChangeRequested : IEquatable<AreaMarkersChangeRequested>
{
	// Token: 0x0600172E RID: 5934 RVA: 0x00038DF8 File Offset: 0x00036FF8
	public AreaMarkersChangeRequested(string Source, IReadOnlyList<MarkerArea> Areas)
	{
		this.Source = Source;
		this.Areas = Areas;
	}

	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x0600172F RID: 5935 RVA: 0x00038E08 File Offset: 0x00037008
	// (set) Token: 0x06001730 RID: 5936 RVA: 0x00038E10 File Offset: 0x00037010
	public string Source { get; set; }

	// Token: 0x170003B5 RID: 949
	// (get) Token: 0x06001731 RID: 5937 RVA: 0x00038E19 File Offset: 0x00037019
	// (set) Token: 0x06001732 RID: 5938 RVA: 0x00038E21 File Offset: 0x00037021
	public IReadOnlyList<MarkerArea> Areas { get; set; }

	// Token: 0x06001733 RID: 5939 RVA: 0x00038E2C File Offset: 0x0003702C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AreaMarkersChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001734 RID: 5940 RVA: 0x00038E78 File Offset: 0x00037078
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Source = ");
		builder.Append(this.Source);
		builder.Append(", Areas = ");
		builder.Append(this.Areas);
		return true;
	}

	// Token: 0x06001735 RID: 5941 RVA: 0x00038EAD File Offset: 0x000370AD
	[CompilerGenerated]
	public static bool operator !=(AreaMarkersChangeRequested left, AreaMarkersChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001736 RID: 5942 RVA: 0x00038EB9 File Offset: 0x000370B9
	[CompilerGenerated]
	public static bool operator ==(AreaMarkersChangeRequested left, AreaMarkersChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001737 RID: 5943 RVA: 0x00038EC3 File Offset: 0x000370C3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Source>k__BackingField) * -1521134295 + EqualityComparer<IReadOnlyList<MarkerArea>>.Default.GetHashCode(this.<Areas>k__BackingField);
	}

	// Token: 0x06001738 RID: 5944 RVA: 0x00038EEC File Offset: 0x000370EC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AreaMarkersChangeRequested && this.Equals((AreaMarkersChangeRequested)obj);
	}

	// Token: 0x06001739 RID: 5945 RVA: 0x00038F04 File Offset: 0x00037104
	[CompilerGenerated]
	public bool Equals(AreaMarkersChangeRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Source>k__BackingField, other.<Source>k__BackingField) && EqualityComparer<IReadOnlyList<MarkerArea>>.Default.Equals(this.<Areas>k__BackingField, other.<Areas>k__BackingField);
	}

	// Token: 0x0600173A RID: 5946 RVA: 0x00038F36 File Offset: 0x00037136
	[CompilerGenerated]
	public void Deconstruct(out string Source, out IReadOnlyList<MarkerArea> Areas)
	{
		Source = this.Source;
		Areas = this.Areas;
	}
}
