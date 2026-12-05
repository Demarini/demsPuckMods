using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002C9 RID: 713
public readonly struct SectorMarkerChangeRequested : IEquatable<SectorMarkerChangeRequested>
{
	// Token: 0x0600173B RID: 5947 RVA: 0x00038F48 File Offset: 0x00037148
	public SectorMarkerChangeRequested(string Source, MarkerSector? Sector)
	{
		this.Source = Source;
		this.Sector = Sector;
	}

	// Token: 0x170003B6 RID: 950
	// (get) Token: 0x0600173C RID: 5948 RVA: 0x00038F58 File Offset: 0x00037158
	// (set) Token: 0x0600173D RID: 5949 RVA: 0x00038F60 File Offset: 0x00037160
	public string Source { get; set; }

	// Token: 0x170003B7 RID: 951
	// (get) Token: 0x0600173E RID: 5950 RVA: 0x00038F69 File Offset: 0x00037169
	// (set) Token: 0x0600173F RID: 5951 RVA: 0x00038F71 File Offset: 0x00037171
	public MarkerSector? Sector { get; set; }

	// Token: 0x06001740 RID: 5952 RVA: 0x00038F7C File Offset: 0x0003717C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SectorMarkerChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001741 RID: 5953 RVA: 0x00038FC8 File Offset: 0x000371C8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Source = ");
		builder.Append(this.Source);
		builder.Append(", Sector = ");
		builder.Append(this.Sector.ToString());
		return true;
	}

	// Token: 0x06001742 RID: 5954 RVA: 0x00039016 File Offset: 0x00037216
	[CompilerGenerated]
	public static bool operator !=(SectorMarkerChangeRequested left, SectorMarkerChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001743 RID: 5955 RVA: 0x00039022 File Offset: 0x00037222
	[CompilerGenerated]
	public static bool operator ==(SectorMarkerChangeRequested left, SectorMarkerChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001744 RID: 5956 RVA: 0x0003902C File Offset: 0x0003722C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Source>k__BackingField) * -1521134295 + EqualityComparer<MarkerSector?>.Default.GetHashCode(this.<Sector>k__BackingField);
	}

	// Token: 0x06001745 RID: 5957 RVA: 0x00039055 File Offset: 0x00037255
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SectorMarkerChangeRequested && this.Equals((SectorMarkerChangeRequested)obj);
	}

	// Token: 0x06001746 RID: 5958 RVA: 0x0003906D File Offset: 0x0003726D
	[CompilerGenerated]
	public bool Equals(SectorMarkerChangeRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Source>k__BackingField, other.<Source>k__BackingField) && EqualityComparer<MarkerSector?>.Default.Equals(this.<Sector>k__BackingField, other.<Sector>k__BackingField);
	}

	// Token: 0x06001747 RID: 5959 RVA: 0x0003909F File Offset: 0x0003729F
	[CompilerGenerated]
	public void Deconstruct(out string Source, out MarkerSector? Sector)
	{
		Source = this.Source;
		Sector = this.Sector;
	}
}
