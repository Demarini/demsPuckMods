using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002EF RID: 751
public readonly struct ModEnableRequested : IEquatable<ModEnableRequested>
{
	// Token: 0x060018C6 RID: 6342 RVA: 0x0003C75A File Offset: 0x0003A95A
	public ModEnableRequested(Mod Mod)
	{
		this.Mod = Mod;
	}

	// Token: 0x170003EC RID: 1004
	// (get) Token: 0x060018C7 RID: 6343 RVA: 0x0003C763 File Offset: 0x0003A963
	// (set) Token: 0x060018C8 RID: 6344 RVA: 0x0003C75A File Offset: 0x0003A95A
	public Mod Mod { get; set; }

	// Token: 0x060018C9 RID: 6345 RVA: 0x0003C76C File Offset: 0x0003A96C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModEnableRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x0003C7B8 File Offset: 0x0003A9B8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		return true;
	}

	// Token: 0x060018CB RID: 6347 RVA: 0x0003C7D4 File Offset: 0x0003A9D4
	[CompilerGenerated]
	public static bool operator !=(ModEnableRequested left, ModEnableRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060018CC RID: 6348 RVA: 0x0003C7E0 File Offset: 0x0003A9E0
	[CompilerGenerated]
	public static bool operator ==(ModEnableRequested left, ModEnableRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060018CD RID: 6349 RVA: 0x0003C7EA File Offset: 0x0003A9EA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField);
	}

	// Token: 0x060018CE RID: 6350 RVA: 0x0003C7FC File Offset: 0x0003A9FC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModEnableRequested && this.Equals((ModEnableRequested)obj);
	}

	// Token: 0x060018CF RID: 6351 RVA: 0x0003C814 File Offset: 0x0003AA14
	[CompilerGenerated]
	public bool Equals(ModEnableRequested other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField);
	}

	// Token: 0x060018D0 RID: 6352 RVA: 0x0003C82C File Offset: 0x0003AA2C
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod)
	{
		Mod = this.Mod;
	}
}
