using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E3 RID: 739
public readonly struct ModEnableFailed : IEquatable<ModEnableFailed>
{
	// Token: 0x06001832 RID: 6194 RVA: 0x0003B942 File Offset: 0x00039B42
	public ModEnableFailed(Mod Mod)
	{
		this.Mod = Mod;
	}

	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x06001833 RID: 6195 RVA: 0x0003B94B File Offset: 0x00039B4B
	// (set) Token: 0x06001834 RID: 6196 RVA: 0x0003B942 File Offset: 0x00039B42
	public Mod Mod { get; set; }

	// Token: 0x06001835 RID: 6197 RVA: 0x0003B954 File Offset: 0x00039B54
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModEnableFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x0003B9A0 File Offset: 0x00039BA0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		return true;
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x0003B9BC File Offset: 0x00039BBC
	[CompilerGenerated]
	public static bool operator !=(ModEnableFailed left, ModEnableFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x0003B9C8 File Offset: 0x00039BC8
	[CompilerGenerated]
	public static bool operator ==(ModEnableFailed left, ModEnableFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x0003B9D2 File Offset: 0x00039BD2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField);
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x0003B9E4 File Offset: 0x00039BE4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModEnableFailed && this.Equals((ModEnableFailed)obj);
	}

	// Token: 0x0600183B RID: 6203 RVA: 0x0003B9FC File Offset: 0x00039BFC
	[CompilerGenerated]
	public bool Equals(ModEnableFailed other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField);
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x0003BA14 File Offset: 0x00039C14
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod)
	{
		Mod = this.Mod;
	}
}
