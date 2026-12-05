using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000490 RID: 1168
public readonly struct SettingsShowGameUserInterfaceChangeRequested : IEquatable<SettingsShowGameUserInterfaceChangeRequested>
{
	// Token: 0x06002954 RID: 10580 RVA: 0x0006DDE3 File Offset: 0x0006BFE3
	public SettingsShowGameUserInterfaceChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700064C RID: 1612
	// (get) Token: 0x06002955 RID: 10581 RVA: 0x0006DDEC File Offset: 0x0006BFEC
	// (set) Token: 0x06002956 RID: 10582 RVA: 0x0006DDE3 File Offset: 0x0006BFE3
	public bool Value { get; set; }

	// Token: 0x06002957 RID: 10583 RVA: 0x0006DDF4 File Offset: 0x0006BFF4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowGameUserInterfaceChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002958 RID: 10584 RVA: 0x0006DE40 File Offset: 0x0006C040
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002959 RID: 10585 RVA: 0x0006DE75 File Offset: 0x0006C075
	[CompilerGenerated]
	public static bool operator !=(SettingsShowGameUserInterfaceChangeRequested left, SettingsShowGameUserInterfaceChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600295A RID: 10586 RVA: 0x0006DE81 File Offset: 0x0006C081
	[CompilerGenerated]
	public static bool operator ==(SettingsShowGameUserInterfaceChangeRequested left, SettingsShowGameUserInterfaceChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600295B RID: 10587 RVA: 0x0006DE8B File Offset: 0x0006C08B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x0600295C RID: 10588 RVA: 0x0006DE9D File Offset: 0x0006C09D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowGameUserInterfaceChangeRequested && this.Equals((SettingsShowGameUserInterfaceChangeRequested)obj);
	}

	// Token: 0x0600295D RID: 10589 RVA: 0x0006DEB5 File Offset: 0x0006C0B5
	[CompilerGenerated]
	public bool Equals(SettingsShowGameUserInterfaceChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x0600295E RID: 10590 RVA: 0x0006DECD File Offset: 0x0006C0CD
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
