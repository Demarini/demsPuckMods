using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000DC RID: 220
public readonly struct ServerAuthenticationPhaseChanged : IEquatable<ServerAuthenticationPhaseChanged>
{
	// Token: 0x06000734 RID: 1844 RVA: 0x0001082C File Offset: 0x0000EA2C
	public ServerAuthenticationPhaseChanged(AuthenticationPhase OldAuthenticationPhase, AuthenticationPhase NewAuthenticationPhase)
	{
		this.OldAuthenticationPhase = OldAuthenticationPhase;
		this.NewAuthenticationPhase = NewAuthenticationPhase;
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06000735 RID: 1845 RVA: 0x0001083C File Offset: 0x0000EA3C
	// (set) Token: 0x06000736 RID: 1846 RVA: 0x00010844 File Offset: 0x0000EA44
	public AuthenticationPhase OldAuthenticationPhase { get; set; }

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x06000737 RID: 1847 RVA: 0x0001084D File Offset: 0x0000EA4D
	// (set) Token: 0x06000738 RID: 1848 RVA: 0x00010855 File Offset: 0x0000EA55
	public AuthenticationPhase NewAuthenticationPhase { get; set; }

	// Token: 0x06000739 RID: 1849 RVA: 0x00010860 File Offset: 0x0000EA60
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerAuthenticationPhaseChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x000108AC File Offset: 0x0000EAAC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldAuthenticationPhase = ");
		builder.Append(this.OldAuthenticationPhase.ToString());
		builder.Append(", NewAuthenticationPhase = ");
		builder.Append(this.NewAuthenticationPhase.ToString());
		return true;
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x00010908 File Offset: 0x0000EB08
	[CompilerGenerated]
	public static bool operator !=(ServerAuthenticationPhaseChanged left, ServerAuthenticationPhaseChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x00010914 File Offset: 0x0000EB14
	[CompilerGenerated]
	public static bool operator ==(ServerAuthenticationPhaseChanged left, ServerAuthenticationPhaseChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x0001091E File Offset: 0x0000EB1E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<AuthenticationPhase>.Default.GetHashCode(this.<OldAuthenticationPhase>k__BackingField) * -1521134295 + EqualityComparer<AuthenticationPhase>.Default.GetHashCode(this.<NewAuthenticationPhase>k__BackingField);
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x00010947 File Offset: 0x0000EB47
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerAuthenticationPhaseChanged && this.Equals((ServerAuthenticationPhaseChanged)obj);
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x0001095F File Offset: 0x0000EB5F
	[CompilerGenerated]
	public bool Equals(ServerAuthenticationPhaseChanged other)
	{
		return EqualityComparer<AuthenticationPhase>.Default.Equals(this.<OldAuthenticationPhase>k__BackingField, other.<OldAuthenticationPhase>k__BackingField) && EqualityComparer<AuthenticationPhase>.Default.Equals(this.<NewAuthenticationPhase>k__BackingField, other.<NewAuthenticationPhase>k__BackingField);
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x00010991 File Offset: 0x0000EB91
	[CompilerGenerated]
	public void Deconstruct(out AuthenticationPhase OldAuthenticationPhase, out AuthenticationPhase NewAuthenticationPhase)
	{
		OldAuthenticationPhase = this.OldAuthenticationPhase;
		NewAuthenticationPhase = this.NewAuthenticationPhase;
	}
}
