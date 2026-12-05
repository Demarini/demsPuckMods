using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004D4 RID: 1236
public readonly struct SteamWorkshopItemRemoved : IEquatable<SteamWorkshopItemRemoved>
{
	// Token: 0x06002CFB RID: 11515 RVA: 0x00074FC6 File Offset: 0x000731C6
	public SteamWorkshopItemRemoved(SteamWorkshopItem Item)
	{
		this.Item = Item;
	}

	// Token: 0x170006E0 RID: 1760
	// (get) Token: 0x06002CFC RID: 11516 RVA: 0x00074FCF File Offset: 0x000731CF
	// (set) Token: 0x06002CFD RID: 11517 RVA: 0x00074FC6 File Offset: 0x000731C6
	public SteamWorkshopItem Item { get; set; }

	// Token: 0x06002CFE RID: 11518 RVA: 0x00074FD8 File Offset: 0x000731D8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SteamWorkshopItemRemoved");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002CFF RID: 11519 RVA: 0x00075024 File Offset: 0x00073224
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Item = ");
		builder.Append(this.Item);
		return true;
	}

	// Token: 0x06002D00 RID: 11520 RVA: 0x00075040 File Offset: 0x00073240
	[CompilerGenerated]
	public static bool operator !=(SteamWorkshopItemRemoved left, SteamWorkshopItemRemoved right)
	{
		return !(left == right);
	}

	// Token: 0x06002D01 RID: 11521 RVA: 0x0007504C File Offset: 0x0007324C
	[CompilerGenerated]
	public static bool operator ==(SteamWorkshopItemRemoved left, SteamWorkshopItemRemoved right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D02 RID: 11522 RVA: 0x00075056 File Offset: 0x00073256
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<SteamWorkshopItem>.Default.GetHashCode(this.<Item>k__BackingField);
	}

	// Token: 0x06002D03 RID: 11523 RVA: 0x00075068 File Offset: 0x00073268
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SteamWorkshopItemRemoved && this.Equals((SteamWorkshopItemRemoved)obj);
	}

	// Token: 0x06002D04 RID: 11524 RVA: 0x00075080 File Offset: 0x00073280
	[CompilerGenerated]
	public bool Equals(SteamWorkshopItemRemoved other)
	{
		return EqualityComparer<SteamWorkshopItem>.Default.Equals(this.<Item>k__BackingField, other.<Item>k__BackingField);
	}

	// Token: 0x06002D05 RID: 11525 RVA: 0x00075098 File Offset: 0x00073298
	[CompilerGenerated]
	public void Deconstruct(out SteamWorkshopItem Item)
	{
		Item = this.Item;
	}
}
