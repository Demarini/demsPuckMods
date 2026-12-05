using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004D2 RID: 1234
public readonly struct SteamWorkshopItemDetailsReceived : IEquatable<SteamWorkshopItemDetailsReceived>
{
	// Token: 0x06002CD7 RID: 11479 RVA: 0x00074ABE File Offset: 0x00072CBE
	public SteamWorkshopItemDetailsReceived(string Id, string Title, string Description, string PreviewUrl, int Subscriptions, int Upvotes, int Downvotes, string Metadata)
	{
		this.Id = Id;
		this.Title = Title;
		this.Description = Description;
		this.PreviewUrl = PreviewUrl;
		this.Subscriptions = Subscriptions;
		this.Upvotes = Upvotes;
		this.Downvotes = Downvotes;
		this.Metadata = Metadata;
	}

	// Token: 0x170006D7 RID: 1751
	// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x00074AFD File Offset: 0x00072CFD
	// (set) Token: 0x06002CD9 RID: 11481 RVA: 0x00074B05 File Offset: 0x00072D05
	public string Id { get; set; }

	// Token: 0x170006D8 RID: 1752
	// (get) Token: 0x06002CDA RID: 11482 RVA: 0x00074B0E File Offset: 0x00072D0E
	// (set) Token: 0x06002CDB RID: 11483 RVA: 0x00074B16 File Offset: 0x00072D16
	public string Title { get; set; }

	// Token: 0x170006D9 RID: 1753
	// (get) Token: 0x06002CDC RID: 11484 RVA: 0x00074B1F File Offset: 0x00072D1F
	// (set) Token: 0x06002CDD RID: 11485 RVA: 0x00074B27 File Offset: 0x00072D27
	public string Description { get; set; }

	// Token: 0x170006DA RID: 1754
	// (get) Token: 0x06002CDE RID: 11486 RVA: 0x00074B30 File Offset: 0x00072D30
	// (set) Token: 0x06002CDF RID: 11487 RVA: 0x00074B38 File Offset: 0x00072D38
	public string PreviewUrl { get; set; }

	// Token: 0x170006DB RID: 1755
	// (get) Token: 0x06002CE0 RID: 11488 RVA: 0x00074B41 File Offset: 0x00072D41
	// (set) Token: 0x06002CE1 RID: 11489 RVA: 0x00074B49 File Offset: 0x00072D49
	public int Subscriptions { get; set; }

	// Token: 0x170006DC RID: 1756
	// (get) Token: 0x06002CE2 RID: 11490 RVA: 0x00074B52 File Offset: 0x00072D52
	// (set) Token: 0x06002CE3 RID: 11491 RVA: 0x00074B5A File Offset: 0x00072D5A
	public int Upvotes { get; set; }

	// Token: 0x170006DD RID: 1757
	// (get) Token: 0x06002CE4 RID: 11492 RVA: 0x00074B63 File Offset: 0x00072D63
	// (set) Token: 0x06002CE5 RID: 11493 RVA: 0x00074B6B File Offset: 0x00072D6B
	public int Downvotes { get; set; }

	// Token: 0x170006DE RID: 1758
	// (get) Token: 0x06002CE6 RID: 11494 RVA: 0x00074B74 File Offset: 0x00072D74
	// (set) Token: 0x06002CE7 RID: 11495 RVA: 0x00074B7C File Offset: 0x00072D7C
	public string Metadata { get; set; }

	// Token: 0x06002CE8 RID: 11496 RVA: 0x00074B88 File Offset: 0x00072D88
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SteamWorkshopItemDetailsReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002CE9 RID: 11497 RVA: 0x00074BD4 File Offset: 0x00072DD4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Id = ");
		builder.Append(this.Id);
		builder.Append(", Title = ");
		builder.Append(this.Title);
		builder.Append(", Description = ");
		builder.Append(this.Description);
		builder.Append(", PreviewUrl = ");
		builder.Append(this.PreviewUrl);
		builder.Append(", Subscriptions = ");
		builder.Append(this.Subscriptions.ToString());
		builder.Append(", Upvotes = ");
		builder.Append(this.Upvotes.ToString());
		builder.Append(", Downvotes = ");
		builder.Append(this.Downvotes.ToString());
		builder.Append(", Metadata = ");
		builder.Append(this.Metadata);
		return true;
	}

	// Token: 0x06002CEA RID: 11498 RVA: 0x00074CD4 File Offset: 0x00072ED4
	[CompilerGenerated]
	public static bool operator !=(SteamWorkshopItemDetailsReceived left, SteamWorkshopItemDetailsReceived right)
	{
		return !(left == right);
	}

	// Token: 0x06002CEB RID: 11499 RVA: 0x00074CE0 File Offset: 0x00072EE0
	[CompilerGenerated]
	public static bool operator ==(SteamWorkshopItemDetailsReceived left, SteamWorkshopItemDetailsReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002CEC RID: 11500 RVA: 0x00074CEC File Offset: 0x00072EEC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((EqualityComparer<string>.Default.GetHashCode(this.<Id>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Title>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Description>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<PreviewUrl>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Subscriptions>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Upvotes>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Downvotes>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Metadata>k__BackingField);
	}

	// Token: 0x06002CED RID: 11501 RVA: 0x00074DAA File Offset: 0x00072FAA
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SteamWorkshopItemDetailsReceived && this.Equals((SteamWorkshopItemDetailsReceived)obj);
	}

	// Token: 0x06002CEE RID: 11502 RVA: 0x00074DC4 File Offset: 0x00072FC4
	[CompilerGenerated]
	public bool Equals(SteamWorkshopItemDetailsReceived other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Id>k__BackingField, other.<Id>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Title>k__BackingField, other.<Title>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Description>k__BackingField, other.<Description>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<PreviewUrl>k__BackingField, other.<PreviewUrl>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Subscriptions>k__BackingField, other.<Subscriptions>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Upvotes>k__BackingField, other.<Upvotes>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Downvotes>k__BackingField, other.<Downvotes>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Metadata>k__BackingField, other.<Metadata>k__BackingField);
	}

	// Token: 0x06002CEF RID: 11503 RVA: 0x00074E98 File Offset: 0x00073098
	[CompilerGenerated]
	public void Deconstruct(out string Id, out string Title, out string Description, out string PreviewUrl, out int Subscriptions, out int Upvotes, out int Downvotes, out string Metadata)
	{
		Id = this.Id;
		Title = this.Title;
		Description = this.Description;
		PreviewUrl = this.PreviewUrl;
		Subscriptions = this.Subscriptions;
		Upvotes = this.Upvotes;
		Downvotes = this.Downvotes;
		Metadata = this.Metadata;
	}
}
