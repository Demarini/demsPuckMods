using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000470 RID: 1136
public readonly struct SettingsChatScaleChangeRequested : IEquatable<SettingsChatScaleChangeRequested>
{
	// Token: 0x060027F4 RID: 10228 RVA: 0x0006BF63 File Offset: 0x0006A163
	public SettingsChatScaleChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700062C RID: 1580
	// (get) Token: 0x060027F5 RID: 10229 RVA: 0x0006BF6C File Offset: 0x0006A16C
	// (set) Token: 0x060027F6 RID: 10230 RVA: 0x0006BF63 File Offset: 0x0006A163
	public float Value { get; set; }

	// Token: 0x060027F7 RID: 10231 RVA: 0x0006BF74 File Offset: 0x0006A174
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsChatScaleChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060027F8 RID: 10232 RVA: 0x0006BFC0 File Offset: 0x0006A1C0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060027F9 RID: 10233 RVA: 0x0006BFF5 File Offset: 0x0006A1F5
	[CompilerGenerated]
	public static bool operator !=(SettingsChatScaleChangeRequested left, SettingsChatScaleChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060027FA RID: 10234 RVA: 0x0006C001 File Offset: 0x0006A201
	[CompilerGenerated]
	public static bool operator ==(SettingsChatScaleChangeRequested left, SettingsChatScaleChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060027FB RID: 10235 RVA: 0x0006C00B File Offset: 0x0006A20B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060027FC RID: 10236 RVA: 0x0006C01D File Offset: 0x0006A21D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsChatScaleChangeRequested && this.Equals((SettingsChatScaleChangeRequested)obj);
	}

	// Token: 0x060027FD RID: 10237 RVA: 0x0006C035 File Offset: 0x0006A235
	[CompilerGenerated]
	public bool Equals(SettingsChatScaleChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060027FE RID: 10238 RVA: 0x0006C04D File Offset: 0x0006A24D
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
