using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000CA RID: 202
public readonly struct PlayerPartyDataChanged : IEquatable<PlayerPartyDataChanged>
{
	// Token: 0x060006AE RID: 1710 RVA: 0x0000F96D File Offset: 0x0000DB6D
	public PlayerPartyDataChanged(PlayerPartyData OldPlayerPartyData, PlayerPartyData NewPlayerPartyData)
	{
		this.OldPlayerPartyData = OldPlayerPartyData;
		this.NewPlayerPartyData = NewPlayerPartyData;
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x060006AF RID: 1711 RVA: 0x0000F97D File Offset: 0x0000DB7D
	// (set) Token: 0x060006B0 RID: 1712 RVA: 0x0000F985 File Offset: 0x0000DB85
	public PlayerPartyData OldPlayerPartyData { get; set; }

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0000F98E File Offset: 0x0000DB8E
	// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0000F996 File Offset: 0x0000DB96
	public PlayerPartyData NewPlayerPartyData { get; set; }

	// Token: 0x060006B3 RID: 1715 RVA: 0x0000F9A0 File Offset: 0x0000DBA0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPartyDataChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x0000F9EC File Offset: 0x0000DBEC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPlayerPartyData = ");
		builder.Append(this.OldPlayerPartyData);
		builder.Append(", NewPlayerPartyData = ");
		builder.Append(this.NewPlayerPartyData);
		return true;
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x0000FA21 File Offset: 0x0000DC21
	[CompilerGenerated]
	public static bool operator !=(PlayerPartyDataChanged left, PlayerPartyDataChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x0000FA2D File Offset: 0x0000DC2D
	[CompilerGenerated]
	public static bool operator ==(PlayerPartyDataChanged left, PlayerPartyDataChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x0000FA37 File Offset: 0x0000DC37
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerPartyData>.Default.GetHashCode(this.<OldPlayerPartyData>k__BackingField) * -1521134295 + EqualityComparer<PlayerPartyData>.Default.GetHashCode(this.<NewPlayerPartyData>k__BackingField);
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x0000FA60 File Offset: 0x0000DC60
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPartyDataChanged && this.Equals((PlayerPartyDataChanged)obj);
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x0000FA78 File Offset: 0x0000DC78
	[CompilerGenerated]
	public bool Equals(PlayerPartyDataChanged other)
	{
		return EqualityComparer<PlayerPartyData>.Default.Equals(this.<OldPlayerPartyData>k__BackingField, other.<OldPlayerPartyData>k__BackingField) && EqualityComparer<PlayerPartyData>.Default.Equals(this.<NewPlayerPartyData>k__BackingField, other.<NewPlayerPartyData>k__BackingField);
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0000FAAA File Offset: 0x0000DCAA
	[CompilerGenerated]
	public void Deconstruct(out PlayerPartyData OldPlayerPartyData, out PlayerPartyData NewPlayerPartyData)
	{
		OldPlayerPartyData = this.OldPlayerPartyData;
		NewPlayerPartyData = this.NewPlayerPartyData;
	}
}
