using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E9 RID: 745
public readonly struct PluginDisableFailed : IEquatable<PluginDisableFailed>
{
	// Token: 0x06001880 RID: 6272 RVA: 0x0003C142 File Offset: 0x0003A342
	public PluginDisableFailed(Plugin Plugin)
	{
		this.Plugin = Plugin;
	}

	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x06001881 RID: 6273 RVA: 0x0003C14B File Offset: 0x0003A34B
	// (set) Token: 0x06001882 RID: 6274 RVA: 0x0003C142 File Offset: 0x0003A342
	public Plugin Plugin { get; set; }

	// Token: 0x06001883 RID: 6275 RVA: 0x0003C154 File Offset: 0x0003A354
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PluginDisableFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x0003C1A0 File Offset: 0x0003A3A0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Plugin = ");
		builder.Append(this.Plugin);
		return true;
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x0003C1BC File Offset: 0x0003A3BC
	[CompilerGenerated]
	public static bool operator !=(PluginDisableFailed left, PluginDisableFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x0003C1C8 File Offset: 0x0003A3C8
	[CompilerGenerated]
	public static bool operator ==(PluginDisableFailed left, PluginDisableFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x0003C1D2 File Offset: 0x0003A3D2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Plugin>.Default.GetHashCode(this.<Plugin>k__BackingField);
	}

	// Token: 0x06001888 RID: 6280 RVA: 0x0003C1E4 File Offset: 0x0003A3E4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PluginDisableFailed && this.Equals((PluginDisableFailed)obj);
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x0003C1FC File Offset: 0x0003A3FC
	[CompilerGenerated]
	public bool Equals(PluginDisableFailed other)
	{
		return EqualityComparer<Plugin>.Default.Equals(this.<Plugin>k__BackingField, other.<Plugin>k__BackingField);
	}

	// Token: 0x0600188A RID: 6282 RVA: 0x0003C214 File Offset: 0x0003A414
	[CompilerGenerated]
	public void Deconstruct(out Plugin Plugin)
	{
		Plugin = this.Plugin;
	}
}
