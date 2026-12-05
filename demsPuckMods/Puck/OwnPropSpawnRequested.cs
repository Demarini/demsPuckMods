using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000388 RID: 904
public readonly struct OwnPropSpawnRequested : IEquatable<OwnPropSpawnRequested>
{
	// Token: 0x06001F98 RID: 8088 RVA: 0x00055A41 File Offset: 0x00053C41
	public OwnPropSpawnRequested(PropType Type)
	{
		this.Type = Type;
	}

	// Token: 0x17000500 RID: 1280
	// (get) Token: 0x06001F99 RID: 8089 RVA: 0x00055A4A File Offset: 0x00053C4A
	// (set) Token: 0x06001F9A RID: 8090 RVA: 0x00055A41 File Offset: 0x00053C41
	public PropType Type { get; set; }

	// Token: 0x06001F9B RID: 8091 RVA: 0x00055A54 File Offset: 0x00053C54
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OwnPropSpawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x00055AA0 File Offset: 0x00053CA0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Type = ");
		builder.Append(this.Type.ToString());
		return true;
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x00055AD5 File Offset: 0x00053CD5
	[CompilerGenerated]
	public static bool operator !=(OwnPropSpawnRequested left, OwnPropSpawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x00055AE1 File Offset: 0x00053CE1
	[CompilerGenerated]
	public static bool operator ==(OwnPropSpawnRequested left, OwnPropSpawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x00055AEB File Offset: 0x00053CEB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PropType>.Default.GetHashCode(this.<Type>k__BackingField);
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x00055AFD File Offset: 0x00053CFD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is OwnPropSpawnRequested && this.Equals((OwnPropSpawnRequested)obj);
	}

	// Token: 0x06001FA1 RID: 8097 RVA: 0x00055B15 File Offset: 0x00053D15
	[CompilerGenerated]
	public bool Equals(OwnPropSpawnRequested other)
	{
		return EqualityComparer<PropType>.Default.Equals(this.<Type>k__BackingField, other.<Type>k__BackingField);
	}

	// Token: 0x06001FA2 RID: 8098 RVA: 0x00055B2D File Offset: 0x00053D2D
	[CompilerGenerated]
	public void Deconstruct(out PropType Type)
	{
		Type = this.Type;
	}
}
