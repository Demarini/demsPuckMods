using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C1 RID: 193
public readonly struct PlayerAuthenticationPhaseChanged : IEquatable<PlayerAuthenticationPhaseChanged>
{
	// Token: 0x0600063B RID: 1595 RVA: 0x0000ED73 File Offset: 0x0000CF73
	public PlayerAuthenticationPhaseChanged(AuthenticationPhase OldAuthenticationPhase, AuthenticationPhase NewAuthenticationPhase)
	{
		this.OldAuthenticationPhase = OldAuthenticationPhase;
		this.NewAuthenticationPhase = NewAuthenticationPhase;
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x0600063C RID: 1596 RVA: 0x0000ED83 File Offset: 0x0000CF83
	// (set) Token: 0x0600063D RID: 1597 RVA: 0x0000ED8B File Offset: 0x0000CF8B
	public AuthenticationPhase OldAuthenticationPhase { get; set; }

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x0600063E RID: 1598 RVA: 0x0000ED94 File Offset: 0x0000CF94
	// (set) Token: 0x0600063F RID: 1599 RVA: 0x0000ED9C File Offset: 0x0000CF9C
	public AuthenticationPhase NewAuthenticationPhase { get; set; }

	// Token: 0x06000640 RID: 1600 RVA: 0x0000EDA8 File Offset: 0x0000CFA8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerAuthenticationPhaseChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x0000EDF4 File Offset: 0x0000CFF4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldAuthenticationPhase = ");
		builder.Append(this.OldAuthenticationPhase.ToString());
		builder.Append(", NewAuthenticationPhase = ");
		builder.Append(this.NewAuthenticationPhase.ToString());
		return true;
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x0000EE50 File Offset: 0x0000D050
	[CompilerGenerated]
	public static bool operator !=(PlayerAuthenticationPhaseChanged left, PlayerAuthenticationPhaseChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x0000EE5C File Offset: 0x0000D05C
	[CompilerGenerated]
	public static bool operator ==(PlayerAuthenticationPhaseChanged left, PlayerAuthenticationPhaseChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x0000EE66 File Offset: 0x0000D066
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<AuthenticationPhase>.Default.GetHashCode(this.<OldAuthenticationPhase>k__BackingField) * -1521134295 + EqualityComparer<AuthenticationPhase>.Default.GetHashCode(this.<NewAuthenticationPhase>k__BackingField);
	}

	// Token: 0x06000645 RID: 1605 RVA: 0x0000EE8F File Offset: 0x0000D08F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerAuthenticationPhaseChanged && this.Equals((PlayerAuthenticationPhaseChanged)obj);
	}

	// Token: 0x06000646 RID: 1606 RVA: 0x0000EEA7 File Offset: 0x0000D0A7
	[CompilerGenerated]
	public bool Equals(PlayerAuthenticationPhaseChanged other)
	{
		return EqualityComparer<AuthenticationPhase>.Default.Equals(this.<OldAuthenticationPhase>k__BackingField, other.<OldAuthenticationPhase>k__BackingField) && EqualityComparer<AuthenticationPhase>.Default.Equals(this.<NewAuthenticationPhase>k__BackingField, other.<NewAuthenticationPhase>k__BackingField);
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x0000EED9 File Offset: 0x0000D0D9
	[CompilerGenerated]
	public void Deconstruct(out AuthenticationPhase OldAuthenticationPhase, out AuthenticationPhase NewAuthenticationPhase)
	{
		OldAuthenticationPhase = this.OldAuthenticationPhase;
		NewAuthenticationPhase = this.NewAuthenticationPhase;
	}
}
