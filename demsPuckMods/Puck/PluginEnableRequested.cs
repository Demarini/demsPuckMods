using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002F1 RID: 753
public readonly struct PluginEnableRequested : IEquatable<PluginEnableRequested>
{
	// Token: 0x060018DC RID: 6364 RVA: 0x0003C912 File Offset: 0x0003AB12
	public PluginEnableRequested(Plugin Plugin)
	{
		this.Plugin = Plugin;
	}

	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x060018DD RID: 6365 RVA: 0x0003C91B File Offset: 0x0003AB1B
	// (set) Token: 0x060018DE RID: 6366 RVA: 0x0003C912 File Offset: 0x0003AB12
	public Plugin Plugin { get; set; }

	// Token: 0x060018DF RID: 6367 RVA: 0x0003C924 File Offset: 0x0003AB24
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PluginEnableRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x0003C970 File Offset: 0x0003AB70
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Plugin = ");
		builder.Append(this.Plugin);
		return true;
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x0003C98C File Offset: 0x0003AB8C
	[CompilerGenerated]
	public static bool operator !=(PluginEnableRequested left, PluginEnableRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x0003C998 File Offset: 0x0003AB98
	[CompilerGenerated]
	public static bool operator ==(PluginEnableRequested left, PluginEnableRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x0003C9A2 File Offset: 0x0003ABA2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Plugin>.Default.GetHashCode(this.<Plugin>k__BackingField);
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x0003C9B4 File Offset: 0x0003ABB4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PluginEnableRequested && this.Equals((PluginEnableRequested)obj);
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x0003C9CC File Offset: 0x0003ABCC
	[CompilerGenerated]
	public bool Equals(PluginEnableRequested other)
	{
		return EqualityComparer<Plugin>.Default.Equals(this.<Plugin>k__BackingField, other.<Plugin>k__BackingField);
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x0003C9E4 File Offset: 0x0003ABE4
	[CompilerGenerated]
	public void Deconstruct(out Plugin Plugin)
	{
		Plugin = this.Plugin;
	}
}
