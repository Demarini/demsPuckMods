using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200038F RID: 911
public readonly struct PropDespawnRequested : IServerEvent, IEquatable<PropDespawnRequested>
{
	// Token: 0x06001FEB RID: 8171 RVA: 0x00056206 File Offset: 0x00054406
	public PropDespawnRequested(Prop Prop)
	{
		this.Prop = Prop;
	}

	// Token: 0x1700050A RID: 1290
	// (get) Token: 0x06001FEC RID: 8172 RVA: 0x0005620F File Offset: 0x0005440F
	// (set) Token: 0x06001FED RID: 8173 RVA: 0x00056206 File Offset: 0x00054406
	public Prop Prop { get; set; }

	// Token: 0x06001FEE RID: 8174 RVA: 0x00056218 File Offset: 0x00054418
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PropDespawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001FEF RID: 8175 RVA: 0x00056264 File Offset: 0x00054464
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Prop = ");
		builder.Append(this.Prop);
		return true;
	}

	// Token: 0x06001FF0 RID: 8176 RVA: 0x00056280 File Offset: 0x00054480
	[CompilerGenerated]
	public static bool operator !=(PropDespawnRequested left, PropDespawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001FF1 RID: 8177 RVA: 0x0005628C File Offset: 0x0005448C
	[CompilerGenerated]
	public static bool operator ==(PropDespawnRequested left, PropDespawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001FF2 RID: 8178 RVA: 0x00056296 File Offset: 0x00054496
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Prop>.Default.GetHashCode(this.<Prop>k__BackingField);
	}

	// Token: 0x06001FF3 RID: 8179 RVA: 0x000562A8 File Offset: 0x000544A8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PropDespawnRequested && this.Equals((PropDespawnRequested)obj);
	}

	// Token: 0x06001FF4 RID: 8180 RVA: 0x000562C0 File Offset: 0x000544C0
	[CompilerGenerated]
	public bool Equals(PropDespawnRequested other)
	{
		return EqualityComparer<Prop>.Default.Equals(this.<Prop>k__BackingField, other.<Prop>k__BackingField);
	}

	// Token: 0x06001FF5 RID: 8181 RVA: 0x000562D8 File Offset: 0x000544D8
	[CompilerGenerated]
	public void Deconstruct(out Prop Prop)
	{
		Prop = this.Prop;
	}
}
