using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001E3 RID: 483
public readonly struct ReconnectWithPasswordRequested : IEquatable<ReconnectWithPasswordRequested>
{
	// Token: 0x06000E68 RID: 3688 RVA: 0x0001F363 File Offset: 0x0001D563
	public ReconnectWithPasswordRequested(string Password)
	{
		this.Password = Password;
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x06000E69 RID: 3689 RVA: 0x0001F36C File Offset: 0x0001D56C
	// (set) Token: 0x06000E6A RID: 3690 RVA: 0x0001F363 File Offset: 0x0001D563
	public string Password { get; set; }

	// Token: 0x06000E6B RID: 3691 RVA: 0x0001F374 File Offset: 0x0001D574
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReconnectWithPasswordRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0001F3C0 File Offset: 0x0001D5C0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Password = ");
		builder.Append(this.Password);
		return true;
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0001F3DC File Offset: 0x0001D5DC
	[CompilerGenerated]
	public static bool operator !=(ReconnectWithPasswordRequested left, ReconnectWithPasswordRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x0001F3E8 File Offset: 0x0001D5E8
	[CompilerGenerated]
	public static bool operator ==(ReconnectWithPasswordRequested left, ReconnectWithPasswordRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x0001F3F2 File Offset: 0x0001D5F2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Password>k__BackingField);
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x0001F404 File Offset: 0x0001D604
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReconnectWithPasswordRequested && this.Equals((ReconnectWithPasswordRequested)obj);
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x0001F41C File Offset: 0x0001D61C
	[CompilerGenerated]
	public bool Equals(ReconnectWithPasswordRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Password>k__BackingField, other.<Password>k__BackingField);
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x0001F434 File Offset: 0x0001D634
	[CompilerGenerated]
	public void Deconstruct(out string Password)
	{
		Password = this.Password;
	}
}
