using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004D3 RID: 1235
public readonly struct SteamWorkshopItemDownloaded : IEquatable<SteamWorkshopItemDownloaded>
{
	// Token: 0x06002CF0 RID: 11504 RVA: 0x00074EEA File Offset: 0x000730EA
	public SteamWorkshopItemDownloaded(string ItemId)
	{
		this.ItemId = ItemId;
	}

	// Token: 0x170006DF RID: 1759
	// (get) Token: 0x06002CF1 RID: 11505 RVA: 0x00074EF3 File Offset: 0x000730F3
	// (set) Token: 0x06002CF2 RID: 11506 RVA: 0x00074EEA File Offset: 0x000730EA
	public string ItemId { get; set; }

	// Token: 0x06002CF3 RID: 11507 RVA: 0x00074EFC File Offset: 0x000730FC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SteamWorkshopItemDownloaded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002CF4 RID: 11508 RVA: 0x00074F48 File Offset: 0x00073148
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ItemId = ");
		builder.Append(this.ItemId);
		return true;
	}

	// Token: 0x06002CF5 RID: 11509 RVA: 0x00074F64 File Offset: 0x00073164
	[CompilerGenerated]
	public static bool operator !=(SteamWorkshopItemDownloaded left, SteamWorkshopItemDownloaded right)
	{
		return !(left == right);
	}

	// Token: 0x06002CF6 RID: 11510 RVA: 0x00074F70 File Offset: 0x00073170
	[CompilerGenerated]
	public static bool operator ==(SteamWorkshopItemDownloaded left, SteamWorkshopItemDownloaded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002CF7 RID: 11511 RVA: 0x00074F7A File Offset: 0x0007317A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ItemId>k__BackingField);
	}

	// Token: 0x06002CF8 RID: 11512 RVA: 0x00074F8C File Offset: 0x0007318C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SteamWorkshopItemDownloaded && this.Equals((SteamWorkshopItemDownloaded)obj);
	}

	// Token: 0x06002CF9 RID: 11513 RVA: 0x00074FA4 File Offset: 0x000731A4
	[CompilerGenerated]
	public bool Equals(SteamWorkshopItemDownloaded other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ItemId>k__BackingField, other.<ItemId>k__BackingField);
	}

	// Token: 0x06002CFA RID: 11514 RVA: 0x00074FBC File Offset: 0x000731BC
	[CompilerGenerated]
	public void Deconstruct(out string ItemId)
	{
		ItemId = this.ItemId;
	}
}
