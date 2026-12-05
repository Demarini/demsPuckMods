using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000450 RID: 1104
public readonly struct GlobalStickSensitivityChanged : IEquatable<GlobalStickSensitivityChanged>
{
	// Token: 0x06002654 RID: 9812 RVA: 0x00069083 File Offset: 0x00067283
	public GlobalStickSensitivityChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005EC RID: 1516
	// (get) Token: 0x06002655 RID: 9813 RVA: 0x00069093 File Offset: 0x00067293
	// (set) Token: 0x06002656 RID: 9814 RVA: 0x0006909B File Offset: 0x0006729B
	public float OldValue { get; set; }

	// Token: 0x170005ED RID: 1517
	// (get) Token: 0x06002657 RID: 9815 RVA: 0x000690A4 File Offset: 0x000672A4
	// (set) Token: 0x06002658 RID: 9816 RVA: 0x000690AC File Offset: 0x000672AC
	public float NewValue { get; set; }

	// Token: 0x06002659 RID: 9817 RVA: 0x000690B8 File Offset: 0x000672B8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GlobalStickSensitivityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600265A RID: 9818 RVA: 0x00069104 File Offset: 0x00067304
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600265B RID: 9819 RVA: 0x00069160 File Offset: 0x00067360
	[CompilerGenerated]
	public static bool operator !=(GlobalStickSensitivityChanged left, GlobalStickSensitivityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600265C RID: 9820 RVA: 0x0006916C File Offset: 0x0006736C
	[CompilerGenerated]
	public static bool operator ==(GlobalStickSensitivityChanged left, GlobalStickSensitivityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600265D RID: 9821 RVA: 0x00069176 File Offset: 0x00067376
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600265E RID: 9822 RVA: 0x0006919F File Offset: 0x0006739F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GlobalStickSensitivityChanged && this.Equals((GlobalStickSensitivityChanged)obj);
	}

	// Token: 0x0600265F RID: 9823 RVA: 0x000691B7 File Offset: 0x000673B7
	[CompilerGenerated]
	public bool Equals(GlobalStickSensitivityChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002660 RID: 9824 RVA: 0x000691E9 File Offset: 0x000673E9
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
