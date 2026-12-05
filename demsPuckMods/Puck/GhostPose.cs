using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000253 RID: 595
public readonly struct GhostPose : IEquatable<GhostPose>
{
	// Token: 0x060012DE RID: 4830 RVA: 0x0002C454 File Offset: 0x0002A654
	public GhostPose(Vector3 Position, Quaternion Rotation)
	{
		this.Position = Position;
		this.Rotation = Rotation;
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x060012DF RID: 4831 RVA: 0x0002C464 File Offset: 0x0002A664
	// (set) Token: 0x060012E0 RID: 4832 RVA: 0x0002C46C File Offset: 0x0002A66C
	public Vector3 Position { get; set; }

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x060012E1 RID: 4833 RVA: 0x0002C475 File Offset: 0x0002A675
	// (set) Token: 0x060012E2 RID: 4834 RVA: 0x0002C47D File Offset: 0x0002A67D
	public Quaternion Rotation { get; set; }

	// Token: 0x060012E3 RID: 4835 RVA: 0x0002C488 File Offset: 0x0002A688
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GhostPose");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x0002C4D4 File Offset: 0x0002A6D4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Position = ");
		builder.Append(this.Position.ToString());
		builder.Append(", Rotation = ");
		builder.Append(this.Rotation.ToString());
		return true;
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x0002C530 File Offset: 0x0002A730
	[CompilerGenerated]
	public static bool operator !=(GhostPose left, GhostPose right)
	{
		return !(left == right);
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x0002C53C File Offset: 0x0002A73C
	[CompilerGenerated]
	public static bool operator ==(GhostPose left, GhostPose right)
	{
		return left.Equals(right);
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x0002C546 File Offset: 0x0002A746
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Vector3>.Default.GetHashCode(this.<Position>k__BackingField) * -1521134295 + EqualityComparer<Quaternion>.Default.GetHashCode(this.<Rotation>k__BackingField);
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x0002C56F File Offset: 0x0002A76F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GhostPose && this.Equals((GhostPose)obj);
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x0002C587 File Offset: 0x0002A787
	[CompilerGenerated]
	public bool Equals(GhostPose other)
	{
		return EqualityComparer<Vector3>.Default.Equals(this.<Position>k__BackingField, other.<Position>k__BackingField) && EqualityComparer<Quaternion>.Default.Equals(this.<Rotation>k__BackingField, other.<Rotation>k__BackingField);
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x0002C5B9 File Offset: 0x0002A7B9
	[CompilerGenerated]
	public void Deconstruct(out Vector3 Position, out Quaternion Rotation)
	{
		Position = this.Position;
		Rotation = this.Rotation;
	}
}
