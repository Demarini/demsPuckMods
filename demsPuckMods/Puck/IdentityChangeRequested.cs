using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200009D RID: 157
public readonly struct IdentityChangeRequested : IEquatable<IdentityChangeRequested>
{
	// Token: 0x060004FF RID: 1279 RVA: 0x0000CE4F File Offset: 0x0000B04F
	public IdentityChangeRequested(string Username, int Number)
	{
		this.Username = Username;
		this.Number = Number;
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000500 RID: 1280 RVA: 0x0000CE5F File Offset: 0x0000B05F
	// (set) Token: 0x06000501 RID: 1281 RVA: 0x0000CE67 File Offset: 0x0000B067
	public string Username { get; set; }

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000CE70 File Offset: 0x0000B070
	// (set) Token: 0x06000503 RID: 1283 RVA: 0x0000CE78 File Offset: 0x0000B078
	public int Number { get; set; }

	// Token: 0x06000504 RID: 1284 RVA: 0x0000CE84 File Offset: 0x0000B084
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("IdentityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x0000CED0 File Offset: 0x0000B0D0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Username = ");
		builder.Append(this.Username);
		builder.Append(", Number = ");
		builder.Append(this.Number.ToString());
		return true;
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x0000CF1E File Offset: 0x0000B11E
	[CompilerGenerated]
	public static bool operator !=(IdentityChangeRequested left, IdentityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x0000CF2A File Offset: 0x0000B12A
	[CompilerGenerated]
	public static bool operator ==(IdentityChangeRequested left, IdentityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x0000CF34 File Offset: 0x0000B134
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Username>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Number>k__BackingField);
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x0000CF5D File Offset: 0x0000B15D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is IdentityChangeRequested && this.Equals((IdentityChangeRequested)obj);
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x0000CF75 File Offset: 0x0000B175
	[CompilerGenerated]
	public bool Equals(IdentityChangeRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Username>k__BackingField, other.<Username>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Number>k__BackingField, other.<Number>k__BackingField);
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x0000CFA7 File Offset: 0x0000B1A7
	[CompilerGenerated]
	public void Deconstruct(out string Username, out int Number)
	{
		Username = this.Username;
		Number = this.Number;
	}
}
