using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004DC RID: 1244
public readonly struct LobbyChatUpdate : IEquatable<LobbyChatUpdate>
{
	// Token: 0x06002D36 RID: 11574 RVA: 0x0007551E File Offset: 0x0007371E
	public LobbyChatUpdate(string LobbyId, string OwnerSteamId, string[] MemberSteamIds)
	{
		this.LobbyId = LobbyId;
		this.OwnerSteamId = OwnerSteamId;
		this.MemberSteamIds = MemberSteamIds;
	}

	// Token: 0x170006E7 RID: 1767
	// (get) Token: 0x06002D37 RID: 11575 RVA: 0x00075535 File Offset: 0x00073735
	// (set) Token: 0x06002D38 RID: 11576 RVA: 0x0007553D File Offset: 0x0007373D
	public string LobbyId { get; set; }

	// Token: 0x170006E8 RID: 1768
	// (get) Token: 0x06002D39 RID: 11577 RVA: 0x00075546 File Offset: 0x00073746
	// (set) Token: 0x06002D3A RID: 11578 RVA: 0x0007554E File Offset: 0x0007374E
	public string OwnerSteamId { get; set; }

	// Token: 0x170006E9 RID: 1769
	// (get) Token: 0x06002D3B RID: 11579 RVA: 0x00075557 File Offset: 0x00073757
	// (set) Token: 0x06002D3C RID: 11580 RVA: 0x0007555F File Offset: 0x0007375F
	public string[] MemberSteamIds { get; set; }

	// Token: 0x06002D3D RID: 11581 RVA: 0x00075568 File Offset: 0x00073768
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LobbyChatUpdate");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D3E RID: 11582 RVA: 0x000755B4 File Offset: 0x000737B4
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

	// Token: 0x06002D3F RID: 11583 RVA: 0x0007560D File Offset: 0x0007380D
	[CompilerGenerated]
	public static bool operator !=(LobbyChatUpdate left, LobbyChatUpdate right)
	{
		return !(left == right);
	}

	// Token: 0x06002D40 RID: 11584 RVA: 0x00075619 File Offset: 0x00073819
	[CompilerGenerated]
	public static bool operator ==(LobbyChatUpdate left, LobbyChatUpdate right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D41 RID: 11585 RVA: 0x00075623 File Offset: 0x00073823
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(this.<LobbyId>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<OwnerSteamId>k__BackingField)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(this.<MemberSteamIds>k__BackingField);
	}

	// Token: 0x06002D42 RID: 11586 RVA: 0x00075663 File Offset: 0x00073863
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LobbyChatUpdate && this.Equals((LobbyChatUpdate)obj);
	}

	// Token: 0x06002D43 RID: 11587 RVA: 0x0007567C File Offset: 0x0007387C
	[CompilerGenerated]
	public bool Equals(LobbyChatUpdate other)
	{
		return EqualityComparer<string>.Default.Equals(this.<LobbyId>k__BackingField, other.<LobbyId>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<OwnerSteamId>k__BackingField, other.<OwnerSteamId>k__BackingField) && EqualityComparer<string[]>.Default.Equals(this.<MemberSteamIds>k__BackingField, other.<MemberSteamIds>k__BackingField);
	}

	// Token: 0x06002D44 RID: 11588 RVA: 0x000756D1 File Offset: 0x000738D1
	[CompilerGenerated]
	public void Deconstruct(out string LobbyId, out string OwnerSteamId, out string[] MemberSteamIds)
	{
		LobbyId = this.LobbyId;
		OwnerSteamId = this.OwnerSteamId;
		MemberSteamIds = this.MemberSteamIds;
	}
}
