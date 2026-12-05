using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000098 RID: 152
public readonly struct BackendReconnecting : IEquatable<BackendReconnecting>
{
	// Token: 0x060004CF RID: 1231 RVA: 0x0000C9AE File Offset: 0x0000ABAE
	public BackendReconnecting(int Attempt, int DelayMilliseconds)
	{
		this.Attempt = Attempt;
		this.DelayMilliseconds = DelayMilliseconds;
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0000C9BE File Offset: 0x0000ABBE
	// (set) Token: 0x060004D1 RID: 1233 RVA: 0x0000C9C6 File Offset: 0x0000ABC6
	public int Attempt { get; set; }

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0000C9CF File Offset: 0x0000ABCF
	// (set) Token: 0x060004D3 RID: 1235 RVA: 0x0000C9D7 File Offset: 0x0000ABD7
	public int DelayMilliseconds { get; set; }

	// Token: 0x060004D4 RID: 1236 RVA: 0x0000C9E0 File Offset: 0x0000ABE0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BackendReconnecting");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x0000CA2C File Offset: 0x0000AC2C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Attempt = ");
		builder.Append(this.Attempt.ToString());
		builder.Append(", DelayMilliseconds = ");
		builder.Append(this.DelayMilliseconds.ToString());
		return true;
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0000CA88 File Offset: 0x0000AC88
	[CompilerGenerated]
	public static bool operator !=(BackendReconnecting left, BackendReconnecting right)
	{
		return !(left == right);
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0000CA94 File Offset: 0x0000AC94
	[CompilerGenerated]
	public static bool operator ==(BackendReconnecting left, BackendReconnecting right)
	{
		return left.Equals(right);
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0000CA9E File Offset: 0x0000AC9E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<Attempt>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<DelayMilliseconds>k__BackingField);
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0000CAC7 File Offset: 0x0000ACC7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BackendReconnecting && this.Equals((BackendReconnecting)obj);
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x0000CADF File Offset: 0x0000ACDF
	[CompilerGenerated]
	public bool Equals(BackendReconnecting other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Attempt>k__BackingField, other.<Attempt>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<DelayMilliseconds>k__BackingField, other.<DelayMilliseconds>k__BackingField);
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0000CB11 File Offset: 0x0000AD11
	[CompilerGenerated]
	public void Deconstruct(out int Attempt, out int DelayMilliseconds)
	{
		Attempt = this.Attempt;
		DelayMilliseconds = this.DelayMilliseconds;
	}
}
