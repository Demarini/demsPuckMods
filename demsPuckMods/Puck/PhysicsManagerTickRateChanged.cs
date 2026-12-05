using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000247 RID: 583
public readonly struct PhysicsManagerTickRateChanged : IEquatable<PhysicsManagerTickRateChanged>
{
	// Token: 0x06001258 RID: 4696 RVA: 0x0002B433 File Offset: 0x00029633
	public PhysicsManagerTickRateChanged(int OldTickRate, int NewTickRate)
	{
		this.OldTickRate = OldTickRate;
		this.NewTickRate = NewTickRate;
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06001259 RID: 4697 RVA: 0x0002B443 File Offset: 0x00029643
	// (set) Token: 0x0600125A RID: 4698 RVA: 0x0002B44B File Offset: 0x0002964B
	public int OldTickRate { get; set; }

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x0600125B RID: 4699 RVA: 0x0002B454 File Offset: 0x00029654
	// (set) Token: 0x0600125C RID: 4700 RVA: 0x0002B45C File Offset: 0x0002965C
	public int NewTickRate { get; set; }

	// Token: 0x0600125D RID: 4701 RVA: 0x0002B468 File Offset: 0x00029668
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PhysicsManagerTickRateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0002B4B4 File Offset: 0x000296B4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldTickRate = ");
		builder.Append(this.OldTickRate.ToString());
		builder.Append(", NewTickRate = ");
		builder.Append(this.NewTickRate.ToString());
		return true;
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x0002B510 File Offset: 0x00029710
	[CompilerGenerated]
	public static bool operator !=(PhysicsManagerTickRateChanged left, PhysicsManagerTickRateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x0002B51C File Offset: 0x0002971C
	[CompilerGenerated]
	public static bool operator ==(PhysicsManagerTickRateChanged left, PhysicsManagerTickRateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x0002B526 File Offset: 0x00029726
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldTickRate>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewTickRate>k__BackingField);
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x0002B54F File Offset: 0x0002974F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PhysicsManagerTickRateChanged && this.Equals((PhysicsManagerTickRateChanged)obj);
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x0002B567 File Offset: 0x00029767
	[CompilerGenerated]
	public bool Equals(PhysicsManagerTickRateChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldTickRate>k__BackingField, other.<OldTickRate>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewTickRate>k__BackingField, other.<NewTickRate>k__BackingField);
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x0002B599 File Offset: 0x00029799
	[CompilerGenerated]
	public void Deconstruct(out int OldTickRate, out int NewTickRate)
	{
		OldTickRate = this.OldTickRate;
		NewTickRate = this.NewTickRate;
	}
}
