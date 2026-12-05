using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x020002C7 RID: 711
public readonly struct PathMarkerChangeRequested : IEquatable<PathMarkerChangeRequested>
{
	// Token: 0x06001721 RID: 5921 RVA: 0x00038CA9 File Offset: 0x00036EA9
	public PathMarkerChangeRequested(string Source, IReadOnlyList<Vector3> Points)
	{
		this.Source = Source;
		this.Points = Points;
	}

	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x06001722 RID: 5922 RVA: 0x00038CB9 File Offset: 0x00036EB9
	// (set) Token: 0x06001723 RID: 5923 RVA: 0x00038CC1 File Offset: 0x00036EC1
	public string Source { get; set; }

	// Token: 0x170003B3 RID: 947
	// (get) Token: 0x06001724 RID: 5924 RVA: 0x00038CCA File Offset: 0x00036ECA
	// (set) Token: 0x06001725 RID: 5925 RVA: 0x00038CD2 File Offset: 0x00036ED2
	public IReadOnlyList<Vector3> Points { get; set; }

	// Token: 0x06001726 RID: 5926 RVA: 0x00038CDC File Offset: 0x00036EDC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PathMarkerChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001727 RID: 5927 RVA: 0x00038D28 File Offset: 0x00036F28
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Source = ");
		builder.Append(this.Source);
		builder.Append(", Points = ");
		builder.Append(this.Points);
		return true;
	}

	// Token: 0x06001728 RID: 5928 RVA: 0x00038D5D File Offset: 0x00036F5D
	[CompilerGenerated]
	public static bool operator !=(PathMarkerChangeRequested left, PathMarkerChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001729 RID: 5929 RVA: 0x00038D69 File Offset: 0x00036F69
	[CompilerGenerated]
	public static bool operator ==(PathMarkerChangeRequested left, PathMarkerChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x00038D73 File Offset: 0x00036F73
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Source>k__BackingField) * -1521134295 + EqualityComparer<IReadOnlyList<Vector3>>.Default.GetHashCode(this.<Points>k__BackingField);
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x00038D9C File Offset: 0x00036F9C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PathMarkerChangeRequested && this.Equals((PathMarkerChangeRequested)obj);
	}

	// Token: 0x0600172C RID: 5932 RVA: 0x00038DB4 File Offset: 0x00036FB4
	[CompilerGenerated]
	public bool Equals(PathMarkerChangeRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Source>k__BackingField, other.<Source>k__BackingField) && EqualityComparer<IReadOnlyList<Vector3>>.Default.Equals(this.<Points>k__BackingField, other.<Points>k__BackingField);
	}

	// Token: 0x0600172D RID: 5933 RVA: 0x00038DE6 File Offset: 0x00036FE6
	[CompilerGenerated]
	public void Deconstruct(out string Source, out IReadOnlyList<Vector3> Points)
	{
		Source = this.Source;
		Points = this.Points;
	}
}
