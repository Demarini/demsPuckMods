using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200049C RID: 1180
public readonly struct SettingsVSyncChangeRequested : IEquatable<SettingsVSyncChangeRequested>
{
	// Token: 0x060029D8 RID: 10712 RVA: 0x0006E953 File Offset: 0x0006CB53
	public SettingsVSyncChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000658 RID: 1624
	// (get) Token: 0x060029D9 RID: 10713 RVA: 0x0006E95C File Offset: 0x0006CB5C
	// (set) Token: 0x060029DA RID: 10714 RVA: 0x0006E953 File Offset: 0x0006CB53
	public bool Value { get; set; }

	// Token: 0x060029DB RID: 10715 RVA: 0x0006E964 File Offset: 0x0006CB64
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsVSyncChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029DC RID: 10716 RVA: 0x0006E9B0 File Offset: 0x0006CBB0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060029DD RID: 10717 RVA: 0x0006E9E5 File Offset: 0x0006CBE5
	[CompilerGenerated]
	public static bool operator !=(SettingsVSyncChangeRequested left, SettingsVSyncChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060029DE RID: 10718 RVA: 0x0006E9F1 File Offset: 0x0006CBF1
	[CompilerGenerated]
	public static bool operator ==(SettingsVSyncChangeRequested left, SettingsVSyncChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060029DF RID: 10719 RVA: 0x0006E9FB File Offset: 0x0006CBFB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060029E0 RID: 10720 RVA: 0x0006EA0D File Offset: 0x0006CC0D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsVSyncChangeRequested && this.Equals((SettingsVSyncChangeRequested)obj);
	}

	// Token: 0x060029E1 RID: 10721 RVA: 0x0006EA25 File Offset: 0x0006CC25
	[CompilerGenerated]
	public bool Equals(SettingsVSyncChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060029E2 RID: 10722 RVA: 0x0006EA3D File Offset: 0x0006CC3D
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
