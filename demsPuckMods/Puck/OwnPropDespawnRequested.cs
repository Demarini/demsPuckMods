using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000389 RID: 905
public readonly struct OwnPropDespawnRequested : IEquatable<OwnPropDespawnRequested>
{
	// Token: 0x06001FA3 RID: 8099 RVA: 0x00055B37 File Offset: 0x00053D37
	public OwnPropDespawnRequested(Prop Prop)
	{
		this.Prop = Prop;
	}

	// Token: 0x17000501 RID: 1281
	// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x00055B40 File Offset: 0x00053D40
	// (set) Token: 0x06001FA5 RID: 8101 RVA: 0x00055B37 File Offset: 0x00053D37
	public Prop Prop { get; set; }

	// Token: 0x06001FA6 RID: 8102 RVA: 0x00055B48 File Offset: 0x00053D48
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OwnPropDespawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001FA7 RID: 8103 RVA: 0x00055B94 File Offset: 0x00053D94
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Prop = ");
		builder.Append(this.Prop);
		return true;
	}

	// Token: 0x06001FA8 RID: 8104 RVA: 0x00055BB0 File Offset: 0x00053DB0
	[CompilerGenerated]
	public static bool operator !=(OwnPropDespawnRequested left, OwnPropDespawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001FA9 RID: 8105 RVA: 0x00055BBC File Offset: 0x00053DBC
	[CompilerGenerated]
	public static bool operator ==(OwnPropDespawnRequested left, OwnPropDespawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001FAA RID: 8106 RVA: 0x00055BC6 File Offset: 0x00053DC6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Prop>.Default.GetHashCode(this.<Prop>k__BackingField);
	}

	// Token: 0x06001FAB RID: 8107 RVA: 0x00055BD8 File Offset: 0x00053DD8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is OwnPropDespawnRequested && this.Equals((OwnPropDespawnRequested)obj);
	}

	// Token: 0x06001FAC RID: 8108 RVA: 0x00055BF0 File Offset: 0x00053DF0
	[CompilerGenerated]
	public bool Equals(OwnPropDespawnRequested other)
	{
		return EqualityComparer<Prop>.Default.Equals(this.<Prop>k__BackingField, other.<Prop>k__BackingField);
	}

	// Token: 0x06001FAD RID: 8109 RVA: 0x00055C08 File Offset: 0x00053E08
	[CompilerGenerated]
	public void Deconstruct(out Prop Prop)
	{
		Prop = this.Prop;
	}
}
