using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200009A RID: 154
public readonly struct BackendDisconnected : IEquatable<BackendDisconnected>
{
	// Token: 0x060004DC RID: 1244 RVA: 0x0000CB23 File Offset: 0x0000AD23
	public BackendDisconnected(string Reason)
	{
		this.Reason = Reason;
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x060004DD RID: 1245 RVA: 0x0000CB2C File Offset: 0x0000AD2C
	// (set) Token: 0x060004DE RID: 1246 RVA: 0x0000CB23 File Offset: 0x0000AD23
	public string Reason { get; set; }

	// Token: 0x060004DF RID: 1247 RVA: 0x0000CB34 File Offset: 0x0000AD34
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BackendDisconnected");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x0000CB80 File Offset: 0x0000AD80
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Reason = ");
		builder.Append(this.Reason);
		return true;
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0000CB9C File Offset: 0x0000AD9C
	[CompilerGenerated]
	public static bool operator !=(BackendDisconnected left, BackendDisconnected right)
	{
		return !(left == right);
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0000CBA8 File Offset: 0x0000ADA8
	[CompilerGenerated]
	public static bool operator ==(BackendDisconnected left, BackendDisconnected right)
	{
		return left.Equals(right);
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x0000CBB2 File Offset: 0x0000ADB2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Reason>k__BackingField);
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x0000CBC4 File Offset: 0x0000ADC4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BackendDisconnected && this.Equals((BackendDisconnected)obj);
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x0000CBDC File Offset: 0x0000ADDC
	[CompilerGenerated]
	public bool Equals(BackendDisconnected other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Reason>k__BackingField, other.<Reason>k__BackingField);
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
	[CompilerGenerated]
	public void Deconstruct(out string Reason)
	{
		Reason = this.Reason;
	}
}
