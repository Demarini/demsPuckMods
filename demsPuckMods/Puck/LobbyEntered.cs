using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C6 RID: 1222
public readonly struct LobbyEntered : IEquatable<LobbyEntered>
{
	// Token: 0x06002C9A RID: 11418 RVA: 0x000744CE File Offset: 0x000726CE
	public LobbyEntered(string LobbyId, string OwnerSteamId, string[] MemberSteamIds)
	{
		this.LobbyId = LobbyId;
		this.OwnerSteamId = OwnerSteamId;
		this.MemberSteamIds = MemberSteamIds;
	}

	// Token: 0x170006CF RID: 1743
	// (get) Token: 0x06002C9B RID: 11419 RVA: 0x000744E5 File Offset: 0x000726E5
	// (set) Token: 0x06002C9C RID: 11420 RVA: 0x000744ED File Offset: 0x000726ED
	public string LobbyId { get; set; }

	// Token: 0x170006D0 RID: 1744
	// (get) Token: 0x06002C9D RID: 11421 RVA: 0x000744F6 File Offset: 0x000726F6
	// (set) Token: 0x06002C9E RID: 11422 RVA: 0x000744FE File Offset: 0x000726FE
	public string OwnerSteamId { get; set; }

	// Token: 0x170006D1 RID: 1745
	// (get) Token: 0x06002C9F RID: 11423 RVA: 0x00074507 File Offset: 0x00072707
	// (set) Token: 0x06002CA0 RID: 11424 RVA: 0x0007450F File Offset: 0x0007270F
	public string[] MemberSteamIds { get; set; }

	// Token: 0x06002CA1 RID: 11425 RVA: 0x00074518 File Offset: 0x00072718
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LobbyEntered");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002CA2 RID: 11426 RVA: 0x00074564 File Offset: 0x00072764
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("LobbyId = ");
		builder.Append(this.LobbyId);
		builder.Append(", OwnerSteamId = ");
		builder.Append(this.OwnerSteamId);
		builder.Append(", MemberSteamIds = ");
		builder.Append(this.MemberSteamIds);
		return true;
	}

	// Token: 0x06002CA3 RID: 11427 RVA: 0x000745BD File Offset: 0x000727BD
	[CompilerGenerated]
	public static bool operator !=(LobbyEntered left, LobbyEntered right)
	{
		return !(left == right);
	}

	// Token: 0x06002CA4 RID: 11428 RVA: 0x000745C9 File Offset: 0x000727C9
	[CompilerGenerated]
	public static bool operator ==(LobbyEntered left, LobbyEntered right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002CA5 RID: 11429 RVA: 0x000745D3 File Offset: 0x000727D3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(this.<LobbyId>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<OwnerSteamId>k__BackingField)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(this.<MemberSteamIds>k__BackingField);
	}

	// Token: 0x06002CA6 RID: 11430 RVA: 0x00074613 File Offset: 0x00072813
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LobbyEntered && this.Equals((LobbyEntered)obj);
	}

	// Token: 0x06002CA7 RID: 11431 RVA: 0x0007462C File Offset: 0x0007282C
	[CompilerGenerated]
	public bool Equals(LobbyEntered other)
	{
		return EqualityComparer<string>.Default.Equals(this.<LobbyId>k__BackingField, other.<LobbyId>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<OwnerSteamId>k__BackingField, other.<OwnerSteamId>k__BackingField) && EqualityComparer<string[]>.Default.Equals(this.<MemberSteamIds>k__BackingField, other.<MemberSteamIds>k__BackingField);
	}

	// Token: 0x06002CA8 RID: 11432 RVA: 0x00074681 File Offset: 0x00072881
	[CompilerGenerated]
	public void Deconstruct(out string LobbyId, out string OwnerSteamId, out string[] MemberSteamIds)
	{
		LobbyId = this.LobbyId;
		OwnerSteamId = this.OwnerSteamId;
		MemberSteamIds = this.MemberSteamIds;
	}
}
