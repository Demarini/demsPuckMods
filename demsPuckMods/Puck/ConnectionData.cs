using System;
using System.Linq;

// Token: 0x020001D5 RID: 469
public class ConnectionData
{
	// Token: 0x17000263 RID: 611
	// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0001E795 File Offset: 0x0001C995
	// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x0001E79D File Offset: 0x0001C99D
	public string SteamId { get; set; }

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0001E7A6 File Offset: 0x0001C9A6
	// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x0001E7AE File Offset: 0x0001C9AE
	public string JoinTicket { get; set; }

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0001E7B7 File Offset: 0x0001C9B7
	// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x0001E7BF File Offset: 0x0001C9BF
	public string Password { get; set; }

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x06000DDA RID: 3546 RVA: 0x0001E7C8 File Offset: 0x0001C9C8
	// (set) Token: 0x06000DDB RID: 3547 RVA: 0x0001E7D0 File Offset: 0x0001C9D0
	public string[] EnabledModIds { get; set; }

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x06000DDC RID: 3548 RVA: 0x0001E7D9 File Offset: 0x0001C9D9
	// (set) Token: 0x06000DDD RID: 3549 RVA: 0x0001E7E1 File Offset: 0x0001C9E1
	public PlayerHandedness Handedness { get; set; }

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x06000DDE RID: 3550 RVA: 0x0001E7EA File Offset: 0x0001C9EA
	// (set) Token: 0x06000DDF RID: 3551 RVA: 0x0001E7F2 File Offset: 0x0001C9F2
	public bool IsPatreonLevelHidden { get; set; }

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0001E7FB File Offset: 0x0001C9FB
	// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x0001E803 File Offset: 0x0001CA03
	public bool IsAdminLevelHidden { get; set; }

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0001E80C File Offset: 0x0001CA0C
	// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x0001E814 File Offset: 0x0001CA14
	public int FlagID { get; set; }

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0001E81D File Offset: 0x0001CA1D
	// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x0001E825 File Offset: 0x0001CA25
	public int HeadgearIDBlueAttacker { get; set; }

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0001E82E File Offset: 0x0001CA2E
	// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x0001E836 File Offset: 0x0001CA36
	public int HeadgearIDRedAttacker { get; set; }

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0001E83F File Offset: 0x0001CA3F
	// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x0001E847 File Offset: 0x0001CA47
	public int HeadgearIDBlueGoalie { get; set; }

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0001E850 File Offset: 0x0001CA50
	// (set) Token: 0x06000DEB RID: 3563 RVA: 0x0001E858 File Offset: 0x0001CA58
	public int HeadgearIDRedGoalie { get; set; }

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0001E861 File Offset: 0x0001CA61
	// (set) Token: 0x06000DED RID: 3565 RVA: 0x0001E869 File Offset: 0x0001CA69
	public int MustacheID { get; set; }

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0001E872 File Offset: 0x0001CA72
	// (set) Token: 0x06000DEF RID: 3567 RVA: 0x0001E87A File Offset: 0x0001CA7A
	public int BeardID { get; set; }

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0001E883 File Offset: 0x0001CA83
	// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x0001E88B File Offset: 0x0001CA8B
	public int JerseyIDBlueAttacker { get; set; }

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0001E894 File Offset: 0x0001CA94
	// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x0001E89C File Offset: 0x0001CA9C
	public int JerseyIDRedAttacker { get; set; }

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0001E8A5 File Offset: 0x0001CAA5
	// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x0001E8AD File Offset: 0x0001CAAD
	public int JerseyIDBlueGoalie { get; set; }

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0001E8B6 File Offset: 0x0001CAB6
	// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x0001E8BE File Offset: 0x0001CABE
	public int JerseyIDRedGoalie { get; set; }

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x0001E8C7 File Offset: 0x0001CAC7
	// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0001E8CF File Offset: 0x0001CACF
	public int StickSkinIDBlueAttacker { get; set; }

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0001E8D8 File Offset: 0x0001CAD8
	// (set) Token: 0x06000DFB RID: 3579 RVA: 0x0001E8E0 File Offset: 0x0001CAE0
	public int StickSkinIDRedAttacker { get; set; }

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0001E8E9 File Offset: 0x0001CAE9
	// (set) Token: 0x06000DFD RID: 3581 RVA: 0x0001E8F1 File Offset: 0x0001CAF1
	public int StickSkinIDBlueGoalie { get; set; }

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0001E8FA File Offset: 0x0001CAFA
	// (set) Token: 0x06000DFF RID: 3583 RVA: 0x0001E902 File Offset: 0x0001CB02
	public int StickSkinIDRedGoalie { get; set; }

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x06000E00 RID: 3584 RVA: 0x0001E90B File Offset: 0x0001CB0B
	// (set) Token: 0x06000E01 RID: 3585 RVA: 0x0001E913 File Offset: 0x0001CB13
	public int StickShaftTapeIDBlueAttacker { get; set; }

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x06000E02 RID: 3586 RVA: 0x0001E91C File Offset: 0x0001CB1C
	// (set) Token: 0x06000E03 RID: 3587 RVA: 0x0001E924 File Offset: 0x0001CB24
	public int StickShaftTapeIDRedAttacker { get; set; }

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x06000E04 RID: 3588 RVA: 0x0001E92D File Offset: 0x0001CB2D
	// (set) Token: 0x06000E05 RID: 3589 RVA: 0x0001E935 File Offset: 0x0001CB35
	public int StickShaftTapeIDBlueGoalie { get; set; }

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x06000E06 RID: 3590 RVA: 0x0001E93E File Offset: 0x0001CB3E
	// (set) Token: 0x06000E07 RID: 3591 RVA: 0x0001E946 File Offset: 0x0001CB46
	public int StickShaftTapeIDRedGoalie { get; set; }

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0001E94F File Offset: 0x0001CB4F
	// (set) Token: 0x06000E09 RID: 3593 RVA: 0x0001E957 File Offset: 0x0001CB57
	public int StickBladeTapeIDBlueAttacker { get; set; }

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x06000E0A RID: 3594 RVA: 0x0001E960 File Offset: 0x0001CB60
	// (set) Token: 0x06000E0B RID: 3595 RVA: 0x0001E968 File Offset: 0x0001CB68
	public int StickBladeTapeIDRedAttacker { get; set; }

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0001E971 File Offset: 0x0001CB71
	// (set) Token: 0x06000E0D RID: 3597 RVA: 0x0001E979 File Offset: 0x0001CB79
	public int StickBladeTapeIDBlueGoalie { get; set; }

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0001E982 File Offset: 0x0001CB82
	// (set) Token: 0x06000E0F RID: 3599 RVA: 0x0001E98A File Offset: 0x0001CB8A
	public int StickBladeTapeIDRedGoalie { get; set; }

