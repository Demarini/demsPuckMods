using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002EB RID: 747
public readonly struct PluginEnableFailed : IEquatable<PluginEnableFailed>
{
	// Token: 0x06001896 RID: 6294 RVA: 0x0003C2FA File Offset: 0x0003A4FA
	public PluginEnableFailed(Plugin Plugin)
	{
		this.Plugin = Plugin;
	}

	// Token: 0x170003E6 RID: 998
	// (get) Token: 0x06001897 RID: 6295 RVA: 0x0003C303 File Offset: 0x0003A503
	// (set) Token: 0x06001898 RID: 6296 RVA: 0x0003C2FA File Offset: 0x0003A4FA
	public Plugin Plugin { get; set; }

	// Token: 0x06001899 RID: 6297 RVA: 0x0003C30C File Offset: 0x0003A50C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PluginEnableFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x0003C358 File Offset: 0x0003A558
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Plugin = ");
		builder.Append(this.Plugin);
		return true;
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x0003C374 File Offset: 0x0003A574
	[CompilerGenerated]
	public static bool operator !=(PluginEnableFailed left, PluginEnableFailed right)
	{
		return !(left == right);
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x0003C380 File Offset: 0x0003A580
	[CompilerGenerated]
	public static bool operator ==(PluginEnableFailed left, PluginEnableFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600189D RID: 6301 RVA: 0x0003C38A File Offset: 0x0003A58A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Plugin>.Default.GetHashCode(this.<Plugin>k__BackingField);
	}

	// Token: 0x0600189E RID: 6302 RVA: 0x0003C39C File Offset: 0x0003A59C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PluginEnableFailed && this.Equals((PluginEnableFailed)obj);
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x0003C3B4 File Offset: 0x0003A5B4
	[CompilerGenerated]
	public bool Equals(PluginEnableFailed other)
	{
		return EqualityComparer<Plugin>.Default.Equals(this.<Plugin>k__BackingField, other.<Plugin>k__BackingField);
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x0003C3CC File Offset: 0x0003A5CC
	[CompilerGenerated]
	public void Deconstruct(out Plugin Plugin)
	{
		Plugin = this.Plugin;
	}
}
