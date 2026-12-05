using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000006 RID: 6
public readonly struct ApplicationDiagnosticsSampled : IEquatable<ApplicationDiagnosticsSampled>
{
	// Token: 0x06000006 RID: 6 RVA: 0x000020A9 File Offset: 0x000002A9
	public ApplicationDiagnosticsSampled(ApplicationDiagnostics ApplicationDiagnostics)
	{
		this.ApplicationDiagnostics = ApplicationDiagnostics;
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000007 RID: 7 RVA: 0x000020B2 File Offset: 0x000002B2
	// (set) Token: 0x06000008 RID: 8 RVA: 0x000020A9 File Offset: 0x000002A9
	public ApplicationDiagnostics ApplicationDiagnostics { get; set; }

	// Token: 0x06000009 RID: 9 RVA: 0x000020BC File Offset: 0x000002BC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ApplicationDiagnosticsSampled");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002108 File Offset: 0x00000308
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ApplicationDiagnostics = ");
		builder.Append(this.ApplicationDiagnostics.ToString());
		return true;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000213D File Offset: 0x0000033D
	[CompilerGenerated]
	public static bool operator !=(ApplicationDiagnosticsSampled left, ApplicationDiagnosticsSampled right)
	{
		return !(left == right);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002149 File Offset: 0x00000349
	[CompilerGenerated]
	public static bool operator ==(ApplicationDiagnosticsSampled left, ApplicationDiagnosticsSampled right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002153 File Offset: 0x00000353
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ApplicationDiagnostics>.Default.GetHashCode(this.<ApplicationDiagnostics>k__BackingField);
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002165 File Offset: 0x00000365
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ApplicationDiagnosticsSampled && this.Equals((ApplicationDiagnosticsSampled)obj);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x0000217D File Offset: 0x0000037D
	[CompilerGenerated]
	public bool Equals(ApplicationDiagnosticsSampled other)
	{
		return EqualityComparer<ApplicationDiagnostics>.Default.Equals(this.<ApplicationDiagnostics>k__BackingField, other.<ApplicationDiagnostics>k__BackingField);
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002195 File Offset: 0x00000395
	[CompilerGenerated]
	public void Deconstruct(out ApplicationDiagnostics ApplicationDiagnostics)
	{
		ApplicationDiagnostics = this.ApplicationDiagnostics;
	}
}
