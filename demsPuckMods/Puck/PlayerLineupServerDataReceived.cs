using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000E6 RID: 230
public readonly struct PlayerLineupServerDataReceived : IEquatable<PlayerLineupServerDataReceived>
{
	// Token: 0x060007CA RID: 1994 RVA: 0x0001248A File Offset: 0x0001068A
	public PlayerLineupServerDataReceived(PlayerLineupServerDataMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x060007CB RID: 1995 RVA: 0x00012493 File Offset: 0x00010693
	// (set) Token: 0x060007CC RID: 1996 RVA: 0x0001248A File Offset: 0x0001068A
	public PlayerLineupServerDataMessage Message { get; set; }

	// Token: 0x060007CD RID: 1997 RVA: 0x0001249C File Offset: 0x0001069C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerLineupServerDataReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x000124E8 File Offset: 0x000106E8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x00012504 File Offset: 0x00010704
	[CompilerGenerated]
	public static bool operator !=(PlayerLineupServerDataReceived left, PlayerLineupServerDataReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x00012510 File Offset: 0x00010710
	[CompilerGenerated]
	public static bool operator ==(PlayerLineupServerDataReceived left, PlayerLineupServerDataReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x0001251A File Offset: 0x0001071A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerLineupServerDataMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x0001252C File Offset: 0x0001072C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerLineupServerDataReceived && this.Equals((PlayerLineupServerDataReceived)obj);
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x00012544 File Offset: 0x00010744
	[CompilerGenerated]
	public bool Equals(PlayerLineupServerDataReceived other)
	{
		return EqualityComparer<PlayerLineupServerDataMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x0001255C File Offset: 0x0001075C
	[CompilerGenerated]
	public void Deconstruct(out PlayerLineupServerDataMessage Message)
	{
		Message = this.Message;
	}
}
