using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

// Token: 0x020004EE RID: 1262
public readonly struct CachedWebApiTicket : IEquatable<CachedWebApiTicket>
{
	// Token: 0x06002E0F RID: 11791 RVA: 0x000776B6 File Offset: 0x000758B6
	public CachedWebApiTicket(string SteamId, string Ticket, double IssuedAtTimestamp)
	{
		this.SteamId = SteamId;
		this.Ticket = Ticket;
		this.IssuedAtTimestamp = IssuedAtTimestamp;
	}

	// Token: 0x170006F8 RID: 1784
	// (get) Token: 0x06002E10 RID: 11792 RVA: 0x000776CD File Offset: 0x000758CD
	// (set) Token: 0x06002E11 RID: 11793 RVA: 0x000776D5 File Offset: 0x000758D5
	public string SteamId { get; set; }

	// Token: 0x170006F9 RID: 1785
	// (get) Token: 0x06002E12 RID: 11794 RVA: 0x000776DE File Offset: 0x000758DE
	// (set) Token: 0x06002E13 RID: 11795 RVA: 0x000776E6 File Offset: 0x000758E6
	public string Ticket { get; set; }

	// Token: 0x170006FA RID: 1786
	// (get) Token: 0x06002E14 RID: 11796 RVA: 0x000776EF File Offset: 0x000758EF
	// (set) Token: 0x06002E15 RID: 11797 RVA: 0x000776F7 File Offset: 0x000758F7
	public double IssuedAtTimestamp { get; set; }

	// Token: 0x170006FB RID: 1787
	// (get) Token: 0x06002E16 RID: 11798 RVA: 0x00077700 File Offset: 0x00075900
	[JsonIgnore]
	public TimeSpan Age
	{
		get
		{
			return TimeSpan.FromMilliseconds(TimeUtils.GetTimestamp() - this.IssuedAtTimestamp);
		}
	}

	// Token: 0x06002E17 RID: 11799 RVA: 0x00077714 File Offset: 0x00075914
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CachedWebApiTicket");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002E18 RID: 11800 RVA: 0x00077760 File Offset: 0x00075960
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SteamId = ");
		builder.Append(this.SteamId);
		builder.Append(", Ticket = ");
		builder.Append(this.Ticket);
		builder.Append(", IssuedAtTimestamp = ");
		builder.Append(this.IssuedAtTimestamp.ToString());
		builder.Append(", Age = ");
		builder.Append(this.Age.ToString());
		return true;
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x000777EE File Offset: 0x000759EE
	[CompilerGenerated]
	public static bool operator !=(CachedWebApiTicket left, CachedWebApiTicket right)
	{
		return !(left == right);
	}

	// Token: 0x06002E1A RID: 11802 RVA: 0x000777FA File Offset: 0x000759FA
	[CompilerGenerated]
	public static bool operator ==(CachedWebApiTicket left, CachedWebApiTicket right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002E1B RID: 11803 RVA: 0x00077804 File Offset: 0x00075A04
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(this.<SteamId>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Ticket>k__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.<IssuedAtTimestamp>k__BackingField);
	}

	// Token: 0x06002E1C RID: 11804 RVA: 0x00077844 File Offset: 0x00075A44
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is CachedWebApiTicket && this.Equals((CachedWebApiTicket)obj);
	}

	// Token: 0x06002E1D RID: 11805 RVA: 0x0007785C File Offset: 0x00075A5C
	[CompilerGenerated]
	public bool Equals(CachedWebApiTicket other)
	{
		return EqualityComparer<string>.Default.Equals(this.<SteamId>k__BackingField, other.<SteamId>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Ticket>k__BackingField, other.<Ticket>k__BackingField) && EqualityComparer<double>.Default.Equals(this.<IssuedAtTimestamp>k__BackingField, other.<IssuedAtTimestamp>k__BackingField);
	}

	// Token: 0x06002E1E RID: 11806 RVA: 0x000778B1 File Offset: 0x00075AB1
	[CompilerGenerated]
	public void Deconstruct(out string SteamId, out string Ticket, out double IssuedAtTimestamp)
	{
		SteamId = this.SteamId;
		Ticket = this.Ticket;
		IssuedAtTimestamp = this.IssuedAtTimestamp;
	}
}
