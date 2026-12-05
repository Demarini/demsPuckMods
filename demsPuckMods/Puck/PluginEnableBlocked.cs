using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002EA RID: 746
public readonly struct PluginEnableBlocked : IEquatable<PluginEnableBlocked>
{
	// Token: 0x0600188B RID: 6283 RVA: 0x0003C21E File Offset: 0x0003A41E
	public PluginEnableBlocked(Plugin Plugin)
	{
		this.Plugin = Plugin;
	}

	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x0600188C RID: 6284 RVA: 0x0003C227 File Offset: 0x0003A427
	// (set) Token: 0x0600188D RID: 6285 RVA: 0x0003C21E File Offset: 0x0003A41E
	public Plugin Plugin { get; set; }

	// Token: 0x0600188E RID: 6286 RVA: 0x0003C230 File Offset: 0x0003A430
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PluginEnableBlocked");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x0003C27C File Offset: 0x0003A47C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Plugin = ");
		builder.Append(this.Plugin);
		return true;
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x0003C298 File Offset: 0x0003A498
	[CompilerGenerated]
	public static bool operator !=(PluginEnableBlocked left, PluginEnableBlocked right)
	{
		return !(left == right);
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x0003C2A4 File Offset: 0x0003A4A4
	[CompilerGenerated]
	public static bool operator ==(PluginEnableBlocked left, PluginEnableBlocked right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x0003C2AE File Offset: 0x0003A4AE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Plugin>.Default.GetHashCode(this.<Plugin>k__BackingField);
	}

	// Token: 0x06001893 RID: 6291 RVA: 0x0003C2C0 File Offset: 0x0003A4C0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PluginEnableBlocked && this.Equals((PluginEnableBlocked)obj);
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x0003C2D8 File Offset: 0x0003A4D8
	[CompilerGenerated]
	public bool Equals(PluginEnableBlocked other)
	{
		return EqualityComparer<Plugin>.Default.Equals(this.<Plugin>k__BackingField, other.<Plugin>k__BackingField);
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x0003C2F0 File Offset: 0x0003A4F0
	[CompilerGenerated]
	public void Deconstruct(out Plugin Plugin)
	{
		Plugin = this.Plugin;
	}
}
