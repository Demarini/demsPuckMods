using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000474 RID: 1140
public readonly struct SettingsFpsLimitChangeRequested : IEquatable<SettingsFpsLimitChangeRequested>
{
	// Token: 0x06002820 RID: 10272 RVA: 0x0006C333 File Offset: 0x0006A533
	public SettingsFpsLimitChangeRequested(int Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000630 RID: 1584
	// (get) Token: 0x06002821 RID: 10273 RVA: 0x0006C33C File Offset: 0x0006A53C
	// (set) Token: 0x06002822 RID: 10274 RVA: 0x0006C333 File Offset: 0x0006A533
	public int Value { get; set; }

	// Token: 0x06002823 RID: 10275 RVA: 0x0006C344 File Offset: 0x0006A544
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsFpsLimitChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002824 RID: 10276 RVA: 0x0006C390 File Offset: 0x0006A590
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002825 RID: 10277 RVA: 0x0006C3C5 File Offset: 0x0006A5C5
	[CompilerGenerated]
	public static bool operator !=(SettingsFpsLimitChangeRequested left, SettingsFpsLimitChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002826 RID: 10278 RVA: 0x0006C3D1 File Offset: 0x0006A5D1
	[CompilerGenerated]
	public static bool operator ==(SettingsFpsLimitChangeRequested left, SettingsFpsLimitChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002827 RID: 10279 RVA: 0x0006C3DB File Offset: 0x0006A5DB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002828 RID: 10280 RVA: 0x0006C3ED File Offset: 0x0006A5ED
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsFpsLimitChangeRequested && this.Equals((SettingsFpsLimitChangeRequested)obj);
	}

	// Token: 0x06002829 RID: 10281 RVA: 0x0006C405 File Offset: 0x0006A605
	[CompilerGenerated]
	public bool Equals(SettingsFpsLimitChangeRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x0600282A RID: 10282 RVA: 0x0006C41D File Offset: 0x0006A61D
	[CompilerGenerated]
	public void Deconstruct(out int Value)
	{
		Value = this.Value;
	}
}
