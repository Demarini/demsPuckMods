using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004DF RID: 1247
public readonly struct SteamWorkshopItemUnsubscribed : IEquatable<SteamWorkshopItemUnsubscribed>
{
	// Token: 0x06002D5B RID: 11611 RVA: 0x000758A2 File Offset: 0x00073AA2
	public SteamWorkshopItemUnsubscribed(string ItemId)
	{
		this.ItemId = ItemId;
	}

	// Token: 0x170006EC RID: 1772
	// (get) Token: 0x06002D5C RID: 11612 RVA: 0x000758AB File Offset: 0x00073AAB
	// (set) Token: 0x06002D5D RID: 11613 RVA: 0x000758A2 File Offset: 0x00073AA2
	public string ItemId { get; set; }

	// Token: 0x06002D5E RID: 11614 RVA: 0x000758B4 File Offset: 0x00073AB4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SteamWorkshopItemUnsubscribed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D5F RID: 11615 RVA: 0x00075900 File Offset: 0x00073B00
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ItemId = ");
		builder.Append(this.ItemId);
		return true;
	}

	// Token: 0x06002D60 RID: 11616 RVA: 0x0007591C File Offset: 0x00073B1C
	[CompilerGenerated]
	public static bool operator !=(SteamWorkshopItemUnsubscribed left, SteamWorkshopItemUnsubscribed right)
	{
		return !(left == right);
	}

	// Token: 0x06002D61 RID: 11617 RVA: 0x00075928 File Offset: 0x00073B28
	[CompilerGenerated]
	public static bool operator ==(SteamWorkshopItemUnsubscribed left, SteamWorkshopItemUnsubscribed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D62 RID: 11618 RVA: 0x00075932 File Offset: 0x00073B32
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ItemId>k__BackingField);
	}

	// Token: 0x06002D63 RID: 11619 RVA: 0x00075944 File Offset: 0x00073B44
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SteamWorkshopItemUnsubscribed && this.Equals((SteamWorkshopItemUnsubscribed)obj);
	}

	// Token: 0x06002D64 RID: 11620 RVA: 0x0007595C File Offset: 0x00073B5C
	[CompilerGenerated]
	public bool Equals(SteamWorkshopItemUnsubscribed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ItemId>k__BackingField, other.<ItemId>k__BackingField);
	}

	// Token: 0x06002D65 RID: 11621 RVA: 0x00075974 File Offset: 0x00073B74
	[CompilerGenerated]
	public void Deconstruct(out string ItemId)
	{
		ItemId = this.ItemId;
	}
}
