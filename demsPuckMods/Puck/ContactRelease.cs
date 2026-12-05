using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000259 RID: 601
public readonly struct ContactRelease : IEquatable<ContactRelease>
{
	// Token: 0x06001304 RID: 4868 RVA: 0x0002C9E5 File Offset: 0x0002ABE5
	public ContactRelease(GameObject Other, Vector3 Position, Vector3 Velocity, float ReleasedAt)
	{
		this.Other = Other;
		this.Position = Position;
		this.Velocity = Velocity;
		this.ReleasedAt = ReleasedAt;
	}

	// Token: 0x17000323 RID: 803
	// (get) Token: 0x06001305 RID: 4869 RVA: 0x0002CA04 File Offset: 0x0002AC04
	// (set) Token: 0x06001306 RID: 4870 RVA: 0x0002CA0C File Offset: 0x0002AC0C
	public GameObject Other { get; set; }

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x06001307 RID: 4871 RVA: 0x0002CA15 File Offset: 0x0002AC15
	// (set) Token: 0x06001308 RID: 4872 RVA: 0x0002CA1D File Offset: 0x0002AC1D
	public Vector3 Position { get; set; }

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x06001309 RID: 4873 RVA: 0x0002CA26 File Offset: 0x0002AC26
	// (set) Token: 0x0600130A RID: 4874 RVA: 0x0002CA2E File Offset: 0x0002AC2E
	public Vector3 Velocity { get; set; }

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x0600130B RID: 4875 RVA: 0x0002CA37 File Offset: 0x0002AC37
	// (set) Token: 0x0600130C RID: 4876 RVA: 0x0002CA3F File Offset: 0x0002AC3F
	public float ReleasedAt { get; set; }

	// Token: 0x0600130D RID: 4877 RVA: 0x0002CA48 File Offset: 0x0002AC48
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ContactRelease");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x0002CA94 File Offset: 0x0002AC94
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Other = ");
		builder.Append(this.Other);
		builder.Append(", Position = ");
		builder.Append(this.Position.ToString());
		builder.Append(", Velocity = ");
		builder.Append(this.Velocity.ToString());
		builder.Append(", ReleasedAt = ");
		builder.Append(this.ReleasedAt.ToString());
		return true;
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x0002CB30 File Offset: 0x0002AD30
	[CompilerGenerated]
	public static bool operator !=(ContactRelease left, ContactRelease right)
	{
		return !(left == right);
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x0002CB3C File Offset: 0x0002AD3C
	[CompilerGenerated]
	public static bool operator ==(ContactRelease left, ContactRelease right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x0002CB48 File Offset: 0x0002AD48
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<GameObject>.Default.GetHashCode(this.<Other>k__BackingField) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(this.<Position>k__BackingField)) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(this.<Velocity>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<ReleasedAt>k__BackingField);
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x0002CBAA File Offset: 0x0002ADAA
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ContactRelease && this.Equals((ContactRelease)obj);
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x0002CBC4 File Offset: 0x0002ADC4
	[CompilerGenerated]
	public bool Equals(ContactRelease other)
	{
		return EqualityComparer<GameObject>.Default.Equals(this.<Other>k__BackingField, other.<Other>k__BackingField) && EqualityComparer<Vector3>.Default.Equals(this.<Position>k__BackingField, other.<Position>k__BackingField) && EqualityComparer<Vector3>.Default.Equals(this.<Velocity>k__BackingField, other.<Velocity>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<ReleasedAt>k__BackingField, other.<ReleasedAt>k__BackingField);
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x0002CC31 File Offset: 0x0002AE31
	[CompilerGenerated]
	public void Deconstruct(out GameObject Other, out Vector3 Position, out Vector3 Velocity, out float ReleasedAt)
	{
		Other = this.Other;
		Position = this.Position;
		Velocity = this.Velocity;
		ReleasedAt = this.ReleasedAt;
	}
}
