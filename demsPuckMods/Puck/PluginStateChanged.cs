using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002ED RID: 749
public readonly struct PluginStateChanged : IEquatable<PluginStateChanged>
{
	// Token: 0x060018AC RID: 6316 RVA: 0x0003C4B2 File Offset: 0x0003A6B2
	public PluginStateChanged(Plugin Plugin, BasePluginState OldState, BasePluginState NewState)
	{
		this.Plugin = Plugin;
		this.OldState = OldState;
		this.NewState = NewState;
	}

	// Token: 0x170003E8 RID: 1000
	// (get) Token: 0x060018AD RID: 6317 RVA: 0x0003C4C9 File Offset: 0x0003A6C9
	// (set) Token: 0x060018AE RID: 6318 RVA: 0x0003C4D1 File Offset: 0x0003A6D1
	public Plugin Plugin { get; set; }

	// Token: 0x170003E9 RID: 1001
	// (get) Token: 0x060018AF RID: 6319 RVA: 0x0003C4DA File Offset: 0x0003A6DA
	// (set) Token: 0x060018B0 RID: 6320 RVA: 0x0003C4E2 File Offset: 0x0003A6E2
	public BasePluginState OldState { get; set; }

	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x060018B1 RID: 6321 RVA: 0x0003C4EB File Offset: 0x0003A6EB
	// (set) Token: 0x060018B2 RID: 6322 RVA: 0x0003C4F3 File Offset: 0x0003A6F3
	public BasePluginState NewState { get; set; }

	// Token: 0x060018B3 RID: 6323 RVA: 0x0003C4FC File Offset: 0x0003A6FC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PluginStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x0003C548 File Offset: 0x0003A748
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Plugin = ");
		builder.Append(this.Plugin);
		builder.Append(", OldState = ");
		builder.Append(this.OldState);
		builder.Append(", NewState = ");
		builder.Append(this.NewState);
		return true;
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x0003C5A1 File Offset: 0x0003A7A1
	[CompilerGenerated]
	public static bool operator !=(PluginStateChanged left, PluginStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x0003C5AD File Offset: 0x0003A7AD
	[CompilerGenerated]
	public static bool operator ==(PluginStateChanged left, PluginStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x0003C5B7 File Offset: 0x0003A7B7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Plugin>.Default.GetHashCode(this.<Plugin>k__BackingField) * -1521134295 + EqualityComparer<BasePluginState>.Default.GetHashCode(this.<OldState>k__BackingField)) * -1521134295 + EqualityComparer<BasePluginState>.Default.GetHashCode(this.<NewState>k__BackingField);
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x0003C5F7 File Offset: 0x0003A7F7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PluginStateChanged && this.Equals((PluginStateChanged)obj);
	}

	// Token: 0x060018B9 RID: 6329 RVA: 0x0003C610 File Offset: 0x0003A810
	[CompilerGenerated]
	public bool Equals(PluginStateChanged other)
	{
		return EqualityComparer<Plugin>.Default.Equals(this.<Plugin>k__BackingField, other.<Plugin>k__BackingField) && EqualityComparer<BasePluginState>.Default.Equals(this.<OldState>k__BackingField, other.<OldState>k__BackingField) && EqualityComparer<BasePluginState>.Default.Equals(this.<NewState>k__BackingField, other.<NewState>k__BackingField);
	}

	// Token: 0x060018BA RID: 6330 RVA: 0x0003C665 File Offset: 0x0003A865
	[CompilerGenerated]
	public void Deconstruct(out Plugin Plugin, out BasePluginState OldState, out BasePluginState NewState)
	{
		Plugin = this.Plugin;
		OldState = this.OldState;
		NewState = this.NewState;
	}
}