	// Token: 0x06000E10 RID: 3600 RVA: 0x0001E994 File Offset: 0x0001CB94
	public static ConnectionData CreateForLocalPlayer(string password, string joinTicket)
	{
		ConnectionData connectionData = new ConnectionData();
		connectionData.SteamId = GlobalStateManager.PlayerState.PlayerData.steamId;
		connectionData.JoinTicket = joinTicket;
		connectionData.Password = password;
		connectionData.EnabledModIds = (from mod in ModManager.GetEnabledMods()
		select mod.Id).ToArray<string>();
		connectionData.Handedness = SettingsManager.Handedness;
		connectionData.IsPatreonLevelHidden = SettingsManager.HideMyPatreonLevel;
		connectionData.IsAdminLevelHidden = SettingsManager.HideMyAdminLevel;
		connectionData.FlagID = SettingsManager.FlagID;
		connectionData.HeadgearIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Headgear, PlayerTeam.Blue, PlayerRole.Attacker);
		connectionData.HeadgearIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Headgear, PlayerTeam.Red, PlayerRole.Attacker);
		connectionData.HeadgearIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Headgear, PlayerTeam.Blue, PlayerRole.Goalie);
		connectionData.HeadgearIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Headgear, PlayerTeam.Red, PlayerRole.Goalie);
		connectionData.MustacheID = SettingsManager.MustacheID;
		connectionData.BeardID = SettingsManager.BeardID;
		connectionData.JerseyIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Jersey, PlayerTeam.Blue, PlayerRole.Attacker);
		connectionData.JerseyIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Jersey, PlayerTeam.Red, PlayerRole.Attacker);
		connectionData.JerseyIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Jersey, PlayerTeam.Blue, PlayerRole.Goalie);
		connectionData.JerseyIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Jersey, PlayerTeam.Red, PlayerRole.Goalie);
		connectionData.StickSkinIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickSkin, PlayerTeam.Blue, PlayerRole.Attacker);
		connectionData.StickSkinIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickSkin, PlayerTeam.Red, PlayerRole.Attacker);
		connectionData.StickSkinIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickSkin, PlayerTeam.Blue, PlayerRole.Goalie);
		connectionData.StickSkinIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickSkin, PlayerTeam.Red, PlayerRole.Goalie);
		connectionData.StickShaftTapeIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Blue, PlayerRole.Attacker);
		connectionData.StickShaftTapeIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Red, PlayerRole.Attacker);
		connectionData.StickShaftTapeIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Blue, PlayerRole.Goalie);
		connectionData.StickShaftTapeIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Red, PlayerRole.Goalie);
		connectionData.StickBladeTapeIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Blue, PlayerRole.Attacker);
		connectionData.StickBladeTapeIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Red, PlayerRole.Attacker);
		connectionData.StickBladeTapeIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Blue, PlayerRole.Goalie);
		connectionData.StickBladeTapeIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Red, PlayerRole.Goalie);
		return connectionData;
	}
}
