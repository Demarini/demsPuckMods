using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200035A RID: 858
public readonly struct StickPositionerSpawned : IEveryoneEvent, IEquatable<StickPositionerSpawned>
{
	// Token: 0x06001D99 RID: 7577 RVA: 0x0004B88B File Offset: 0x00049A8B
	public StickPositionerSpawned(StickPositioner StickPositioner)
	{
		this.StickPositioner = StickPositioner;
	}

	// Token: 0x170004CB RID: 1227
	// (get) Token: 0x06001D9A RID: 7578 RVA: 0x0004B894 File Offset: 0x00049A94
	// (set) Token: 0x06001D9B RID: 7579 RVA: 0x0004B88B File Offset: 0x00049A8B
	public StickPositioner StickPositioner { get; set; }

	// Token: 0x06001D9C RID: 7580 RVA: 0x0004B89C File Offset: 0x00049A9C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StickPositionerSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D9D RID: 7581 RVA: 0x0004B8E8 File Offset: 0x00049AE8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("StickPositioner = ");
		builder.Append(this.StickPositioner);
		return true;
	}

	// Token: 0x06001D9E RID: 7582 RVA: 0x0004B904 File Offset: 0x00049B04
	[CompilerGenerated]
	public static bool operator !=(StickPositionerSpawned left, StickPositionerSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001D9F RID: 7583 RVA: 0x0004B910 File Offset: 0x00049B10
	[CompilerGenerated]
	public static bool operator ==(StickPositionerSpawned left, StickPositionerSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001DA0 RID: 7584 RVA: 0x0004B91A File Offset: 0x00049B1A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<StickPositioner>.Default.GetHashCode(this.<StickPositioner>k__BackingField);
	}

	// Token: 0x06001DA1 RID: 7585 RVA: 0x0004B92C File Offset: 0x00049B2C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is StickPositionerSpawned && this.Equals((StickPositionerSpawned)obj);
	}

	// Token: 0x06001DA2 RID: 7586 RVA: 0x0004B944 File Offset: 0x00049B44
	[CompilerGenerated]
	public bool Equals(StickPositionerSpawned other)
	{
		return EqualityComparer<StickPositioner>.Default.Equals(this.<StickPositioner>k__BackingField, other.<StickPositioner>k__BackingField);
	}

	// Token: 0x06001DA3 RID: 7587 RVA: 0x0004B95C File Offset: 0x00049B5C
	[CompilerGenerated]
	public void Deconstruct(out StickPositioner StickPositioner)
	{
		StickPositioner = this.StickPositioner;
	}
}
