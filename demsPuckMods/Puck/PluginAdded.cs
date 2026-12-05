using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E8 RID: 744
public readonly struct PluginAdded : IEquatable<PluginAdded>
{
	// Token: 0x06001875 RID: 6261 RVA: 0x0003C067 File Offset: 0x0003A267
	public PluginAdded(Plugin Plugin)
	{
		this.Plugin = Plugin;
	}

	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x06001876 RID: 6262 RVA: 0x0003C070 File Offset: 0x0003A270
	// (set) Token: 0x06001877 RID: 6263 RVA: 0x0003C067 File Offset: 0x0003A267
	public Plugin Plugin { get; set; }

	// Token: 0x06001878 RID: 6264 RVA: 0x0003C078 File Offset: 0x0003A278
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PluginAdded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001879 RID: 6265 RVA: 0x0003C0C4 File Offset: 0x0003A2C4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Plugin = ");
		builder.Append(this.Plugin);
		return true;
	}

	// Token: 0x0600187A RID: 6266 RVA: 0x0003C0E0 File Offset: 0x0003A2E0
	[CompilerGenerated]
	public static bool operator !=(PluginAdded left, PluginAdded right)
	{
		return !(left == right);
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x0003C0EC File Offset: 0x0003A2EC
	[CompilerGenerated]
	public static bool operator ==(PluginAdded left, PluginAdded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600187C RID: 6268 RVA: 0x0003C0F6 File Offset: 0x0003A2F6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Plugin>.Default.GetHashCode(this.<Plugin>k__BackingField);
	}

	// Token: 0x0600187D RID: 6269 RVA: 0x0003C108 File Offset: 0x0003A308
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PluginAdded && this.Equals((PluginAdded)obj);
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x0003C120 File Offset: 0x0003A320
	[CompilerGenerated]
	public bool Equals(PluginAdded other)
	{
		return EqualityComparer<Plugin>.Default.Equals(this.<Plugin>k__BackingField, other.<Plugin>k__BackingField);
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x0003C138 File Offset: 0x0003A338
	[CompilerGenerated]
	public void Deconstruct(out Plugin Plugin)
	{
		Plugin = this.Plugin;
	}
}
