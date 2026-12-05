using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200026C RID: 620
public readonly struct PuckRelease : IEquatable<PuckRelease>
{
	// Token: 0x060013D9 RID: 5081 RVA: 0x0002F0BB File Offset: 0x0002D2BB
	public PuckRelease(PlayerSnapshot Releaser, PuckReleaseKind Kind, bool IsOnTarget = false)
	{
		this.Releaser = Releaser;
		this.Kind = Kind;
		this.IsOnTarget = IsOnTarget;
	}

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x060013DA RID: 5082 RVA: 0x0002F0D2 File Offset: 0x0002D2D2
	// (set) Token: 0x060013DB RID: 5083 RVA: 0x0002F0DA File Offset: 0x0002D2DA
	public PlayerSnapshot Releaser { get; set; }

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x060013DC RID: 5084 RVA: 0x0002F0E3 File Offset: 0x0002D2E3
	// (set) Token: 0x060013DD RID: 5085 RVA: 0x0002F0EB File Offset: 0x0002D2EB
	public PuckReleaseKind Kind { get; set; }

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x060013DE RID: 5086 RVA: 0x0002F0F4 File Offset: 0x0002D2F4
	// (set) Token: 0x060013DF RID: 5087 RVA: 0x0002F0FC File Offset: 0x0002D2FC
	public bool IsOnTarget { get; set; }

	// Token: 0x060013E0 RID: 5088 RVA: 0x0002F108 File Offset: 0x0002D308
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckRelease");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x0002F154 File Offset: 0x0002D354
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Releaser = ");
		builder.Append(this.Releaser.ToString());
		builder.Append(", Kind = ");
		builder.Append(this.Kind.ToString());
		builder.Append(", IsOnTarget = ");
		builder.Append(this.IsOnTarget.ToString());
		return true;
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x0002F1D7 File Offset: 0x0002D3D7
	[CompilerGenerated]
	public static bool operator !=(PuckRelease left, PuckRelease right)
	{
		return !(left == right);
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x0002F1E3 File Offset: 0x0002D3E3
	[CompilerGenerated]
	public static bool operator ==(PuckRelease left, PuckRelease right)
	{
		return left.Equals(right);
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x0002F1ED File Offset: 0x0002D3ED
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerSnapshot>.Default.GetHashCode(this.<Releaser>k__BackingField) * -1521134295 + EqualityComparer<PuckReleaseKind>.Default.GetHashCode(this.<Kind>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsOnTarget>k__BackingField);
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x0002F22D File Offset: 0x0002D42D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckRelease && this.Equals((PuckRelease)obj);
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x0002F248 File Offset: 0x0002D448
	[CompilerGenerated]
	public bool Equals(PuckRelease other)
	{
		return EqualityComparer<PlayerSnapshot>.Default.Equals(this.<Releaser>k__BackingField, other.<Releaser>k__BackingField) && EqualityComparer<PuckReleaseKind>.Default.Equals(this.<Kind>k__BackingField, other.<Kind>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsOnTarget>k__BackingField, other.<IsOnTarget>k__BackingField);
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x0002F29D File Offset: 0x0002D49D
	[CompilerGenerated]
	public void Deconstruct(out PlayerSnapshot Releaser, out PuckReleaseKind Kind, out bool IsOnTarget)
	{
		Releaser = this.Releaser;
		Kind = this.Kind;
		IsOnTarget = this.IsOnTarget;
	}
}
