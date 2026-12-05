using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004D6 RID: 1238
public readonly struct FriendInviteCooldownChanged : IEquatable<FriendInviteCooldownChanged>
{
	// Token: 0x06002D06 RID: 11526 RVA: 0x000750A2 File Offset: 0x000732A2
	public FriendInviteCooldownChanged(string SteamId, bool OldIsCoolingDown, bool NewIsCoolingDown)
	{
		this.SteamId = SteamId;
		this.OldIsCoolingDown = OldIsCoolingDown;
		this.NewIsCoolingDown = NewIsCoolingDown;
	}

	// Token: 0x170006E1 RID: 1761
	// (get) Token: 0x06002D07 RID: 11527 RVA: 0x000750B9 File Offset: 0x000732B9
	// (set) Token: 0x06002D08 RID: 11528 RVA: 0x000750C1 File Offset: 0x000732C1
	public string SteamId { get; set; }

	// Token: 0x170006E2 RID: 1762
	// (get) Token: 0x06002D09 RID: 11529 RVA: 0x000750CA File Offset: 0x000732CA
	// (set) Token: 0x06002D0A RID: 11530 RVA: 0x000750D2 File Offset: 0x000732D2
	public bool OldIsCoolingDown { get; set; }

	// Token: 0x170006E3 RID: 1763
	// (get) Token: 0x06002D0B RID: 11531 RVA: 0x000750DB File Offset: 0x000732DB
	// (set) Token: 0x06002D0C RID: 11532 RVA: 0x000750E3 File Offset: 0x000732E3
	public bool NewIsCoolingDown { get; set; }

	// Token: 0x06002D0D RID: 11533 RVA: 0x000750EC File Offset: 0x000732EC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FriendInviteCooldownChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D0E RID: 11534 RVA: 0x00075138 File Offset: 0x00073338
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SteamId = ");
		builder.Append(this.SteamId);
		builder.Append(", OldIsCoolingDown = ");
		builder.Append(this.OldIsCoolingDown.ToString());
		builder.Append(", NewIsCoolingDown = ");
		builder.Append(this.NewIsCoolingDown.ToString());
		return true;
	}

	// Token: 0x06002D0F RID: 11535 RVA: 0x000751AD File Offset: 0x000733AD
	[CompilerGenerated]
	public static bool operator !=(FriendInviteCooldownChanged left, FriendInviteCooldownChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002D10 RID: 11536 RVA: 0x000751B9 File Offset: 0x000733B9
	[CompilerGenerated]
	public static bool operator ==(FriendInviteCooldownChanged left, FriendInviteCooldownChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D11 RID: 11537 RVA: 0x000751C3 File Offset: 0x000733C3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(this.<SteamId>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsCoolingDown>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsCoolingDown>k__BackingField);
	}

	// Token: 0x06002D12 RID: 11538 RVA: 0x00075203 File Offset: 0x00073403
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is FriendInviteCooldownChanged && this.Equals((FriendInviteCooldownChanged)obj);
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x0007521C File Offset: 0x0007341C
	[CompilerGenerated]
	public bool Equals(FriendInviteCooldownChanged other)
	{
		return EqualityComparer<string>.Default.Equals(this.<SteamId>k__BackingField, other.<SteamId>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsCoolingDown>k__BackingField, other.<OldIsCoolingDown>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsCoolingDown>k__BackingField, other.<NewIsCoolingDown>k__BackingField);
	}

	// Token: 0x06002D14 RID: 11540 RVA: 0x00075271 File Offset: 0x00073471
	[CompilerGenerated]
	public void Deconstruct(out string SteamId, out bool OldIsCoolingDown, out bool NewIsCoolingDown)
	{
		SteamId = this.SteamId;
		OldIsCoolingDown = this.OldIsCoolingDown;
		NewIsCoolingDown = this.NewIsCoolingDown;
	}
}
