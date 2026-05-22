using System;

// Token: 0x020000D5 RID: 213
public class ConnectionData
{
	// Token: 0x170000AC RID: 172
	// (get) Token: 0x0600067B RID: 1659 RVA: 0x00021E12 File Offset: 0x00020012
	// (set) Token: 0x0600067C RID: 1660 RVA: 0x00021E1A File Offset: 0x0002001A
	public string SteamId { get; set; }

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x0600067D RID: 1661 RVA: 0x00021E23 File Offset: 0x00020023
	// (set) Token: 0x0600067E RID: 1662 RVA: 0x00021E2B File Offset: 0x0002002B
	public string Key { get; set; }

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x0600067F RID: 1663 RVA: 0x00021E34 File Offset: 0x00020034
	// (set) Token: 0x06000680 RID: 1664 RVA: 0x00021E3C File Offset: 0x0002003C
	public string Password { get; set; }

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x06000681 RID: 1665 RVA: 0x00021E45 File Offset: 0x00020045
	// (set) Token: 0x06000682 RID: 1666 RVA: 0x00021E4D File Offset: 0x0002004D
	public string[] EnabledModIds { get; set; }

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x06000683 RID: 1667 RVA: 0x00021E56 File Offset: 0x00020056
	// (set) Token: 0x06000684 RID: 1668 RVA: 0x00021E5E File Offset: 0x0002005E
	public PlayerHandedness Handedness { get; set; }

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x06000685 RID: 1669 RVA: 0x00021E67 File Offset: 0x00020067
	// (set) Token: 0x06000686 RID: 1670 RVA: 0x00021E6F File Offset: 0x0002006F
	public int FlagID { get; set; }

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06000687 RID: 1671 RVA: 0x00021E78 File Offset: 0x00020078
	// (set) Token: 0x06000688 RID: 1672 RVA: 0x00021E80 File Offset: 0x00020080
	public int HeadgearIDBlueAttacker { get; set; }

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x06000689 RID: 1673 RVA: 0x00021E89 File Offset: 0x00020089
	// (set) Token: 0x0600068A RID: 1674 RVA: 0x00021E91 File Offset: 0x00020091
	public int HeadgearIDRedAttacker { get; set; }

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x0600068B RID: 1675 RVA: 0x00021E9A File Offset: 0x0002009A
	// (set) Token: 0x0600068C RID: 1676 RVA: 0x00021EA2 File Offset: 0x000200A2
	public int HeadgearIDBlueGoalie { get; set; }

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x0600068D RID: 1677 RVA: 0x00021EAB File Offset: 0x000200AB
	// (set) Token: 0x0600068E RID: 1678 RVA: 0x00021EB3 File Offset: 0x000200B3
	public int HeadgearIDRedGoalie { get; set; }

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x0600068F RID: 1679 RVA: 0x00021EBC File Offset: 0x000200BC
	// (set) Token: 0x06000690 RID: 1680 RVA: 0x00021EC4 File Offset: 0x000200C4
	public int MustacheID { get; set; }

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x06000691 RID: 1681 RVA: 0x00021ECD File Offset: 0x000200CD
	// (set) Token: 0x06000692 RID: 1682 RVA: 0x00021ED5 File Offset: 0x000200D5
	public int BeardID { get; set; }

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x06000693 RID: 1683 RVA: 0x00021EDE File Offset: 0x000200DE
	// (set) Token: 0x06000694 RID: 1684 RVA: 0x00021EE6 File Offset: 0x000200E6
	public int JerseyIDBlueAttacker { get; set; }

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x06000695 RID: 1685 RVA: 0x00021EEF File Offset: 0x000200EF
	// (set) Token: 0x06000696 RID: 1686 RVA: 0x00021EF7 File Offset: 0x000200F7
	public int JerseyIDRedAttacker { get; set; }

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x06000697 RID: 1687 RVA: 0x00021F00 File Offset: 0x00020100
	// (set) Token: 0x06000698 RID: 1688 RVA: 0x00021F08 File Offset: 0x00020108
	public int JerseyIDBlueGoalie { get; set; }

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x06000699 RID: 1689 RVA: 0x00021F11 File Offset: 0x00020111
	// (set) Token: 0x0600069A RID: 1690 RVA: 0x00021F19 File Offset: 0x00020119
	public int JerseyIDRedGoalie { get; set; }

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x0600069B RID: 1691 RVA: 0x00021F22 File Offset: 0x00020122
	// (set) Token: 0x0600069C RID: 1692 RVA: 0x00021F2A File Offset: 0x0002012A
	public int StickSkinIDBlueAttacker { get; set; }

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x0600069D RID: 1693 RVA: 0x00021F33 File Offset: 0x00020133
	// (set) Token: 0x0600069E RID: 1694 RVA: 0x00021F3B File Offset: 0x0002013B
	public int StickSkinIDRedAttacker { get; set; }

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x0600069F RID: 1695 RVA: 0x00021F44 File Offset: 0x00020144
	// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00021F4C File Offset: 0x0002014C
	public int StickSkinIDBlueGoalie { get; set; }

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00021F55 File Offset: 0x00020155
	// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00021F5D File Offset: 0x0002015D
	public int StickSkinIDRedGoalie { get; set; }

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00021F66 File Offset: 0x00020166
	// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00021F6E File Offset: 0x0002016E
	public int StickShaftTapeIDBlueAttacker { get; set; }

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00021F77 File Offset: 0x00020177
	// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00021F7F File Offset: 0x0002017F
	public int StickShaftTapeIDRedAttacker { get; set; }

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00021F88 File Offset: 0x00020188
	// (set) Token: 0x060006A8 RID: 1704 RVA: 0x00021F90 File Offset: 0x00020190
	public int StickShaftTapeIDBlueGoalie { get; set; }

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060006A9 RID: 1705 RVA: 0x00021F99 File Offset: 0x00020199
	// (set) Token: 0x060006AA RID: 1706 RVA: 0x00021FA1 File Offset: 0x000201A1
	public int StickShaftTapeIDRedGoalie { get; set; }

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060006AB RID: 1707 RVA: 0x00021FAA File Offset: 0x000201AA
	// (set) Token: 0x060006AC RID: 1708 RVA: 0x00021FB2 File Offset: 0x000201B2
	public int StickBladeTapeIDBlueAttacker { get; set; }

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060006AD RID: 1709 RVA: 0x00021FBB File Offset: 0x000201BB
	// (set) Token: 0x060006AE RID: 1710 RVA: 0x00021FC3 File Offset: 0x000201C3
	public int StickBladeTapeIDRedAttacker { get; set; }

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060006AF RID: 1711 RVA: 0x00021FCC File Offset: 0x000201CC
	// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00021FD4 File Offset: 0x000201D4
	public int StickBladeTapeIDBlueGoalie { get; set; }

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00021FDD File Offset: 0x000201DD
	// (set) Token: 0x060006B2 RID: 1714 RVA: 0x00021FE5 File Offset: 0x000201E5
	public int StickBladeTapeIDRedGoalie { get; set; }
}
