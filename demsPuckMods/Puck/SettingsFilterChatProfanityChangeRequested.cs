using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000472 RID: 1138
public readonly struct SettingsFilterChatProfanityChangeRequested : IEquatable<SettingsFilterChatProfanityChangeRequested>
{
	// Token: 0x0600280A RID: 10250 RVA: 0x0006C14B File Offset: 0x0006A34B
	public SettingsFilterChatProfanityChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700062E RID: 1582
	// (get) Token: 0x0600280B RID: 10251 RVA: 0x0006C154 File Offset: 0x0006A354
	// (set) Token: 0x0600280C RID: 10252 RVA: 0x0006C14B File Offset: 0x0006A34B
	public bool Value { get; set; }

	// Token: 0x0600280D RID: 10253 RVA: 0x0006C15C File Offset: 0x0006A35C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsFilterChatProfanityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600280E RID: 10254 RVA: 0x0006C1A8 File Offset: 0x0006A3A8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600280F RID: 10255 RVA: 0x0006C1DD File Offset: 0x0006A3DD
	[CompilerGenerated]
	public static bool operator !=(SettingsFilterChatProfanityChangeRequested left, SettingsFilterChatProfanityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002810 RID: 10256 RVA: 0x0006C1E9 File Offset: 0x0006A3E9
	[CompilerGenerated]
	public static bool operator ==(SettingsFilterChatProfanityChangeRequested left, SettingsFilterChatProfanityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002811 RID: 10257 RVA: 0x0006C1F3 File Offset: 0x0006A3F3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002812 RID: 10258 RVA: 0x0006C205 File Offset: 0x0006A405
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsFilterChatProfanityChangeRequested && this.Equals((SettingsFilterChatProfanityChangeRequested)obj);
	}

	// Token: 0x06002813 RID: 10259 RVA: 0x0006C21D File Offset: 0x0006A41D
	[CompilerGenerated]
	public bool Equals(SettingsFilterChatProfanityChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002814 RID: 10260 RVA: 0x0006C235 File Offset: 0x0006A435
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
