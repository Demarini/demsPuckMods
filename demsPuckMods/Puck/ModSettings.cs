using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020002DE RID: 734
public readonly struct ModSettings : IEquatable<ModSettings>
{
	// Token: 0x06001803 RID: 6147 RVA: 0x0003B511 File Offset: 0x00039711
	public ModSettings(bool IsEnabled, ushort? ForceEnabledVersion)
	{
		this.IsEnabled = IsEnabled;
		this.ForceEnabledVersion = ForceEnabledVersion;
	}

	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x06001804 RID: 6148 RVA: 0x0003B521 File Offset: 0x00039721
	// (set) Token: 0x06001805 RID: 6149 RVA: 0x0003B529 File Offset: 0x00039729
	public bool IsEnabled { get; set; }

	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x06001806 RID: 6150 RVA: 0x0003B532 File Offset: 0x00039732
	// (set) Token: 0x06001807 RID: 6151 RVA: 0x0003B53A File Offset: 0x0003973A
	public ushort? ForceEnabledVersion { get; set; }

	// Token: 0x06001808 RID: 6152 RVA: 0x0003B544 File Offset: 0x00039744
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModSettings");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001809 RID: 6153 RVA: 0x0003B590 File Offset: 0x00039790
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("IsEnabled = ");
		builder.Append(this.IsEnabled.ToString());
		builder.Append(", ForceEnabledVersion = ");
		builder.Append(this.ForceEnabledVersion.ToString());
		return true;
	}

	// Token: 0x0600180A RID: 6154 RVA: 0x0003B5EC File Offset: 0x000397EC
	[CompilerGenerated]
	public static bool operator !=(ModSettings left, ModSettings right)
	{
		return !(left == right);
	}

	// Token: 0x0600180B RID: 6155 RVA: 0x0003B5F8 File Offset: 0x000397F8
	[CompilerGenerated]
	public static bool operator ==(ModSettings left, ModSettings right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600180C RID: 6156 RVA: 0x0003B602 File Offset: 0x00039802
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<IsEnabled>k__BackingField) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.<ForceEnabledVersion>k__BackingField);
	}

	// Token: 0x0600180D RID: 6157 RVA: 0x0003B62B File Offset: 0x0003982B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModSettings && this.Equals((ModSettings)obj);
	}

	// Token: 0x0600180E RID: 6158 RVA: 0x0003B643 File Offset: 0x00039843
	[CompilerGenerated]
	public bool Equals(ModSettings other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<IsEnabled>k__BackingField, other.<IsEnabled>k__BackingField) && EqualityComparer<ushort?>.Default.Equals(this.<ForceEnabledVersion>k__BackingField, other.<ForceEnabledVersion>k__BackingField);
	}

	// Token: 0x0600180F RID: 6159 RVA: 0x0003B675 File Offset: 0x00039875
	[CompilerGenerated]
	public void Deconstruct(out bool IsEnabled, out ushort? ForceEnabledVersion)
	{
		IsEnabled = this.IsEnabled;
		ForceEnabledVersion = this.ForceEnabledVersion;
	}

	// Token: 0x040008F9 RID: 2297
	[NoAutoStaticsCleanup]
	public static readonly ModSettings Default = new ModSettings(false, null);
}
