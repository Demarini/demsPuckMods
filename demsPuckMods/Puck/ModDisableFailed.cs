using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E1 RID: 737
public readonly struct ModDisableFailed : IEquatable<ModDisableFailed>
{
	// Token: 0x0600181C RID: 6172 RVA: 0x0003B78A File Offset: 0x0003998A
	public ModDisableFailed(Mod Mod)
	{
		this.Mod = Mod;
	}

	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x0600181D RID: 6173 RVA: 0x0003B793 File Offset: 0x00039993
	// (set) Token: 0x0600181E RID: 6174 RVA: 0x0003B78A File Offset: 0x0003998A
	public Mod Mod { get; set; }

	// Token: 0x0600181F RID: 6175 RVA: 0x0003B79C File Offset: 0x0003999C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModDisableFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x0003B7E8 File Offset: 0x000399E8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		return true;
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x0003B804 File Offset: 0x00039A04
	[CompilerGenerated]
	public static bool operator !=(ModDisableFailed left, ModDisableFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x0003B810 File Offset: 0x00039A10
	[CompilerGenerated]
	public static bool operator ==(ModDisableFailed left, ModDisableFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x0003B81A File Offset: 0x00039A1A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField);
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x0003B82C File Offset: 0x00039A2C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModDisableFailed && this.Equals((ModDisableFailed)obj);
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x0003B844 File Offset: 0x00039A44
	[CompilerGenerated]
	public bool Equals(ModDisableFailed other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField);
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x0003B85C File Offset: 0x00039A5C
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod)
	{
		Mod = this.Mod;
	}
}
