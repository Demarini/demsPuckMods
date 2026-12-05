using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000396 RID: 918
public readonly struct PropPlacement : IEquatable<PropPlacement>
{
	// Token: 0x0600202D RID: 8237 RVA: 0x00056B95 File Offset: 0x00054D95
	public PropPlacement(PropType Type, Vector3 Position, Quaternion Rotation)
	{
		this.Type = Type;
		this.Position = Position;
		this.Rotation = Rotation;
	}

	// Token: 0x17000513 RID: 1299
	// (get) Token: 0x0600202E RID: 8238 RVA: 0x00056BAC File Offset: 0x00054DAC
	// (set) Token: 0x0600202F RID: 8239 RVA: 0x00056BB4 File Offset: 0x00054DB4
	public PropType Type { get; set; }

	// Token: 0x17000514 RID: 1300
	// (get) Token: 0x06002030 RID: 8240 RVA: 0x00056BBD File Offset: 0x00054DBD
	// (set) Token: 0x06002031 RID: 8241 RVA: 0x00056BC5 File Offset: 0x00054DC5
	public Vector3 Position { get; set; }

	// Token: 0x17000515 RID: 1301
	// (get) Token: 0x06002032 RID: 8242 RVA: 0x00056BCE File Offset: 0x00054DCE
	// (set) Token: 0x06002033 RID: 8243 RVA: 0x00056BD6 File Offset: 0x00054DD6
	public Quaternion Rotation { get; set; }

	// Token: 0x06002034 RID: 8244 RVA: 0x00056BE0 File Offset: 0x00054DE0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PropPlacement");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002035 RID: 8245 RVA: 0x00056C2C File Offset: 0x00054E2C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Type = ");
		builder.Append(this.Type.ToString());
		builder.Append(", Position = ");
		builder.Append(this.Position.ToString());
		builder.Append(", Rotation = ");
		builder.Append(this.Rotation.ToString());
		return true;
	}

	// Token: 0x06002036 RID: 8246 RVA: 0x00056CAF File Offset: 0x00054EAF
	[CompilerGenerated]
	public static bool operator !=(PropPlacement left, PropPlacement right)
	{
		return !(left == right);
	}

	// Token: 0x06002037 RID: 8247 RVA: 0x00056CBB File Offset: 0x00054EBB
	[CompilerGenerated]
	public static bool operator ==(PropPlacement left, PropPlacement right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002038 RID: 8248 RVA: 0x00056CC5 File Offset: 0x00054EC5
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PropType>.Default.GetHashCode(this.<Type>k__BackingField) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(this.<Position>k__BackingField)) * -1521134295 + EqualityComparer<Quaternion>.Default.GetHashCode(this.<Rotation>k__BackingField);
	}

	// Token: 0x06002039 RID: 8249 RVA: 0x00056D05 File Offset: 0x00054F05
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PropPlacement && this.Equals((PropPlacement)obj);
	}

	// Token: 0x0600203A RID: 8250 RVA: 0x00056D20 File Offset: 0x00054F20
	[CompilerGenerated]
	public bool Equals(PropPlacement other)
	{
		return EqualityComparer<PropType>.Default.Equals(this.<Type>k__BackingField, other.<Type>k__BackingField) && EqualityComparer<Vector3>.Default.Equals(this.<Position>k__BackingField, other.<Position>k__BackingField) && EqualityComparer<Quaternion>.Default.Equals(this.<Rotation>k__BackingField, other.<Rotation>k__BackingField);
	}

	// Token: 0x0600203B RID: 8251 RVA: 0x00056D75 File Offset: 0x00054F75
	[CompilerGenerated]
	public void Deconstruct(out PropType Type, out Vector3 Position, out Quaternion Rotation)
	{
		Type = this.Type;
		Position = this.Position;
		Rotation = this.Rotation;
	}
}
