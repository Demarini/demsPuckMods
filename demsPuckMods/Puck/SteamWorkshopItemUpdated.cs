using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004E0 RID: 1248
public readonly struct SteamWorkshopItemUpdated : IEquatable<SteamWorkshopItemUpdated>
{
	// Token: 0x06002D66 RID: 11622 RVA: 0x0007597E File Offset: 0x00073B7E
	public SteamWorkshopItemUpdated(SteamWorkshopItem Item)
	{
		this.Item = Item;
	}

	// Token: 0x170006ED RID: 1773
	// (get) Token: 0x06002D67 RID: 11623 RVA: 0x00075987 File Offset: 0x00073B87
	// (set) Token: 0x06002D68 RID: 11624 RVA: 0x0007597E File Offset: 0x00073B7E
	public SteamWorkshopItem Item { get; set; }

	// Token: 0x06002D69 RID: 11625 RVA: 0x00075990 File Offset: 0x00073B90
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SteamWorkshopItemUpdated");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D6A RID: 11626 RVA: 0x000759DC File Offset: 0x00073BDC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Item = ");
		builder.Append(this.Item);
		return true;
	}

	// Token: 0x06002D6B RID: 11627 RVA: 0x000759F8 File Offset: 0x00073BF8
	[CompilerGenerated]
	public static bool operator !=(SteamWorkshopItemUpdated left, SteamWorkshopItemUpdated right)
	{
		return !(left == right);
	}

	// Token: 0x06002D6C RID: 11628 RVA: 0x00075A04 File Offset: 0x00073C04
	[CompilerGenerated]
	public static bool operator ==(SteamWorkshopItemUpdated left, SteamWorkshopItemUpdated right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D6D RID: 11629 RVA: 0x00075A0E File Offset: 0x00073C0E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<SteamWorkshopItem>.Default.GetHashCode(this.<Item>k__BackingField);
	}

	// Token: 0x06002D6E RID: 11630 RVA: 0x00075A20 File Offset: 0x00073C20
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SteamWorkshopItemUpdated && this.Equals((SteamWorkshopItemUpdated)obj);
	}

	// Token: 0x06002D6F RID: 11631 RVA: 0x00075A38 File Offset: 0x00073C38
	[CompilerGenerated]
	public bool Equals(SteamWorkshopItemUpdated other)
	{
		return EqualityComparer<SteamWorkshopItem>.Default.Equals(this.<Item>k__BackingField, other.<Item>k__BackingField);
	}

	// Token: 0x06002D70 RID: 11632 RVA: 0x00075A50 File Offset: 0x00073C50
	[CompilerGenerated]
	public void Deconstruct(out SteamWorkshopItem Item)
	{
		Item = this.Item;
	}
}
