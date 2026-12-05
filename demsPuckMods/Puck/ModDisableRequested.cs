using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002EE RID: 750
public readonly struct ModDisableRequested : IEquatable<ModDisableRequested>
{
	// Token: 0x060018BB RID: 6331 RVA: 0x0003C67F File Offset: 0x0003A87F
	public ModDisableRequested(Mod Mod)
	{
		this.Mod = Mod;
	}

	// Token: 0x170003EB RID: 1003
	// (get) Token: 0x060018BC RID: 6332 RVA: 0x0003C688 File Offset: 0x0003A888
	// (set) Token: 0x060018BD RID: 6333 RVA: 0x0003C67F File Offset: 0x0003A87F
	public Mod Mod { get; set; }

	// Token: 0x060018BE RID: 6334 RVA: 0x0003C690 File Offset: 0x0003A890
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModDisableRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x0003C6DC File Offset: 0x0003A8DC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		return true;
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x0003C6F8 File Offset: 0x0003A8F8
	[CompilerGenerated]
	public static bool operator !=(ModDisableRequested left, ModDisableRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060018C1 RID: 6337 RVA: 0x0003C704 File Offset: 0x0003A904
	[CompilerGenerated]
	public static bool operator ==(ModDisableRequested left, ModDisableRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x0003C70E File Offset: 0x0003A90E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField);
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x0003C720 File Offset: 0x0003A920
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModDisableRequested && this.Equals((ModDisableRequested)obj);
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x0003C738 File Offset: 0x0003A938
	[CompilerGenerated]
	public bool Equals(ModDisableRequested other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField);
	}

	// Token: 0x060018C5 RID: 6341 RVA: 0x0003C750 File Offset: 0x0003A950
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod)
	{
		Mod = this.Mod;
	}
}
