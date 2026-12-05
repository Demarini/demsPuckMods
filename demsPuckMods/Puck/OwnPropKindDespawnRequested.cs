using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200038A RID: 906
public readonly struct OwnPropKindDespawnRequested : IEquatable<OwnPropKindDespawnRequested>
{
	// Token: 0x06001FAE RID: 8110 RVA: 0x00055C12 File Offset: 0x00053E12
	public OwnPropKindDespawnRequested(PropType Type)
	{
		this.Type = Type;
	}

	// Token: 0x17000502 RID: 1282
	// (get) Token: 0x06001FAF RID: 8111 RVA: 0x00055C1B File Offset: 0x00053E1B
	// (set) Token: 0x06001FB0 RID: 8112 RVA: 0x00055C12 File Offset: 0x00053E12
	public PropType Type { get; set; }

	// Token: 0x06001FB1 RID: 8113 RVA: 0x00055C24 File Offset: 0x00053E24
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OwnPropKindDespawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001FB2 RID: 8114 RVA: 0x00055C70 File Offset: 0x00053E70
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Type = ");
		builder.Append(this.Type.ToString());
		return true;
	}

	// Token: 0x06001FB3 RID: 8115 RVA: 0x00055CA5 File Offset: 0x00053EA5
	[CompilerGenerated]
	public static bool operator !=(OwnPropKindDespawnRequested left, OwnPropKindDespawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001FB4 RID: 8116 RVA: 0x00055CB1 File Offset: 0x00053EB1
	[CompilerGenerated]
	public static bool operator ==(OwnPropKindDespawnRequested left, OwnPropKindDespawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001FB5 RID: 8117 RVA: 0x00055CBB File Offset: 0x00053EBB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PropType>.Default.GetHashCode(this.<Type>k__BackingField);
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x00055CCD File Offset: 0x00053ECD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is OwnPropKindDespawnRequested && this.Equals((OwnPropKindDespawnRequested)obj);
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x00055CE5 File Offset: 0x00053EE5
	[CompilerGenerated]
	public bool Equals(OwnPropKindDespawnRequested other)
	{
		return EqualityComparer<PropType>.Default.Equals(this.<Type>k__BackingField, other.<Type>k__BackingField);
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x00055CFD File Offset: 0x00053EFD
	[CompilerGenerated]
	public void Deconstruct(out PropType Type)
	{
		Type = this.Type;
	}
}
