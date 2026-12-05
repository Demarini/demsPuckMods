using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E7 RID: 743
public readonly struct ModSteamWorkshopItemStateChanged : IEquatable<ModSteamWorkshopItemStateChanged>
{
	// Token: 0x06001866 RID: 6246 RVA: 0x0003BE97 File Offset: 0x0003A097
	public ModSteamWorkshopItemStateChanged(Mod Mod, SteamWorkshopItemState OldState, SteamWorkshopItemState NewState)
	{
		this.Mod = Mod;
		this.OldState = OldState;
		this.NewState = NewState;
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x06001867 RID: 6247 RVA: 0x0003BEAE File Offset: 0x0003A0AE
	// (set) Token: 0x06001868 RID: 6248 RVA: 0x0003BEB6 File Offset: 0x0003A0B6
	public Mod Mod { get; set; }

	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x06001869 RID: 6249 RVA: 0x0003BEBF File Offset: 0x0003A0BF
	// (set) Token: 0x0600186A RID: 6250 RVA: 0x0003BEC7 File Offset: 0x0003A0C7
	public SteamWorkshopItemState OldState { get; set; }

	// Token: 0x170003E2 RID: 994
	// (get) Token: 0x0600186B RID: 6251 RVA: 0x0003BED0 File Offset: 0x0003A0D0
	// (set) Token: 0x0600186C RID: 6252 RVA: 0x0003BED8 File Offset: 0x0003A0D8
	public SteamWorkshopItemState NewState { get; set; }

	// Token: 0x0600186D RID: 6253 RVA: 0x0003BEE4 File Offset: 0x0003A0E4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModSteamWorkshopItemStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x0003BF30 File Offset: 0x0003A130
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Mod = ");
		builder.Append(this.Mod);
		builder.Append(", OldState = ");
		builder.Append(this.OldState);
		builder.Append(", NewState = ");
		builder.Append(this.NewState);
		return true;
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x0003BF89 File Offset: 0x0003A189
	[CompilerGenerated]
	public static bool operator !=(ModSteamWorkshopItemStateChanged left, ModSteamWorkshopItemStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x0003BF95 File Offset: 0x0003A195
	[CompilerGenerated]
	public static bool operator ==(ModSteamWorkshopItemStateChanged left, ModSteamWorkshopItemStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x0003BF9F File Offset: 0x0003A19F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField) * -1521134295 + EqualityComparer<SteamWorkshopItemState>.Default.GetHashCode(this.<OldState>k__BackingField)) * -1521134295 + EqualityComparer<SteamWorkshopItemState>.Default.GetHashCode(this.<NewState>k__BackingField);
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x0003BFDF File Offset: 0x0003A1DF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModSteamWorkshopItemStateChanged && this.Equals((ModSteamWorkshopItemStateChanged)obj);
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x0003BFF8 File Offset: 0x0003A1F8
	[CompilerGenerated]
	public bool Equals(ModSteamWorkshopItemStateChanged other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField) && EqualityComparer<SteamWorkshopItemState>.Default.Equals(this.<OldState>k__BackingField, other.<OldState>k__BackingField) && EqualityComparer<SteamWorkshopItemState>.Default.Equals(this.<NewState>k__BackingField, other.<NewState>k__BackingField);
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x0003C04D File Offset: 0x0003A24D
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod, out SteamWorkshopItemState OldState, out SteamWorkshopItemState NewState)
	{
		Mod = this.Mod;
		OldState = this.OldState;
		NewState = this.NewState;
	}
}
