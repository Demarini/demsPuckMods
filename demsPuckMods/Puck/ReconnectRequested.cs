using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001EB RID: 491
public readonly struct ReconnectRequested : IEquatable<ReconnectRequested>
{
	// Token: 0x06000E96 RID: 3734 RVA: 0x0001F78B File Offset: 0x0001D98B
	public ReconnectRequested(string Password = null)
	{
		this.Password = Password;
	}

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06000E97 RID: 3735 RVA: 0x0001F794 File Offset: 0x0001D994
	// (set) Token: 0x06000E98 RID: 3736 RVA: 0x0001F78B File Offset: 0x0001D98B
	public string Password { get; set; }

	// Token: 0x06000E99 RID: 3737 RVA: 0x0001F79C File Offset: 0x0001D99C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReconnectRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x0001F7E8 File Offset: 0x0001D9E8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Password = ");
		builder.Append(this.Password);
		return true;
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x0001F804 File Offset: 0x0001DA04
	[CompilerGenerated]
	public static bool operator !=(ReconnectRequested left, ReconnectRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x0001F810 File Offset: 0x0001DA10
	[CompilerGenerated]
	public static bool operator ==(ReconnectRequested left, ReconnectRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x0001F81A File Offset: 0x0001DA1A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Password>k__BackingField);
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x0001F82C File Offset: 0x0001DA2C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReconnectRequested && this.Equals((ReconnectRequested)obj);
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x0001F844 File Offset: 0x0001DA44
	[CompilerGenerated]
	public bool Equals(ReconnectRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Password>k__BackingField, other.<Password>k__BackingField);
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x0001F85C File Offset: 0x0001DA5C
	[CompilerGenerated]
	public void Deconstruct(out string Password)
	{
		Password = this.Password;
	}
}
