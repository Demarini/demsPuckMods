using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x020002CB RID: 715
public readonly struct MarkerSector : IEquatable<MarkerSector>
{
	// Token: 0x06001750 RID: 5968 RVA: 0x000393FF File Offset: 0x000375FF
	public MarkerSector(Vector3 Apex, Vector3 Toward, float Radius, float HalfAngle, Color? Color = null)
	{
		this.Apex = Apex;
		this.Toward = Toward;
		this.Radius = Radius;
		this.HalfAngle = HalfAngle;
		this.Color = Color;
	}

	// Token: 0x170003B8 RID: 952
	// (get) Token: 0x06001751 RID: 5969 RVA: 0x00039426 File Offset: 0x00037626
	// (set) Token: 0x06001752 RID: 5970 RVA: 0x0003942E File Offset: 0x0003762E
	public Vector3 Apex { get; set; }

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x06001753 RID: 5971 RVA: 0x00039437 File Offset: 0x00037637
	// (set) Token: 0x06001754 RID: 5972 RVA: 0x0003943F File Offset: 0x0003763F
	public Vector3 Toward { get; set; }

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x06001755 RID: 5973 RVA: 0x00039448 File Offset: 0x00037648
	// (set) Token: 0x06001756 RID: 5974 RVA: 0x00039450 File Offset: 0x00037650
	public float Radius { get; set; }

	// Token: 0x170003BB RID: 955
	// (get) Token: 0x06001757 RID: 5975 RVA: 0x00039459 File Offset: 0x00037659
	// (set) Token: 0x06001758 RID: 5976 RVA: 0x00039461 File Offset: 0x00037661
	public float HalfAngle { get; set; }

	// Token: 0x170003BC RID: 956
	// (get) Token: 0x06001759 RID: 5977 RVA: 0x0003946A File Offset: 0x0003766A
	// (set) Token: 0x0600175A RID: 5978 RVA: 0x00039472 File Offset: 0x00037672
	public Color? Color { get; set; }

	// Token: 0x0600175B RID: 5979 RVA: 0x0003947C File Offset: 0x0003767C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MarkerSector");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x000394C8 File Offset: 0x000376C8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Apex = ");
		builder.Append(this.Apex.ToString());
		builder.Append(", Toward = ");
		builder.Append(this.Toward.ToString());
		builder.Append(", Radius = ");
		builder.Append(this.Radius.ToString());
		builder.Append(", HalfAngle = ");
		builder.Append(this.HalfAngle.ToString());
		builder.Append(", Color = ");
		builder.Append(this.Color.ToString());
		return true;
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x00039599 File Offset: 0x00037799
	[CompilerGenerated]
	public static bool operator !=(MarkerSector left, MarkerSector right)
	{
		return !(left == right);
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x000395A5 File Offset: 0x000377A5
	[CompilerGenerated]
	public static bool operator ==(MarkerSector left, MarkerSector right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600175F RID: 5983 RVA: 0x000395B0 File Offset: 0x000377B0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Vector3>.Default.GetHashCode(this.<Apex>k__BackingField) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(this.<Toward>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<Radius>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<HalfAngle>k__BackingField)) * -1521134295 + EqualityComparer<UnityEngine.Color?>.Default.GetHashCode(this.<Color>k__BackingField);
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x00039629 File Offset: 0x00037829
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MarkerSector && this.Equals((MarkerSector)obj);
	}

	// Token: 0x06001761 RID: 5985 RVA: 0x00039644 File Offset: 0x00037844
	[CompilerGenerated]
	public bool Equals(MarkerSector other)
	{
		return EqualityComparer<Vector3>.Default.Equals(this.<Apex>k__BackingField, other.<Apex>k__BackingField) && EqualityComparer<Vector3>.Default.Equals(this.<Toward>k__BackingField, other.<Toward>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<Radius>k__BackingField, other.<Radius>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<HalfAngle>k__BackingField, other.<HalfAngle>k__BackingField) && EqualityComparer<UnityEngine.Color?>.Default.Equals(this.<Color>k__BackingField, other.<Color>k__BackingField);
	}

	// Token: 0x06001762 RID: 5986 RVA: 0x000396C9 File Offset: 0x000378C9
	[CompilerGenerated]
	public void Deconstruct(out Vector3 Apex, out Vector3 Toward, out float Radius, out float HalfAngle, out Color? Color)
	{
		Apex = this.Apex;
		Toward = this.Toward;
		Radius = this.Radius;
		HalfAngle = this.HalfAngle;
		Color = this.Color;
	}
}
