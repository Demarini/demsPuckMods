using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000496 RID: 1174
public readonly struct SettingsShowPuckOutlineChangeRequested : IEquatable<SettingsShowPuckOutlineChangeRequested>
{
	// Token: 0x06002996 RID: 10646 RVA: 0x0006E39B File Offset: 0x0006C59B
	public SettingsShowPuckOutlineChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000652 RID: 1618
	// (get) Token: 0x06002997 RID: 10647 RVA: 0x0006E3A4 File Offset: 0x0006C5A4
	// (set) Token: 0x06002998 RID: 10648 RVA: 0x0006E39B File Offset: 0x0006C59B
	public bool Value { get; set; }

	// Token: 0x06002999 RID: 10649 RVA: 0x0006E3AC File Offset: 0x0006C5AC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowPuckOutlineChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600299A RID: 10650 RVA: 0x0006E3F8 File Offset: 0x0006C5F8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600299B RID: 10651 RVA: 0x0006E42D File Offset: 0x0006C62D
	[CompilerGenerated]
	public static bool operator !=(SettingsShowPuckOutlineChangeRequested left, SettingsShowPuckOutlineChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600299C RID: 10652 RVA: 0x0006E439 File Offset: 0x0006C639
	[CompilerGenerated]
	public static bool operator ==(SettingsShowPuckOutlineChangeRequested left, SettingsShowPuckOutlineChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600299D RID: 10653 RVA: 0x0006E443 File Offset: 0x0006C643
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x0600299E RID: 10654 RVA: 0x0006E455 File Offset: 0x0006C655
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowPuckOutlineChangeRequested && this.Equals((SettingsShowPuckOutlineChangeRequested)obj);
	}

	// Token: 0x0600299F RID: 10655 RVA: 0x0006E46D File Offset: 0x0006C66D
	[CompilerGenerated]
	public bool Equals(SettingsShowPuckOutlineChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060029A0 RID: 10656 RVA: 0x0006E485 File Offset: 0x0006C685
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
