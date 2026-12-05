using System;

// Token: 0x02000071 RID: 113
public class PlayerData
{
	// Token: 0x1700009B RID: 155
	// (get) Token: 0x06000396 RID: 918 RVA: 0x0000BB44 File Offset: 0x00009D44
	// (set) Token: 0x06000397 RID: 919 RVA: 0x0000BB4C File Offset: 0x00009D4C
	public string steamId { get; set; }

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x06000398 RID: 920 RVA: 0x0000BB55 File Offset: 0x00009D55
	// (set) Token: 0x06000399 RID: 921 RVA: 0x0000BB5D File Offset: 0x00009D5D
	public string username { get; set; }

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x0600039A RID: 922 RVA: 0x0000BB66 File Offset: 0x00009D66
	// (set) Token: 0x0600039B RID: 923 RVA: 0x0000BB6E File Offset: 0x00009D6E
	public int number { get; set; }

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x0600039C RID: 924 RVA: 0x0000BB77 File Offset: 0x00009D77
	// (set) Token: 0x0600039D RID: 925 RVA: 0x0000BB7F File Offset: 0x00009D7F
	public double? usernameChangedAt { get; set; }

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x0600039E RID: 926 RVA: 0x0000BB88 File Offset: 0x00009D88
	// (set) Token: 0x0600039F RID: 927 RVA: 0x0000BB90 File Offset: 0x00009D90
	public double? usernameLockedUntil { get; set; }

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000BB99 File Offset: 0x00009D99
	// (set) Token: 0x060003A1 RID: 929 RVA: 0x0000BBA1 File Offset: 0x00009DA1
	public int patreonLevel { get; set; }

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000BBAA File Offset: 0x00009DAA
	// (set) Token: 0x060003A3 RID: 931 RVA: 0x0000BBB2 File Offset: 0x00009DB2
	public int mmr { get; set; }

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000BBBB File Offset: 0x00009DBB
	// (set) Token: 0x060003A5 RID: 933 RVA: 0x0000BBC3 File Offset: 0x00009DC3
	public int adminLevel { get; set; }

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000BBCC File Offset: 0x00009DCC
	// (set) Token: 0x060003A7 RID: 935 RVA: 0x0000BBD4 File Offset: 0x00009DD4
	public PlayerItem[] items { get; set; }

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000BBDD File Offset: 0x00009DDD
	// (set) Token: 0x060003A9 RID: 937 RVA: 0x0000BBE5 File Offset: 0x00009DE5
	public PlayerMute[] mutes { get; set; }

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x060003AA RID: 938 RVA: 0x0000BBEE File Offset: 0x00009DEE
	// (set) Token: 0x060003AB RID: 939 RVA: 0x0000BBF6 File Offset: 0x00009DF6
	public PlayerBan[] bans { get; set; }

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x060003AC RID: 940 RVA: 0x0000BBFF File Offset: 0x00009DFF
	// (set) Token: 0x060003AD RID: 941 RVA: 0x0000BC07 File Offset: 0x00009E07
	public PlayerCooldown[] cooldowns { get; set; }
}
