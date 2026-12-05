using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000097 RID: 151
public readonly struct BackendConnecting : IEquatable<BackendConnecting>
{
	// Token: 0x060004C4 RID: 1220 RVA: 0x0000C8D2 File Offset: 0x0000AAD2
	public BackendConnecting(string Url)
	{
		this.Url = Url;
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000C8DB File Offset: 0x0000AADB
	// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0000C8D2 File Offset: 0x0000AAD2
	public string Url { get; set; }

	// Token: 0x060004C7 RID: 1223 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BackendConnecting");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x0000C930 File Offset: 0x0000AB30
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Url = ");
		builder.Append(this.Url);
		return true;
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x0000C94C File Offset: 0x0000AB4C
	[CompilerGenerated]
	public static bool operator !=(BackendConnecting left, BackendConnecting right)
	{
		return !(left == right);
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x0000C958 File Offset: 0x0000AB58
	[CompilerGenerated]
	public static bool operator ==(BackendConnecting left, BackendConnecting right)
	{
		return left.Equals(right);
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x0000C962 File Offset: 0x0000AB62
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Url>k__BackingField);
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x0000C974 File Offset: 0x0000AB74
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BackendConnecting && this.Equals((BackendConnecting)obj);
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x0000C98C File Offset: 0x0000AB8C
	[CompilerGenerated]
	public bool Equals(BackendConnecting other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Url>k__BackingField, other.<Url>k__BackingField);
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0000C9A4 File Offset: 0x0000ABA4
	[CompilerGenerated]
	public void Deconstruct(out string Url)
	{
		Url = this.Url;
	}
}
