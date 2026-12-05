using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002E6 RID: 742
public readonly struct ModSteamWorkshopItemDetailsStateChanged : IEquatable<ModSteamWorkshopItemDetailsStateChanged>
{
	// Token: 0x06001857 RID: 6231 RVA: 0x0003BCC7 File Offset: 0x00039EC7
	public ModSteamWorkshopItemDetailsStateChanged(Mod Mod, SteamWorkshopItemDetailsState OldState, SteamWorkshopItemDetailsState NewState)
	{
		this.Mod = Mod;
		this.OldState = OldState;
		this.NewState = NewState;
	}

	// Token: 0x170003DD RID: 989
	// (get) Token: 0x06001858 RID: 6232 RVA: 0x0003BCDE File Offset: 0x00039EDE
	// (set) Token: 0x06001859 RID: 6233 RVA: 0x0003BCE6 File Offset: 0x00039EE6
	public Mod Mod { get; set; }

	// Token: 0x170003DE RID: 990
	// (get) Token: 0x0600185A RID: 6234 RVA: 0x0003BCEF File Offset: 0x00039EEF
	// (set) Token: 0x0600185B RID: 6235 RVA: 0x0003BCF7 File Offset: 0x00039EF7
	public SteamWorkshopItemDetailsState OldState { get; set; }

	// Token: 0x170003DF RID: 991
	// (get) Token: 0x0600185C RID: 6236 RVA: 0x0003BD00 File Offset: 0x00039F00
	// (set) Token: 0x0600185D RID: 6237 RVA: 0x0003BD08 File Offset: 0x00039F08
	public SteamWorkshopItemDetailsState NewState { get; set; }

	// Token: 0x0600185E RID: 6238 RVA: 0x0003BD14 File Offset: 0x00039F14
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModSteamWorkshopItemDetailsStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600185F RID: 6239 RVA: 0x0003BD60 File Offset: 0x00039F60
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

	// Token: 0x06001860 RID: 6240 RVA: 0x0003BDB9 File Offset: 0x00039FB9
	[CompilerGenerated]
	public static bool operator !=(ModSteamWorkshopItemDetailsStateChanged left, ModSteamWorkshopItemDetailsStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x0003BDC5 File Offset: 0x00039FC5
	[CompilerGenerated]
	public static bool operator ==(ModSteamWorkshopItemDetailsStateChanged left, ModSteamWorkshopItemDetailsStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x0003BDCF File Offset: 0x00039FCF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Mod>.Default.GetHashCode(this.<Mod>k__BackingField) * -1521134295 + EqualityComparer<SteamWorkshopItemDetailsState>.Default.GetHashCode(this.<OldState>k__BackingField)) * -1521134295 + EqualityComparer<SteamWorkshopItemDetailsState>.Default.GetHashCode(this.<NewState>k__BackingField);
	}

	// Token: 0x06001863 RID: 6243 RVA: 0x0003BE0F File Offset: 0x0003A00F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ModSteamWorkshopItemDetailsStateChanged && this.Equals((ModSteamWorkshopItemDetailsStateChanged)obj);
	}

	// Token: 0x06001864 RID: 6244 RVA: 0x0003BE28 File Offset: 0x0003A028
	[CompilerGenerated]
	public bool Equals(ModSteamWorkshopItemDetailsStateChanged other)
	{
		return EqualityComparer<Mod>.Default.Equals(this.<Mod>k__BackingField, other.<Mod>k__BackingField) && EqualityComparer<SteamWorkshopItemDetailsState>.Default.Equals(this.<OldState>k__BackingField, other.<OldState>k__BackingField) && EqualityComparer<SteamWorkshopItemDetailsState>.Default.Equals(this.<NewState>k__BackingField, other.<NewState>k__BackingField);
	}

	// Token: 0x06001865 RID: 6245 RVA: 0x0003BE7D File Offset: 0x0003A07D
	[CompilerGenerated]
	public void Deconstruct(out Mod Mod, out SteamWorkshopItemDetailsState OldState, out SteamWorkshopItemDetailsState NewState)
	{
		Mod = this.Mod;
		OldState = this.OldState;
		NewState = this.NewState;
	}
}
