using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000488 RID: 1160
public readonly struct SettingsMotionBlurChangeRequested : IEquatable<SettingsMotionBlurChangeRequested>
{
	// Token: 0x060028FC RID: 10492 RVA: 0x0006D643 File Offset: 0x0006B843
	public SettingsMotionBlurChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000644 RID: 1604
	// (get) Token: 0x060028FD RID: 10493 RVA: 0x0006D64C File Offset: 0x0006B84C
	// (set) Token: 0x060028FE RID: 10494 RVA: 0x0006D643 File Offset: 0x0006B843
	public bool Value { get; set; }

	// Token: 0x060028FF RID: 10495 RVA: 0x0006D654 File Offset: 0x0006B854
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsMotionBlurChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002900 RID: 10496 RVA: 0x0006D6A0 File Offset: 0x0006B8A0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002901 RID: 10497 RVA: 0x0006D6D5 File Offset: 0x0006B8D5
	[CompilerGenerated]
	public static bool operator !=(SettingsMotionBlurChangeRequested left, SettingsMotionBlurChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002902 RID: 10498 RVA: 0x0006D6E1 File Offset: 0x0006B8E1
	[CompilerGenerated]
	public static bool operator ==(SettingsMotionBlurChangeRequested left, SettingsMotionBlurChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002903 RID: 10499 RVA: 0x0006D6EB File Offset: 0x0006B8EB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002904 RID: 10500 RVA: 0x0006D6FD File Offset: 0x0006B8FD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsMotionBlurChangeRequested && this.Equals((SettingsMotionBlurChangeRequested)obj);
	}

	// Token: 0x06002905 RID: 10501 RVA: 0x0006D715 File Offset: 0x0006B915
	[CompilerGenerated]
	public bool Equals(SettingsMotionBlurChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002906 RID: 10502 RVA: 0x0006D72D File Offset: 0x0006B92D
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
