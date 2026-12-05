using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200009E RID: 158
public readonly struct IdentitySetFailed : IEquatable<IdentitySetFailed>
{
	// Token: 0x0600050C RID: 1292 RVA: 0x0000CFB9 File Offset: 0x0000B1B9
	public IdentitySetFailed(string Error)
	{
		this.Error = Error;
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x0600050D RID: 1293 RVA: 0x0000CFC2 File Offset: 0x0000B1C2
	// (set) Token: 0x0600050E RID: 1294 RVA: 0x0000CFB9 File Offset: 0x0000B1B9
	public string Error { get; set; }

	// Token: 0x0600050F RID: 1295 RVA: 0x0000CFCC File Offset: 0x0000B1CC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("IdentitySetFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x0000D018 File Offset: 0x0000B218
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x0000D034 File Offset: 0x0000B234
	[CompilerGenerated]
	public static bool operator !=(IdentitySetFailed left, IdentitySetFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x0000D040 File Offset: 0x0000B240
	[CompilerGenerated]
	public static bool operator ==(IdentitySetFailed left, IdentitySetFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x0000D04A File Offset: 0x0000B24A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x0000D05C File Offset: 0x0000B25C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is IdentitySetFailed && this.Equals((IdentitySetFailed)obj);
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x0000D074 File Offset: 0x0000B274
	[CompilerGenerated]
	public bool Equals(IdentitySetFailed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x0000D08C File Offset: 0x0000B28C
	[CompilerGenerated]
	public void Deconstruct(out string Error)
	{
		Error = this.Error;
	}
}
