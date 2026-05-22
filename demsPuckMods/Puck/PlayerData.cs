using System;

// Token: 0x02000227 RID: 551
public class PlayerData
{
	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00047B39 File Offset: 0x00045D39
	// (set) Token: 0x06000FBE RID: 4030 RVA: 0x00047B41 File Offset: 0x00045D41
	public string steamId { get; set; }

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000FBF RID: 4031 RVA: 0x00047B4A File Offset: 0x00045D4A
	// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x00047B52 File Offset: 0x00045D52
	public string username { get; set; }

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x00047B5B File Offset: 0x00045D5B
	// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x00047B63 File Offset: 0x00045D63
	public int number { get; set; }

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x00047B6C File Offset: 0x00045D6C
	// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x00047B74 File Offset: 0x00045D74
	public double? usernameChangedAt { get; set; }

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x00047B7D File Offset: 0x00045D7D
	// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x00047B85 File Offset: 0x00045D85
	public int patreonLevel { get; set; }

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x00047B8E File Offset: 0x00045D8E
	// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x00047B96 File Offset: 0x00045D96
	public int mmr { get; set; }

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x00047B9F File Offset: 0x00045D9F
	// (set) Token: 0x06000FCA RID: 4042 RVA: 0x00047BA7 File Offset: 0x00045DA7
	public int adminLevel { get; set; }

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06000FCB RID: 4043 RVA: 0x00047BB0 File Offset: 0x00045DB0
	// (set) Token: 0x06000FCC RID: 4044 RVA: 0x00047BB8 File Offset: 0x00045DB8
	public PlayerItem[] items { get; set; }

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x06000FCD RID: 4045 RVA: 0x00047BC1 File Offset: 0x00045DC1
	// (set) Token: 0x06000FCE RID: 4046 RVA: 0x00047BC9 File Offset: 0x00045DC9
	public PlayerMute[] mutes { get; set; }

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06000FCF RID: 4047 RVA: 0x00047BD2 File Offset: 0x00045DD2
	// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x00047BDA File Offset: 0x00045DDA
	public PlayerBan[] bans { get; set; }

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x00047BE3 File Offset: 0x00045DE3
	// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x00047BEB File Offset: 0x00045DEB
	public PlayerCooldown[] cooldowns { get; set; }
}
