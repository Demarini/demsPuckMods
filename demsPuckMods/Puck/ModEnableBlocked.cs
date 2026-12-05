using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E2 RID: 738
public readonly struct ModEnableBlocked : IEquatable<ModEnableBlocked>
{
	// Token: 0x06001827 RID: 6183 RVA: 0x0003B866 File Offset: 0x00039A66
	public ModEnableBlocked(Mod Mod)
	{
		this.Mod = Mod;
	}

	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x06001828 RID: 6184 RVA: 0x0003B86F File Offset: 0x00039A6F
	// (set) Token: 0x06001829 RID: 6185 RVA: 0x0003B866 File Offset: 0x00039A66
	public Mod Mod { get; set; }

	// Token: 0x0600182A RID: 6186 RVA: 0x0003B878 File Offset: 0x00039A78
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModEnableBlocked");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x0003B8C4 File Offset: 0x00039AC4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		return true;
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x0003B8E0 File Offset: 0x00039AE0
	[CompilerGenerated]
	public static bool operator !=(ModEnableBlocked left, ModEnableBlocked right)
	{
		return !(left == right);
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x0003B8EC File Offset: 0x00039AEC
	[CompilerGenerated]
	public static bool operator ==(ModEnableBlocked left, ModEnableBlocked right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x0003B8F6 File Offset: 0x00039AF6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField);
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x0003B908 File Offset: 0x00039B08
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModEnableBlocked && this.Equals((ModEnableBlocked)obj);
	}

	// Token: 0x06001830 RID: 6192 RVA: 0x0003B920 File Offset: 0x00039B20
	[CompilerGenerated]
	public bool Equals(ModEnableBlocked other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField);
	}

	// Token: 0x06001831 RID: 6193 RVA: 0x0003B938 File Offset: 0x00039B38
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod)
	{
		Mod = this.Mod;
	}
}
