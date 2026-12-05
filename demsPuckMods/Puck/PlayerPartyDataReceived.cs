using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000E4 RID: 228
public readonly struct PlayerPartyDataReceived : IEquatable<PlayerPartyDataReceived>
{
	// Token: 0x060007B4 RID: 1972 RVA: 0x000122D2 File Offset: 0x000104D2
	public PlayerPartyDataReceived(PlayerPartyDataMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x060007B5 RID: 1973 RVA: 0x000122DB File Offset: 0x000104DB
	// (set) Token: 0x060007B6 RID: 1974 RVA: 0x000122D2 File Offset: 0x000104D2
	public PlayerPartyDataMessage Message { get; set; }

	// Token: 0x060007B7 RID: 1975 RVA: 0x000122E4 File Offset: 0x000104E4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPartyDataReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x00012330 File Offset: 0x00010530
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x0001234C File Offset: 0x0001054C
	[CompilerGenerated]
	public static bool operator !=(PlayerPartyDataReceived left, PlayerPartyDataReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x00012358 File Offset: 0x00010558
	[CompilerGenerated]
	public static bool operator ==(PlayerPartyDataReceived left, PlayerPartyDataReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x00012362 File Offset: 0x00010562
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerPartyDataMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x00012374 File Offset: 0x00010574
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPartyDataReceived && this.Equals((PlayerPartyDataReceived)obj);
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x0001238C File Offset: 0x0001058C
	[CompilerGenerated]
	public bool Equals(PlayerPartyDataReceived other)
	{
		return EqualityComparer<PlayerPartyDataMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x000123A4 File Offset: 0x000105A4
	[CompilerGenerated]
	public void Deconstruct(out PlayerPartyDataMessage Message)
	{
		Message = this.Message;
	}
}
