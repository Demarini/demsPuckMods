using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000463 RID: 1123
public readonly struct MotionBlurChanged : IEquatable<MotionBlurChanged>
{
	// Token: 0x06002753 RID: 10067 RVA: 0x0006AE73 File Offset: 0x00069073
	public MotionBlurChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000616 RID: 1558
	// (get) Token: 0x06002754 RID: 10068 RVA: 0x0006AE83 File Offset: 0x00069083
	// (set) Token: 0x06002755 RID: 10069 RVA: 0x0006AE8B File Offset: 0x0006908B
	public bool OldValue { get; set; }

	// Token: 0x17000617 RID: 1559
	// (get) Token: 0x06002756 RID: 10070 RVA: 0x0006AE94 File Offset: 0x00069094
	// (set) Token: 0x06002757 RID: 10071 RVA: 0x0006AE9C File Offset: 0x0006909C
	public bool NewValue { get; set; }

	// Token: 0x06002758 RID: 10072 RVA: 0x0006AEA8 File Offset: 0x000690A8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MotionBlurChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002759 RID: 10073 RVA: 0x0006AEF4 File Offset: 0x000690F4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600275A RID: 10074 RVA: 0x0006AF50 File Offset: 0x00069150
	[CompilerGenerated]
	public static bool operator !=(MotionBlurChanged left, MotionBlurChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600275B RID: 10075 RVA: 0x0006AF5C File Offset: 0x0006915C
	[CompilerGenerated]
	public static bool operator ==(MotionBlurChanged left, MotionBlurChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600275C RID: 10076 RVA: 0x0006AF66 File Offset: 0x00069166
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600275D RID: 10077 RVA: 0x0006AF8F File Offset: 0x0006918F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MotionBlurChanged && this.Equals((MotionBlurChanged)obj);
	}

	// Token: 0x0600275E RID: 10078 RVA: 0x0006AFA7 File Offset: 0x000691A7
	[CompilerGenerated]
	public bool Equals(MotionBlurChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x0600275F RID: 10079 RVA: 0x0006AFD9 File Offset: 0x000691D9
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
