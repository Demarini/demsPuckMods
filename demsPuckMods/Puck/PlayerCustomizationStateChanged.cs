using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200032C RID: 812
public readonly struct PlayerCustomizationStateChanged : IEveryoneEvent, IEquatable<PlayerCustomizationStateChanged>
{
	// Token: 0x06001AFF RID: 6911 RVA: 0x0004678D File Offset: 0x0004498D
	public PlayerCustomizationStateChanged(Player Player, PlayerCustomizationState OldCustomizationState, PlayerCustomizationState NewCustomizationState)
	{
		this.Player = Player;
		this.OldCustomizationState = OldCustomizationState;
		this.NewCustomizationState = NewCustomizationState;
	}

	// Token: 0x1700044D RID: 1101
	// (get) Token: 0x06001B00 RID: 6912 RVA: 0x000467A4 File Offset: 0x000449A4
	// (set) Token: 0x06001B01 RID: 6913 RVA: 0x000467AC File Offset: 0x000449AC
	public Player Player { get; set; }

	// Token: 0x1700044E RID: 1102
	// (get) Token: 0x06001B02 RID: 6914 RVA: 0x000467B5 File Offset: 0x000449B5
	// (set) Token: 0x06001B03 RID: 6915 RVA: 0x000467BD File Offset: 0x000449BD
	public PlayerCustomizationState OldCustomizationState { get; set; }

	// Token: 0x1700044F RID: 1103
	// (get) Token: 0x06001B04 RID: 6916 RVA: 0x000467C6 File Offset: 0x000449C6
	// (set) Token: 0x06001B05 RID: 6917 RVA: 0x000467CE File Offset: 0x000449CE
	public PlayerCustomizationState NewCustomizationState { get; set; }

	// Token: 0x06001B06 RID: 6918 RVA: 0x000467D8 File Offset: 0x000449D8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerCustomizationStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B07 RID: 6919 RVA: 0x00046824 File Offset: 0x00044A24
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldCustomizationState = ");
		builder.Append(this.OldCustomizationState.ToString());
		builder.Append(", NewCustomizationState = ");
		builder.Append(this.NewCustomizationState.ToString());
		return true;
	}

	// Token: 0x06001B08 RID: 6920 RVA: 0x00046899 File Offset: 0x00044A99
	[CompilerGenerated]
	public static bool operator !=(PlayerCustomizationStateChanged left, PlayerCustomizationStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B09 RID: 6921 RVA: 0x000468A5 File Offset: 0x00044AA5
	[CompilerGenerated]
	public static bool operator ==(PlayerCustomizationStateChanged left, PlayerCustomizationStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B0A RID: 6922 RVA: 0x000468AF File Offset: 0x00044AAF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PlayerCustomizationState>.Default.GetHashCode(this.<OldCustomizationState>k__BackingField)) * -1521134295 + EqualityComparer<PlayerCustomizationState>.Default.GetHashCode(this.<NewCustomizationState>k__BackingField);
	}

	// Token: 0x06001B0B RID: 6923 RVA: 0x000468EF File Offset: 0x00044AEF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerCustomizationStateChanged && this.Equals((PlayerCustomizationStateChanged)obj);
	}

	// Token: 0x06001B0C RID: 6924 RVA: 0x00046908 File Offset: 0x00044B08
	[CompilerGenerated]
	public bool Equals(PlayerCustomizationStateChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PlayerCustomizationState>.Default.Equals(this.<OldCustomizationState>k__BackingField, other.<OldCustomizationState>k__BackingField) && EqualityComparer<PlayerCustomizationState>.Default.Equals(this.<NewCustomizationState>k__BackingField, other.<NewCustomizationState>k__BackingField);
	}

	// Token: 0x06001B0D RID: 6925 RVA: 0x0004695D File Offset: 0x00044B5D
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PlayerCustomizationState OldCustomizationState, out PlayerCustomizationState NewCustomizationState)
	{
		Player = this.Player;
		OldCustomizationState = this.OldCustomizationState;
		NewCustomizationState = this.NewCustomizationState;
	}
}
