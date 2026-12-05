using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C8 RID: 1224
public readonly struct PersonaStateChange : IEquatable<PersonaStateChange>
{
	// Token: 0x06002CB6 RID: 11446 RVA: 0x00074813 File Offset: 0x00072A13
	public PersonaStateChange(string SteamId)
	{
		this.SteamId = SteamId;
	}

	// Token: 0x170006D4 RID: 1748
	// (get) Token: 0x06002CB7 RID: 11447 RVA: 0x0007481C File Offset: 0x00072A1C
	// (set) Token: 0x06002CB8 RID: 11448 RVA: 0x00074813 File Offset: 0x00072A13
	public string SteamId { get; set; }

	// Token: 0x06002CB9 RID: 11449 RVA: 0x00074824 File Offset: 0x00072A24
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PersonaStateChange");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002CBA RID: 11450 RVA: 0x00074870 File Offset: 0x00072A70
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SteamId = ");
		builder.Append(this.SteamId);
		return true;
	}

	// Token: 0x06002CBB RID: 11451 RVA: 0x0007488C File Offset: 0x00072A8C
	[CompilerGenerated]
	public static bool operator !=(PersonaStateChange left, PersonaStateChange right)
	{
		return !(left == right);
	}

	// Token: 0x06002CBC RID: 11452 RVA: 0x00074898 File Offset: 0x00072A98
	[CompilerGenerated]
	public static bool operator ==(PersonaStateChange left, PersonaStateChange right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002CBD RID: 11453 RVA: 0x000748A2 File Offset: 0x00072AA2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<SteamId>k__BackingField);
	}

	// Token: 0x06002CBE RID: 11454 RVA: 0x000748B4 File Offset: 0x00072AB4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PersonaStateChange && this.Equals((PersonaStateChange)obj);
	}

	// Token: 0x06002CBF RID: 11455 RVA: 0x000748CC File Offset: 0x00072ACC
	[CompilerGenerated]
	public bool Equals(PersonaStateChange other)
	{
		return EqualityComparer<string>.Default.Equals(this.<SteamId>k__BackingField, other.<SteamId>k__BackingField);
	}

	// Token: 0x06002CC0 RID: 11456 RVA: 0x000748E4 File Offset: 0x00072AE4
	[CompilerGenerated]
	public void Deconstruct(out string SteamId)
	{
		SteamId = this.SteamId;
	}
}
