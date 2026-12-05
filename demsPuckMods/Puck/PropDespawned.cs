using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200038E RID: 910
public readonly struct PropDespawned : IEveryoneEvent, IEquatable<PropDespawned>
{
	// Token: 0x06001FE0 RID: 8160 RVA: 0x00056129 File Offset: 0x00054329
	public PropDespawned(Prop Prop)
	{
		this.Prop = Prop;
	}

	// Token: 0x17000509 RID: 1289
	// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x00056132 File Offset: 0x00054332
	// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x00056129 File Offset: 0x00054329
	public Prop Prop { get; set; }

	// Token: 0x06001FE3 RID: 8163 RVA: 0x0005613C File Offset: 0x0005433C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PropDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001FE4 RID: 8164 RVA: 0x00056188 File Offset: 0x00054388
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Prop = ");
		builder.Append(this.Prop);
		return true;
	}

	// Token: 0x06001FE5 RID: 8165 RVA: 0x000561A4 File Offset: 0x000543A4
	[CompilerGenerated]
	public static bool operator !=(PropDespawned left, PropDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001FE6 RID: 8166 RVA: 0x000561B0 File Offset: 0x000543B0
	[CompilerGenerated]
	public static bool operator ==(PropDespawned left, PropDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001FE7 RID: 8167 RVA: 0x000561BA File Offset: 0x000543BA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Prop>.Default.GetHashCode(this.<Prop>k__BackingField);
	}

	// Token: 0x06001FE8 RID: 8168 RVA: 0x000561CC File Offset: 0x000543CC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PropDespawned && this.Equals((PropDespawned)obj);
	}

	// Token: 0x06001FE9 RID: 8169 RVA: 0x000561E4 File Offset: 0x000543E4
	[CompilerGenerated]
	public bool Equals(PropDespawned other)
	{
		return EqualityComparer<Prop>.Default.Equals(this.<Prop>k__BackingField, other.<Prop>k__BackingField);
	}

	// Token: 0x06001FEA RID: 8170 RVA: 0x000561FC File Offset: 0x000543FC
	[CompilerGenerated]
	public void Deconstruct(out Prop Prop)
	{
		Prop = this.Prop;
	}
}
