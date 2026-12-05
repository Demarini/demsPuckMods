using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000451 RID: 1105
public readonly struct GlobalVolumeChanged : IEquatable<GlobalVolumeChanged>
{
	// Token: 0x06002661 RID: 9825 RVA: 0x000691FB File Offset: 0x000673FB
	public GlobalVolumeChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005EE RID: 1518
	// (get) Token: 0x06002662 RID: 9826 RVA: 0x0006920B File Offset: 0x0006740B
	// (set) Token: 0x06002663 RID: 9827 RVA: 0x00069213 File Offset: 0x00067413
	public float OldValue { get; set; }

	// Token: 0x170005EF RID: 1519
	// (get) Token: 0x06002664 RID: 9828 RVA: 0x0006921C File Offset: 0x0006741C
	// (set) Token: 0x06002665 RID: 9829 RVA: 0x00069224 File Offset: 0x00067424
	public float NewValue { get; set; }

	// Token: 0x06002666 RID: 9830 RVA: 0x00069230 File Offset: 0x00067430
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GlobalVolumeChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002667 RID: 9831 RVA: 0x0006927C File Offset: 0x0006747C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002668 RID: 9832 RVA: 0x000692D8 File Offset: 0x000674D8
	[CompilerGenerated]
	public static bool operator !=(GlobalVolumeChanged left, GlobalVolumeChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002669 RID: 9833 RVA: 0x000692E4 File Offset: 0x000674E4
	[CompilerGenerated]
	public static bool operator ==(GlobalVolumeChanged left, GlobalVolumeChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600266A RID: 9834 RVA: 0x000692EE File Offset: 0x000674EE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600266B RID: 9835 RVA: 0x00069317 File Offset: 0x00067517
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GlobalVolumeChanged && this.Equals((GlobalVolumeChanged)obj);
	}

	// Token: 0x0600266C RID: 9836 RVA: 0x0006932F File Offset: 0x0006752F
	[CompilerGenerated]
	public bool Equals(GlobalVolumeChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x0600266D RID: 9837 RVA: 0x00069361 File Offset: 0x00067561
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
