using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E5 RID: 741
public readonly struct ModStateChanged : IEquatable<ModStateChanged>
{
	// Token: 0x06001848 RID: 6216 RVA: 0x0003BAFA File Offset: 0x00039CFA
	public ModStateChanged(Mod Mod, BasePluginState OldState, BasePluginState NewState)
	{
		this.Mod = Mod;
		this.OldState = OldState;
		this.NewState = NewState;
	}

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x06001849 RID: 6217 RVA: 0x0003BB11 File Offset: 0x00039D11
	// (set) Token: 0x0600184A RID: 6218 RVA: 0x0003BB19 File Offset: 0x00039D19
	public Mod Mod { get; set; }

	// Token: 0x170003DB RID: 987
	// (get) Token: 0x0600184B RID: 6219 RVA: 0x0003BB22 File Offset: 0x00039D22
	// (set) Token: 0x0600184C RID: 6220 RVA: 0x0003BB2A File Offset: 0x00039D2A
	public BasePluginState OldState { get; set; }

	// Token: 0x170003DC RID: 988
	// (get) Token: 0x0600184D RID: 6221 RVA: 0x0003BB33 File Offset: 0x00039D33
	// (set) Token: 0x0600184E RID: 6222 RVA: 0x0003BB3B File Offset: 0x00039D3B
	public BasePluginState NewState { get; set; }

	// Token: 0x0600184F RID: 6223 RVA: 0x0003BB44 File Offset: 0x00039D44
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x0003BB90 File Offset: 0x00039D90
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		builder.Append(", OldState = ");
		builder.Append(this.OldState);
		builder.Append(", NewState = ");
		builder.Append(this.NewState);
		return true;
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x0003BBE9 File Offset: 0x00039DE9
	[CompilerGenerated]
	public static bool operator !=(ModStateChanged left, ModStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x0003BBF5 File Offset: 0x00039DF5
	[CompilerGenerated]
	public static bool operator ==(ModStateChanged left, ModStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x0003BBFF File Offset: 0x00039DFF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField) * -1521134295 + EqualityComparer<BasePluginState>.Default.GetHashCode(this.<OldState>k__BackingField)) * -1521134295 + EqualityComparer<BasePluginState>.Default.GetHashCode(this.<NewState>k__BackingField);
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x0003BC3F File Offset: 0x00039E3F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModStateChanged && this.Equals((ModStateChanged)obj);
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x0003BC58 File Offset: 0x00039E58
	[CompilerGenerated]
	public bool Equals(ModStateChanged other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField) && EqualityComparer<BasePluginState>.Default.Equals(this.<OldState>k__BackingField, other.<OldState>k__BackingField) && EqualityComparer<BasePluginState>.Default.Equals(this.<NewState>k__BackingField, other.<NewState>k__BackingField);
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x0003BCAD File Offset: 0x00039EAD
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod, out BasePluginState OldState, out BasePluginState NewState)
	{
		Mod = this.Mod;
		OldState = this.OldState;
		NewState = this.NewState;
	}
}
