using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004D1 RID: 1233
public readonly struct SteamWorkshopItemAdded : IEquatable<SteamWorkshopItemAdded>
{
	// Token: 0x06002CCC RID: 11468 RVA: 0x000749E3 File Offset: 0x00072BE3
	public SteamWorkshopItemAdded(SteamWorkshopItem Item)
	{
		this.Item = Item;
	}

	// Token: 0x170006D6 RID: 1750
	// (get) Token: 0x06002CCD RID: 11469 RVA: 0x000749EC File Offset: 0x00072BEC
	// (set) Token: 0x06002CCE RID: 11470 RVA: 0x000749E3 File Offset: 0x00072BE3
	public SteamWorkshopItem Item { get; set; }

	// Token: 0x06002CCF RID: 11471 RVA: 0x000749F4 File Offset: 0x00072BF4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SteamWorkshopItemAdded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002CD0 RID: 11472 RVA: 0x00074A40 File Offset: 0x00072C40
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Item = ");
		builder.Append(this.Item);
		return true;
	}

	// Token: 0x06002CD1 RID: 11473 RVA: 0x00074A5C File Offset: 0x00072C5C
	[CompilerGenerated]
	public static bool operator !=(SteamWorkshopItemAdded left, SteamWorkshopItemAdded right)
	{
		return !(left == right);
	}

	// Token: 0x06002CD2 RID: 11474 RVA: 0x00074A68 File Offset: 0x00072C68
	[CompilerGenerated]
	public static bool operator ==(SteamWorkshopItemAdded left, SteamWorkshopItemAdded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002CD3 RID: 11475 RVA: 0x00074A72 File Offset: 0x00072C72
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<SteamWorkshopItem>.Default.GetHashCode(this.<Item>k__BackingField);
	}

	// Token: 0x06002CD4 RID: 11476 RVA: 0x00074A84 File Offset: 0x00072C84
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SteamWorkshopItemAdded && this.Equals((SteamWorkshopItemAdded)obj);
	}

	// Token: 0x06002CD5 RID: 11477 RVA: 0x00074A9C File Offset: 0x00072C9C
	[CompilerGenerated]
	public bool Equals(SteamWorkshopItemAdded other)
	{
		return EqualityComparer<SteamWorkshopItem>.Default.Equals(this.<Item>k__BackingField, other.<Item>k__BackingField);
	}

	// Token: 0x06002CD6 RID: 11478 RVA: 0x00074AB4 File Offset: 0x00072CB4
	[CompilerGenerated]
	public void Deconstruct(out SteamWorkshopItem Item)
	{
		Item = this.Item;
	}
}
