using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002EC RID: 748
public readonly struct PluginRemoved : IEquatable<PluginRemoved>
{
	// Token: 0x060018A1 RID: 6305 RVA: 0x0003C3D6 File Offset: 0x0003A5D6
	public PluginRemoved(Plugin Plugin)
	{
		this.Plugin = Plugin;
	}

	// Token: 0x170003E7 RID: 999
	// (get) Token: 0x060018A2 RID: 6306 RVA: 0x0003C3DF File Offset: 0x0003A5DF
	// (set) Token: 0x060018A3 RID: 6307 RVA: 0x0003C3D6 File Offset: 0x0003A5D6
	public Plugin Plugin { get; set; }

	// Token: 0x060018A4 RID: 6308 RVA: 0x0003C3E8 File Offset: 0x0003A5E8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PluginRemoved");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x0003C434 File Offset: 0x0003A634
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Plugin = ");
		builder.Append(this.Plugin);
		return true;
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x0003C450 File Offset: 0x0003A650
	[CompilerGenerated]
	public static bool operator !=(PluginRemoved left, PluginRemoved right)
	{
		return !(left == right);
	}

	// Token: 0x060018A7 RID: 6311 RVA: 0x0003C45C File Offset: 0x0003A65C
	[CompilerGenerated]
	public static bool operator ==(PluginRemoved left, PluginRemoved right)
	{
		return left.Equals(right);
	}

	// Token: 0x060018A8 RID: 6312 RVA: 0x0003C466 File Offset: 0x0003A666
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Plugin>.Default.GetHashCode(this.<Plugin>k__BackingField);
	}

	// Token: 0x060018A9 RID: 6313 RVA: 0x0003C478 File Offset: 0x0003A678
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PluginRemoved && this.Equals((PluginRemoved)obj);
	}

	// Token: 0x060018AA RID: 6314 RVA: 0x0003C490 File Offset: 0x0003A690
	[CompilerGenerated]
	public bool Equals(PluginRemoved other)
	{
		return EqualityComparer<Plugin>.Default.Equals(this.<Plugin>k__BackingField, other.<Plugin>k__BackingField);
	}

	// Token: 0x060018AB RID: 6315 RVA: 0x0003C4A8 File Offset: 0x0003A6A8
	[CompilerGenerated]
	public void Deconstruct(out Plugin Plugin)
	{
		Plugin = this.Plugin;
	}
}
