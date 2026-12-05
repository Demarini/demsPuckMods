using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000433 RID: 1075
public readonly struct SelfHostedServerRequested : IEquatable<SelfHostedServerRequested>
{
	// Token: 0x0600250D RID: 9485 RVA: 0x00065BEF File Offset: 0x00063DEF
	public SelfHostedServerRequested(int Port, string Name, int MaxPlayers, string Password, bool UseVoip)
	{
		this.Port = Port;
		this.Name = Name;
		this.MaxPlayers = MaxPlayers;
		this.Password = Password;
		this.UseVoip = UseVoip;
	}

	// Token: 0x170005C3 RID: 1475
	// (get) Token: 0x0600250E RID: 9486 RVA: 0x00065C16 File Offset: 0x00063E16
	// (set) Token: 0x0600250F RID: 9487 RVA: 0x00065C1E File Offset: 0x00063E1E
	public int Port { get; set; }

	// Token: 0x170005C4 RID: 1476
	// (get) Token: 0x06002510 RID: 9488 RVA: 0x00065C27 File Offset: 0x00063E27
	// (set) Token: 0x06002511 RID: 9489 RVA: 0x00065C2F File Offset: 0x00063E2F
	public string Name { get; set; }

	// Token: 0x170005C5 RID: 1477
	// (get) Token: 0x06002512 RID: 9490 RVA: 0x00065C38 File Offset: 0x00063E38
	// (set) Token: 0x06002513 RID: 9491 RVA: 0x00065C40 File Offset: 0x00063E40
	public int MaxPlayers { get; set; }

	// Token: 0x170005C6 RID: 1478
	// (get) Token: 0x06002514 RID: 9492 RVA: 0x00065C49 File Offset: 0x00063E49
	// (set) Token: 0x06002515 RID: 9493 RVA: 0x00065C51 File Offset: 0x00063E51
	public string Password { get; set; }

	// Token: 0x170005C7 RID: 1479
	// (get) Token: 0x06002516 RID: 9494 RVA: 0x00065C5A File Offset: 0x00063E5A
	// (set) Token: 0x06002517 RID: 9495 RVA: 0x00065C62 File Offset: 0x00063E62
	public bool UseVoip { get; set; }

	// Token: 0x06002518 RID: 9496 RVA: 0x00065C6C File Offset: 0x00063E6C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SelfHostedServerRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002519 RID: 9497 RVA: 0x00065CB8 File Offset: 0x00063EB8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Port = ");
		builder.Append(this.Port.ToString());
		builder.Append(", Name = ");
		builder.Append(this.Name);
		builder.Append(", MaxPlayers = ");
		builder.Append(this.MaxPlayers.ToString());
		builder.Append(", Password = ");
		builder.Append(this.Password);
		builder.Append(", UseVoip = ");
		builder.Append(this.UseVoip.ToString());
		return true;
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x00065D6D File Offset: 0x00063F6D
	[CompilerGenerated]
	public static bool operator !=(SelfHostedServerRequested left, SelfHostedServerRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600251B RID: 9499 RVA: 0x00065D79 File Offset: 0x00063F79
	[CompilerGenerated]
	public static bool operator ==(SelfHostedServerRequested left, SelfHostedServerRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600251C RID: 9500 RVA: 0x00065D84 File Offset: 0x00063F84
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<int>.Default.GetHashCode(this.<Port>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Name>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<MaxPlayers>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Password>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<UseVoip>k__BackingField);
	}

	// Token: 0x0600251D RID: 9501 RVA: 0x00065DFD File Offset: 0x00063FFD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SelfHostedServerRequested && this.Equals((SelfHostedServerRequested)obj);
	}

	// Token: 0x0600251E RID: 9502 RVA: 0x00065E18 File Offset: 0x00064018
	[CompilerGenerated]
	public bool Equals(SelfHostedServerRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Port>k__BackingField, other.<Port>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Name>k__BackingField, other.<Name>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<MaxPlayers>k__BackingField, other.<MaxPlayers>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Password>k__BackingField, other.<Password>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<UseVoip>k__BackingField, other.<UseVoip>k__BackingField);
	}

	// Token: 0x0600251F RID: 9503 RVA: 0x00065E9D File Offset: 0x0006409D
	[CompilerGenerated]
	public void Deconstruct(out int Port, out string Name, out int MaxPlayers, out string Password, out bool UseVoip)
	{
		Port = this.Port;
		Name = this.Name;
		MaxPlayers = this.MaxPlayers;
		Password = this.Password;
		UseVoip = this.UseVoip;
	}
}
