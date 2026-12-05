using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004DE RID: 1246
public readonly struct SteamWorkshopItemSubscribed : IEquatable<SteamWorkshopItemSubscribed>
{
	// Token: 0x06002D50 RID: 11600 RVA: 0x000757C6 File Offset: 0x000739C6
	public SteamWorkshopItemSubscribed(string ItemId)
	{
		this.ItemId = ItemId;
	}

	// Token: 0x170006EB RID: 1771
	// (get) Token: 0x06002D51 RID: 11601 RVA: 0x000757CF File Offset: 0x000739CF
	// (set) Token: 0x06002D52 RID: 11602 RVA: 0x000757C6 File Offset: 0x000739C6
	public string ItemId { get; set; }

	// Token: 0x06002D53 RID: 11603 RVA: 0x000757D8 File Offset: 0x000739D8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SteamWorkshopItemSubscribed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D54 RID: 11604 RVA: 0x00075824 File Offset: 0x00073A24
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ItemId = ");
		builder.Append(this.ItemId);
		return true;
	}

	// Token: 0x06002D55 RID: 11605 RVA: 0x00075840 File Offset: 0x00073A40
	[CompilerGenerated]
	public static bool operator !=(SteamWorkshopItemSubscribed left, SteamWorkshopItemSubscribed right)
	{
		return !(left == right);
	}

	// Token: 0x06002D56 RID: 11606 RVA: 0x0007584C File Offset: 0x00073A4C
	[CompilerGenerated]
	public static bool operator ==(SteamWorkshopItemSubscribed left, SteamWorkshopItemSubscribed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D57 RID: 11607 RVA: 0x00075856 File Offset: 0x00073A56
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ItemId>k__BackingField);
	}

	// Token: 0x06002D58 RID: 11608 RVA: 0x00075868 File Offset: 0x00073A68
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SteamWorkshopItemSubscribed && this.Equals((SteamWorkshopItemSubscribed)obj);
	}

	// Token: 0x06002D59 RID: 11609 RVA: 0x00075880 File Offset: 0x00073A80
	[CompilerGenerated]
	public bool Equals(SteamWorkshopItemSubscribed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ItemId>k__BackingField, other.<ItemId>k__BackingField);
	}

	// Token: 0x06002D5A RID: 11610 RVA: 0x00075898 File Offset: 0x00073A98
	[CompilerGenerated]
	public void Deconstruct(out string ItemId)
	{
		ItemId = this.ItemId;
	}
}
