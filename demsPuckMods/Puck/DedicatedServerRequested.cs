using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000D6 RID: 214
public readonly struct DedicatedServerRequested : IEquatable<DedicatedServerRequested>
{
	// Token: 0x06000712 RID: 1810 RVA: 0x00010378 File Offset: 0x0000E578
	public DedicatedServerRequested(string Name, int MaxPlayers, string Password, string ProbeId)
	{
		this.Name = Name;
		this.MaxPlayers = MaxPlayers;
		this.Password = Password;
		this.ProbeId = ProbeId;
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06000713 RID: 1811 RVA: 0x00010397 File Offset: 0x0000E597
	// (set) Token: 0x06000714 RID: 1812 RVA: 0x0001039F File Offset: 0x0000E59F
	public string Name { get; set; }

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06000715 RID: 1813 RVA: 0x000103A8 File Offset: 0x0000E5A8
	// (set) Token: 0x06000716 RID: 1814 RVA: 0x000103B0 File Offset: 0x0000E5B0
	public int MaxPlayers { get; set; }

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x06000717 RID: 1815 RVA: 0x000103B9 File Offset: 0x0000E5B9
	// (set) Token: 0x06000718 RID: 1816 RVA: 0x000103C1 File Offset: 0x0000E5C1
	public string Password { get; set; }

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06000719 RID: 1817 RVA: 0x000103CA File Offset: 0x0000E5CA
	// (set) Token: 0x0600071A RID: 1818 RVA: 0x000103D2 File Offset: 0x0000E5D2
	public string ProbeId { get; set; }

	// Token: 0x0600071B RID: 1819 RVA: 0x000103DC File Offset: 0x0000E5DC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DedicatedServerRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x00010428 File Offset: 0x0000E628
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Name = ");
		builder.Append(this.Name);
		builder.Append(", MaxPlayers = ");
		builder.Append(this.MaxPlayers.ToString());
		builder.Append(", Password = ");
		builder.Append(this.Password);
		builder.Append(", ProbeId = ");
		builder.Append(this.ProbeId);
		return true;
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x000104A8 File Offset: 0x0000E6A8
	[CompilerGenerated]
	public static bool operator !=(DedicatedServerRequested left, DedicatedServerRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x000104B4 File Offset: 0x0000E6B4
	[CompilerGenerated]
	public static bool operator ==(DedicatedServerRequested left, DedicatedServerRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x000104C0 File Offset: 0x0000E6C0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<string>.Default.GetHashCode(this.<Name>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<MaxPlayers>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Password>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<ProbeId>k__BackingField);
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x00010522 File Offset: 0x0000E722
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is DedicatedServerRequested && this.Equals((DedicatedServerRequested)obj);
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x0001053C File Offset: 0x0000E73C
	[CompilerGenerated]
	public bool Equals(DedicatedServerRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Name>k__BackingField, other.<Name>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<MaxPlayers>k__BackingField, other.<MaxPlayers>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Password>k__BackingField, other.<Password>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<ProbeId>k__BackingField, other.<ProbeId>k__BackingField);
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x000105A9 File Offset: 0x0000E7A9
	[CompilerGenerated]
	public void Deconstruct(out string Name, out int MaxPlayers, out string Password, out string ProbeId)
	{
		Name = this.Name;
		MaxPlayers = this.MaxPlayers;
		Password = this.Password;
		ProbeId = this.ProbeId;
	}
}
