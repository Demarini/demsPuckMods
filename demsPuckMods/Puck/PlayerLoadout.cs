using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200035E RID: 862
public readonly struct PlayerLoadout : IEquatable<PlayerLoadout>
{
	// Token: 0x06001E15 RID: 7701 RVA: 0x000506E9 File Offset: 0x0004E8E9
	public PlayerLoadout(int HeadgearID, int JerseyID, int StickSkinID, int StickShaftTapeID, int StickBladeTapeID)
	{
		this.HeadgearID = HeadgearID;
		this.JerseyID = JerseyID;
		this.StickSkinID = StickSkinID;
		this.StickShaftTapeID = StickShaftTapeID;
		this.StickBladeTapeID = StickBladeTapeID;
	}

	// Token: 0x170004D3 RID: 1235
	// (get) Token: 0x06001E16 RID: 7702 RVA: 0x00050710 File Offset: 0x0004E910
	// (set) Token: 0x06001E17 RID: 7703 RVA: 0x00050718 File Offset: 0x0004E918
	public int HeadgearID { get; set; }

	// Token: 0x170004D4 RID: 1236
	// (get) Token: 0x06001E18 RID: 7704 RVA: 0x00050721 File Offset: 0x0004E921
	// (set) Token: 0x06001E19 RID: 7705 RVA: 0x00050729 File Offset: 0x0004E929
	public int JerseyID { get; set; }

	// Token: 0x170004D5 RID: 1237
	// (get) Token: 0x06001E1A RID: 7706 RVA: 0x00050732 File Offset: 0x0004E932
	// (set) Token: 0x06001E1B RID: 7707 RVA: 0x0005073A File Offset: 0x0004E93A
	public int StickSkinID { get; set; }

	// Token: 0x170004D6 RID: 1238
	// (get) Token: 0x06001E1C RID: 7708 RVA: 0x00050743 File Offset: 0x0004E943
	// (set) Token: 0x06001E1D RID: 7709 RVA: 0x0005074B File Offset: 0x0004E94B
	public int StickShaftTapeID { get; set; }

	// Token: 0x170004D7 RID: 1239
	// (get) Token: 0x06001E1E RID: 7710 RVA: 0x00050754 File Offset: 0x0004E954
	// (set) Token: 0x06001E1F RID: 7711 RVA: 0x0005075C File Offset: 0x0004E95C
	public int StickBladeTapeID { get; set; }

	// Token: 0x06001E20 RID: 7712 RVA: 0x00050768 File Offset: 0x0004E968
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerLoadout");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001E21 RID: 7713 RVA: 0x000507B4 File Offset: 0x0004E9B4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("HeadgearID = ");
		builder.Append(this.HeadgearID.ToString());
		builder.Append(", JerseyID = ");
		builder.Append(this.JerseyID.ToString());
		builder.Append(", StickSkinID = ");
		builder.Append(this.StickSkinID.ToString());
		builder.Append(", StickShaftTapeID = ");
		builder.Append(this.StickShaftTapeID.ToString());
		builder.Append(", StickBladeTapeID = ");
		builder.Append(this.StickBladeTapeID.ToString());
		return true;
	}

	// Token: 0x06001E22 RID: 7714 RVA: 0x00050885 File Offset: 0x0004EA85
	[CompilerGenerated]
	public static bool operator !=(PlayerLoadout left, PlayerLoadout right)
	{
		return !(left == right);
	}

	// Token: 0x06001E23 RID: 7715 RVA: 0x00050891 File Offset: 0x0004EA91
	[CompilerGenerated]
	public static bool operator ==(PlayerLoadout left, PlayerLoadout right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001E24 RID: 7716 RVA: 0x0005089C File Offset: 0x0004EA9C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<int>.Default.GetHashCode(this.<HeadgearID>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<JerseyID>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<StickSkinID>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<StickShaftTapeID>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<StickBladeTapeID>k__BackingField);
	}

	// Token: 0x06001E25 RID: 7717 RVA: 0x00050915 File Offset: 0x0004EB15
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerLoadout && this.Equals((PlayerLoadout)obj);
	}

	// Token: 0x06001E26 RID: 7718 RVA: 0x00050930 File Offset: 0x0004EB30
	[CompilerGenerated]
	public bool Equals(PlayerLoadout other)
	{
		return EqualityComparer<int>.Default.Equals(this.<HeadgearID>k__BackingField, other.<HeadgearID>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<JerseyID>k__BackingField, other.<JerseyID>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<StickSkinID>k__BackingField, other.<StickSkinID>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<StickShaftTapeID>k__BackingField, other.<StickShaftTapeID>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<StickBladeTapeID>k__BackingField, other.<StickBladeTapeID>k__BackingField);
	}

	// Token: 0x06001E27 RID: 7719 RVA: 0x000509B5 File Offset: 0x0004EBB5
	[CompilerGenerated]
	public void Deconstruct(out int HeadgearID, out int JerseyID, out int StickSkinID, out int StickShaftTapeID, out int StickBladeTapeID)
	{
		HeadgearID = this.HeadgearID;
		JerseyID = this.JerseyID;
		StickSkinID = this.StickSkinID;
		StickShaftTapeID = this.StickShaftTapeID;
		StickBladeTapeID = this.StickBladeTapeID;
	}
}
