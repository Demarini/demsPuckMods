using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000E7 RID: 231
public readonly struct PlayerOwnedServersDataReceived : IEquatable<PlayerOwnedServersDataReceived>
{
	// Token: 0x060007D5 RID: 2005 RVA: 0x00012566 File Offset: 0x00010766
	public PlayerOwnedServersDataReceived(PlayerOwnedServersDataMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0001256F File Offset: 0x0001076F
	// (set) Token: 0x060007D7 RID: 2007 RVA: 0x00012566 File Offset: 0x00010766
	public PlayerOwnedServersDataMessage Message { get; set; }

	// Token: 0x060007D8 RID: 2008 RVA: 0x00012578 File Offset: 0x00010778
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerOwnedServersDataReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x000125C4 File Offset: 0x000107C4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x000125E0 File Offset: 0x000107E0
	[CompilerGenerated]
	public static bool operator !=(PlayerOwnedServersDataReceived left, PlayerOwnedServersDataReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x000125EC File Offset: 0x000107EC
	[CompilerGenerated]
	public static bool operator ==(PlayerOwnedServersDataReceived left, PlayerOwnedServersDataReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x000125F6 File Offset: 0x000107F6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerOwnedServersDataMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00012608 File Offset: 0x00010808
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerOwnedServersDataReceived && this.Equals((PlayerOwnedServersDataReceived)obj);
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x00012620 File Offset: 0x00010820
	[CompilerGenerated]
	public bool Equals(PlayerOwnedServersDataReceived other)
	{
		return EqualityComparer<PlayerOwnedServersDataMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00012638 File Offset: 0x00010838
	[CompilerGenerated]
	public void Deconstruct(out PlayerOwnedServersDataMessage Message)
	{
		Message = this.Message;
	}
}
