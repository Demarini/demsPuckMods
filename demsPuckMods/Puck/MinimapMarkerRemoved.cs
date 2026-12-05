using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002D1 RID: 721
public readonly struct MinimapMarkerRemoved : IEquatable<MinimapMarkerRemoved>
{
	// Token: 0x0600177A RID: 6010 RVA: 0x00039E92 File Offset: 0x00038092
	public MinimapMarkerRemoved(MinimapMarker Marker)
	{
		this.Marker = Marker;
	}

	// Token: 0x170003BF RID: 959
	// (get) Token: 0x0600177B RID: 6011 RVA: 0x00039E9B File Offset: 0x0003809B
	// (set) Token: 0x0600177C RID: 6012 RVA: 0x00039E92 File Offset: 0x00038092
	public MinimapMarker Marker { get; set; }

	// Token: 0x0600177D RID: 6013 RVA: 0x00039EA4 File Offset: 0x000380A4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MinimapMarkerRemoved");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x00039EF0 File Offset: 0x000380F0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Marker = ");
		builder.Append(this.Marker);
		return true;
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x00039F0C File Offset: 0x0003810C
	[CompilerGenerated]
	public static bool operator !=(MinimapMarkerRemoved left, MinimapMarkerRemoved right)
	{
		return !(left == right);
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x00039F18 File Offset: 0x00038118
	[CompilerGenerated]
	public static bool operator ==(MinimapMarkerRemoved left, MinimapMarkerRemoved right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x00039F22 File Offset: 0x00038122
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MinimapMarker>.Default.GetHashCode(this.<Marker>k__BackingField);
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x00039F34 File Offset: 0x00038134
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MinimapMarkerRemoved && this.Equals((MinimapMarkerRemoved)obj);
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x00039F4C File Offset: 0x0003814C
	[CompilerGenerated]
	public bool Equals(MinimapMarkerRemoved other)
	{
		return EqualityComparer<MinimapMarker>.Default.Equals(this.<Marker>k__BackingField, other.<Marker>k__BackingField);
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x00039F64 File Offset: 0x00038164
	[CompilerGenerated]
	public void Deconstruct(out MinimapMarker Marker)
	{
		Marker = this.Marker;
	}
}
