using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000A9 RID: 169
public readonly struct PartyJoinFailed : IEquatable<PartyJoinFailed>
{
	// Token: 0x0600057B RID: 1403 RVA: 0x0000DABF File Offset: 0x0000BCBF
	public PartyJoinFailed(string Error)
	{
		this.Error = Error;
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x0600057C RID: 1404 RVA: 0x0000DAC8 File Offset: 0x0000BCC8
	// (set) Token: 0x0600057D RID: 1405 RVA: 0x0000DABF File Offset: 0x0000BCBF
	public string Error { get; set; }

	// Token: 0x0600057E RID: 1406 RVA: 0x0000DAD0 File Offset: 0x0000BCD0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PartyJoinFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x0000DB1C File Offset: 0x0000BD1C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x0000DB38 File Offset: 0x0000BD38
	[CompilerGenerated]
	public static bool operator !=(PartyJoinFailed left, PartyJoinFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x0000DB44 File Offset: 0x0000BD44
	[CompilerGenerated]
	public static bool operator ==(PartyJoinFailed left, PartyJoinFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x0000DB4E File Offset: 0x0000BD4E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x0000DB60 File Offset: 0x0000BD60
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PartyJoinFailed && this.Equals((PartyJoinFailed)obj);
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x0000DB78 File Offset: 0x0000BD78
	[CompilerGenerated]
	public bool Equals(PartyJoinFailed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x06000585 RID: 1413 RVA: 0x0000DB90 File Offset: 0x0000BD90
	[CompilerGenerated]
	public void Deconstruct(out string Error)
	{
		Error = this.Error;
	}
}
