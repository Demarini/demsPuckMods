using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000482 RID: 1154
public readonly struct SettingsMaxMatchmakingPingChangeRequested : IEquatable<SettingsMaxMatchmakingPingChangeRequested>
{
	// Token: 0x060028BA RID: 10426 RVA: 0x0006D08B File Offset: 0x0006B28B
	public SettingsMaxMatchmakingPingChangeRequested(int Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700063E RID: 1598
	// (get) Token: 0x060028BB RID: 10427 RVA: 0x0006D094 File Offset: 0x0006B294
	// (set) Token: 0x060028BC RID: 10428 RVA: 0x0006D08B File Offset: 0x0006B28B
	public int Value { get; set; }

	// Token: 0x060028BD RID: 10429 RVA: 0x0006D09C File Offset: 0x0006B29C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsMaxMatchmakingPingChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060028BE RID: 10430 RVA: 0x0006D0E8 File Offset: 0x0006B2E8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x0006D11D File Offset: 0x0006B31D
	[CompilerGenerated]
	public static bool operator !=(SettingsMaxMatchmakingPingChangeRequested left, SettingsMaxMatchmakingPingChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060028C0 RID: 10432 RVA: 0x0006D129 File Offset: 0x0006B329
	[CompilerGenerated]
	public static bool operator ==(SettingsMaxMatchmakingPingChangeRequested left, SettingsMaxMatchmakingPingChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028C1 RID: 10433 RVA: 0x0006D133 File Offset: 0x0006B333
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028C2 RID: 10434 RVA: 0x0006D145 File Offset: 0x0006B345
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsMaxMatchmakingPingChangeRequested && this.Equals((SettingsMaxMatchmakingPingChangeRequested)obj);
	}

	// Token: 0x060028C3 RID: 10435 RVA: 0x0006D15D File Offset: 0x0006B35D
	[CompilerGenerated]
	public bool Equals(SettingsMaxMatchmakingPingChangeRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028C4 RID: 10436 RVA: 0x0006D175 File Offset: 0x0006B375
	[CompilerGenerated]
	public void Deconstruct(out int Value)
	{
		Value = this.Value;
	}
}
