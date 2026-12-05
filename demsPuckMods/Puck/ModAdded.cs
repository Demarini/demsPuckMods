using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E0 RID: 736
public readonly struct ModAdded : IEquatable<ModAdded>
{
	// Token: 0x06001811 RID: 6161 RVA: 0x0003B6AD File Offset: 0x000398AD
	public ModAdded(Mod Mod)
	{
		this.Mod = Mod;
	}

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x06001812 RID: 6162 RVA: 0x0003B6B6 File Offset: 0x000398B6
	// (set) Token: 0x06001813 RID: 6163 RVA: 0x0003B6AD File Offset: 0x000398AD
	public Mod Mod { get; set; }

	// Token: 0x06001814 RID: 6164 RVA: 0x0003B6C0 File Offset: 0x000398C0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModAdded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001815 RID: 6165 RVA: 0x0003B70C File Offset: 0x0003990C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		return true;
	}

	// Token: 0x06001816 RID: 6166 RVA: 0x0003B728 File Offset: 0x00039928
	[CompilerGenerated]
	public static bool operator !=(ModAdded left, ModAdded right)
	{
		return !(left == right);
	}

	// Token: 0x06001817 RID: 6167 RVA: 0x0003B734 File Offset: 0x00039934
	[CompilerGenerated]
	public static bool operator ==(ModAdded left, ModAdded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001818 RID: 6168 RVA: 0x0003B73E File Offset: 0x0003993E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField);
	}

	// Token: 0x06001819 RID: 6169 RVA: 0x0003B750 File Offset: 0x00039950
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModAdded && this.Equals((ModAdded)obj);
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x0003B768 File Offset: 0x00039968
	[CompilerGenerated]
	public bool Equals(ModAdded other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField);
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x0003B780 File Offset: 0x00039980
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod)
	{
		Mod = this.Mod;
	}
}
