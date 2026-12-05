using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002D0 RID: 720
public readonly struct MinimapMarkerAdded : IEquatable<MinimapMarkerAdded>
{
	// Token: 0x0600176F RID: 5999 RVA: 0x00039DB6 File Offset: 0x00037FB6
	public MinimapMarkerAdded(MinimapMarker Marker)
	{
		this.Marker = Marker;
	}

	// Token: 0x170003BE RID: 958
	// (get) Token: 0x06001770 RID: 6000 RVA: 0x00039DBF File Offset: 0x00037FBF
	// (set) Token: 0x06001771 RID: 6001 RVA: 0x00039DB6 File Offset: 0x00037FB6
	public MinimapMarker Marker { get; set; }

	// Token: 0x06001772 RID: 6002 RVA: 0x00039DC8 File Offset: 0x00037FC8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MinimapMarkerAdded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x00039E14 File Offset: 0x00038014
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Marker = ");
		builder.Append(this.Marker);
		return true;
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x00039E30 File Offset: 0x00038030
	[CompilerGenerated]
	public static bool operator !=(MinimapMarkerAdded left, MinimapMarkerAdded right)
	{
		return !(left == right);
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x00039E3C File Offset: 0x0003803C
	[CompilerGenerated]
	public static bool operator ==(MinimapMarkerAdded left, MinimapMarkerAdded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x00039E46 File Offset: 0x00038046
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MinimapMarker>.Default.GetHashCode(this.<Marker>k__BackingField);
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x00039E58 File Offset: 0x00038058
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MinimapMarkerAdded && this.Equals((MinimapMarkerAdded)obj);
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x00039E70 File Offset: 0x00038070
	[CompilerGenerated]
	public bool Equals(MinimapMarkerAdded other)
	{
		return EqualityComparer<MinimapMarker>.Default.Equals(this.<Marker>k__BackingField, other.<Marker>k__BackingField);
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x00039E88 File Offset: 0x00038088
	[CompilerGenerated]
	public void Deconstruct(out MinimapMarker Marker)
	{
		Marker = this.Marker;
	}
}
