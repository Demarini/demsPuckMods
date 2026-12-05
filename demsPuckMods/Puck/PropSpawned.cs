using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000390 RID: 912
public readonly struct PropSpawned : IEveryoneEvent, IEquatable<PropSpawned>
{
	// Token: 0x06001FF6 RID: 8182 RVA: 0x000562E2 File Offset: 0x000544E2
	public PropSpawned(Prop Prop)
	{
		this.Prop = Prop;
	}

	// Token: 0x1700050B RID: 1291
	// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x000562EB File Offset: 0x000544EB
	// (set) Token: 0x06001FF8 RID: 8184 RVA: 0x000562E2 File Offset: 0x000544E2
	public Prop Prop { get; set; }

	// Token: 0x06001FF9 RID: 8185 RVA: 0x000562F4 File Offset: 0x000544F4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PropSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001FFA RID: 8186 RVA: 0x00056340 File Offset: 0x00054540
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Prop = ");
		builder.Append(this.Prop);
		return true;
	}

	// Token: 0x06001FFB RID: 8187 RVA: 0x0005635C File Offset: 0x0005455C
	[CompilerGenerated]
	public static bool operator !=(PropSpawned left, PropSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001FFC RID: 8188 RVA: 0x00056368 File Offset: 0x00054568
	[CompilerGenerated]
	public static bool operator ==(PropSpawned left, PropSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001FFD RID: 8189 RVA: 0x00056372 File Offset: 0x00054572
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Prop>.Default.GetHashCode(this.<Prop>k__BackingField);
	}

	// Token: 0x06001FFE RID: 8190 RVA: 0x00056384 File Offset: 0x00054584
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PropSpawned && this.Equals((PropSpawned)obj);
	}

	// Token: 0x06001FFF RID: 8191 RVA: 0x0005639C File Offset: 0x0005459C
	[CompilerGenerated]
	public bool Equals(PropSpawned other)
	{
		return EqualityComparer<Prop>.Default.Equals(this.<Prop>k__BackingField, other.<Prop>k__BackingField);
	}

	// Token: 0x06002000 RID: 8192 RVA: 0x000563B4 File Offset: 0x000545B4
	[CompilerGenerated]
	public void Deconstruct(out Prop Prop)
	{
		Prop = this.Prop;
	}
}
