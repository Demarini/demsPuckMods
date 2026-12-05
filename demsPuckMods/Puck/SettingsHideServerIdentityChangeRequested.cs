using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200047F RID: 1151
public readonly struct SettingsHideServerIdentityChangeRequested : IEquatable<SettingsHideServerIdentityChangeRequested>
{
	// Token: 0x06002899 RID: 10393 RVA: 0x0006CDAF File Offset: 0x0006AFAF
	public SettingsHideServerIdentityChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700063B RID: 1595
	// (get) Token: 0x0600289A RID: 10394 RVA: 0x0006CDB8 File Offset: 0x0006AFB8
	// (set) Token: 0x0600289B RID: 10395 RVA: 0x0006CDAF File Offset: 0x0006AFAF
	public bool Value { get; set; }

	// Token: 0x0600289C RID: 10396 RVA: 0x0006CDC0 File Offset: 0x0006AFC0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsHideServerIdentityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600289D RID: 10397 RVA: 0x0006CE0C File Offset: 0x0006B00C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600289E RID: 10398 RVA: 0x0006CE41 File Offset: 0x0006B041
	[CompilerGenerated]
	public static bool operator !=(SettingsHideServerIdentityChangeRequested left, SettingsHideServerIdentityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600289F RID: 10399 RVA: 0x0006CE4D File Offset: 0x0006B04D
	[CompilerGenerated]
	public static bool operator ==(SettingsHideServerIdentityChangeRequested left, SettingsHideServerIdentityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028A0 RID: 10400 RVA: 0x0006CE57 File Offset: 0x0006B057
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028A1 RID: 10401 RVA: 0x0006CE69 File Offset: 0x0006B069
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsHideServerIdentityChangeRequested && this.Equals((SettingsHideServerIdentityChangeRequested)obj);
	}

	// Token: 0x060028A2 RID: 10402 RVA: 0x0006CE81 File Offset: 0x0006B081
	[CompilerGenerated]
	public bool Equals(SettingsHideServerIdentityChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028A3 RID: 10403 RVA: 0x0006CE99 File Offset: 0x0006B099
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
