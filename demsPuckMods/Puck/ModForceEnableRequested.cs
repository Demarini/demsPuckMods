using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002F2 RID: 754
public readonly struct ModForceEnableRequested : IEquatable<ModForceEnableRequested>
{
	// Token: 0x060018E7 RID: 6375 RVA: 0x0003C9EE File Offset: 0x0003ABEE
	public ModForceEnableRequested(string ModId)
	{
		this.ModId = ModId;
	}

	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x060018E8 RID: 6376 RVA: 0x0003C9F7 File Offset: 0x0003ABF7
	// (set) Token: 0x060018E9 RID: 6377 RVA: 0x0003C9EE File Offset: 0x0003ABEE
	public string ModId { get; set; }

	// Token: 0x060018EA RID: 6378 RVA: 0x0003CA00 File Offset: 0x0003AC00
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModForceEnableRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x0003CA4C File Offset: 0x0003AC4C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ModId = ");
		builder.Append(this.ModId);
		return true;
	}

	// Token: 0x060018EC RID: 6380 RVA: 0x0003CA68 File Offset: 0x0003AC68
	[CompilerGenerated]
	public static bool operator !=(ModForceEnableRequested left, ModForceEnableRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060018ED RID: 6381 RVA: 0x0003CA74 File Offset: 0x0003AC74
	[CompilerGenerated]
	public static bool operator ==(ModForceEnableRequested left, ModForceEnableRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060018EE RID: 6382 RVA: 0x0003CA7E File Offset: 0x0003AC7E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ModId>k__BackingField);
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x0003CA90 File Offset: 0x0003AC90
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModForceEnableRequested && this.Equals((ModForceEnableRequested)obj);
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x0003CAA8 File Offset: 0x0003ACA8
	[CompilerGenerated]
	public bool Equals(ModForceEnableRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ModId>k__BackingField, other.<ModId>k__BackingField);
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x0003CAC0 File Offset: 0x0003ACC0
	[CompilerGenerated]
	public void Deconstruct(out string ModId)
	{
		ModId = this.ModId;
	}
}
