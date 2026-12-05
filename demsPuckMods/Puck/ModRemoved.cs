using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E4 RID: 740
public readonly struct ModRemoved : IEquatable<ModRemoved>
{
	// Token: 0x0600183D RID: 6205 RVA: 0x0003BA1E File Offset: 0x00039C1E
	public ModRemoved(Mod Mod)
	{
		this.Mod = Mod;
	}

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x0600183E RID: 6206 RVA: 0x0003BA27 File Offset: 0x00039C27
	// (set) Token: 0x0600183F RID: 6207 RVA: 0x0003BA1E File Offset: 0x00039C1E
	public Mod Mod { get; set; }

	// Token: 0x06001840 RID: 6208 RVA: 0x0003BA30 File Offset: 0x00039C30
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModRemoved");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001841 RID: 6209 RVA: 0x0003BA7C File Offset: 0x00039C7C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		return true;
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x0003BA98 File Offset: 0x00039C98
	[CompilerGenerated]
	public static bool operator !=(ModRemoved left, ModRemoved right)
	{
		return !(left == right);
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x0003BAA4 File Offset: 0x00039CA4
	[CompilerGenerated]
	public static bool operator ==(ModRemoved left, ModRemoved right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x0003BAAE File Offset: 0x00039CAE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField);
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x0003BAC0 File Offset: 0x00039CC0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModRemoved && this.Equals((ModRemoved)obj);
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x0003BAD8 File Offset: 0x00039CD8
	[CompilerGenerated]
	public bool Equals(ModRemoved other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField);
	}

	// Token: 0x06001847 RID: 6215 RVA: 0x0003BAF0 File Offset: 0x00039CF0
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod)
	{
		Mod = this.Mod;
	}
}
