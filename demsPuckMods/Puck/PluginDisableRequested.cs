using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002F0 RID: 752
public readonly struct PluginDisableRequested : IEquatable<PluginDisableRequested>
{
	// Token: 0x060018D1 RID: 6353 RVA: 0x0003C836 File Offset: 0x0003AA36
	public PluginDisableRequested(Plugin Plugin)
	{
		this.Plugin = Plugin;
	}

	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x060018D2 RID: 6354 RVA: 0x0003C83F File Offset: 0x0003AA3F
	// (set) Token: 0x060018D3 RID: 6355 RVA: 0x0003C836 File Offset: 0x0003AA36
	public Plugin Plugin { get; set; }

	// Token: 0x060018D4 RID: 6356 RVA: 0x0003C848 File Offset: 0x0003AA48
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PluginDisableRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x0003C894 File Offset: 0x0003AA94
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Plugin = ");
		builder.Append(this.Plugin);
		return true;
	}

	// Token: 0x060018D6 RID: 6358 RVA: 0x0003C8B0 File Offset: 0x0003AAB0
	[CompilerGenerated]
	public static bool operator !=(PluginDisableRequested left, PluginDisableRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060018D7 RID: 6359 RVA: 0x0003C8BC File Offset: 0x0003AABC
	[CompilerGenerated]
	public static bool operator ==(PluginDisableRequested left, PluginDisableRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x0003C8C6 File Offset: 0x0003AAC6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Plugin>.Default.GetHashCode(this.<Plugin>k__BackingField);
	}

	// Token: 0x060018D9 RID: 6361 RVA: 0x0003C8D8 File Offset: 0x0003AAD8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PluginDisableRequested && this.Equals((PluginDisableRequested)obj);
	}

	// Token: 0x060018DA RID: 6362 RVA: 0x0003C8F0 File Offset: 0x0003AAF0
	[CompilerGenerated]
	public bool Equals(PluginDisableRequested other)
	{
		return EqualityComparer<Plugin>.Default.Equals(this.<Plugin>k__BackingField, other.<Plugin>k__BackingField);
	}

	// Token: 0x060018DB RID: 6363 RVA: 0x0003C908 File Offset: 0x0003AB08
	[CompilerGenerated]
	public void Deconstruct(out Plugin Plugin)
	{
		Plugin = this.Plugin;
	}
}
