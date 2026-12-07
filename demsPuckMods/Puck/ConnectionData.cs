using System.Linq;

public class ConnectionData
{
	public string SteamId { get; set; }

	public string JoinTicket { get; set; }

	public string Password { get; set; }

	public string[] EnabledModIds { get; set; }

	public PlayerHandedness Handedness { get; set; }

	public bool IsSupporterLevelHidden { get; set; }

	public bool IsAdminLevelHidden { get; set; }

	public int FlagID { get; set; }

	public int HeadgearIDBlueAttacker { get; set; }

	public int HeadgearIDRedAttacker { get; set; }

	public int HeadgearIDBlueGoalie { get; set; }

	public int HeadgearIDRedGoalie { get; set; }

	public int MustacheID { get; set; }

	public int BeardID { get; set; }

	public int JerseyIDBlueAttacker { get; set; }

	public int JerseyIDRedAttacker { get; set; }

	public int JerseyIDBlueGoalie { get; set; }

	public int JerseyIDRedGoalie { get; set; }

	public int StickSkinIDBlueAttacker { get; set; }

	public int StickSkinIDRedAttacker { get; set; }

	public int StickSkinIDBlueGoalie { get; set; }

	public int StickSkinIDRedGoalie { get; set; }

	public int StickShaftTapeIDBlueAttacker { get; set; }

	public int StickShaftTapeIDRedAttacker { get; set; }

	public int StickShaftTapeIDBlueGoalie { get; set; }

	public int StickShaftTapeIDRedGoalie { get; set; }

	public int StickBladeTapeIDBlueAttacker { get; set; }

	public int StickBladeTapeIDRedAttacker { get; set; }

	public int StickBladeTapeIDBlueGoalie { get; set; }

	public int StickBladeTapeIDRedGoalie { get; set; }

	public static ConnectionData CreateForLocalPlayer(string password, string joinTicket)
	{
		return new ConnectionData
		{
			SteamId = GlobalStateManager.PlayerState.PlayerData.steamId,
			JoinTicket = joinTicket,
			Password = password,
			EnabledModIds = (from mod in ModManager.GetEnabledMods()
				select mod.Id).ToArray(),
			Handedness = SettingsManager.Handedness,
			IsSupporterLevelHidden = SettingsManager.HideMySupporterLevel,
			IsAdminLevelHidden = SettingsManager.HideMyAdminLevel,
			FlagID = SettingsManager.FlagID,
			HeadgearIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Headgear, PlayerTeam.Blue, PlayerRole.Attacker),
			HeadgearIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Headgear, PlayerTeam.Red, PlayerRole.Attacker),
			HeadgearIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Headgear, PlayerTeam.Blue, PlayerRole.Goalie),
			HeadgearIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Headgear, PlayerTeam.Red, PlayerRole.Goalie),
			MustacheID = SettingsManager.MustacheID,
			BeardID = SettingsManager.BeardID,
			JerseyIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Jersey, PlayerTeam.Blue, PlayerRole.Attacker),
			JerseyIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Jersey, PlayerTeam.Red, PlayerRole.Attacker),
			JerseyIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Jersey, PlayerTeam.Blue, PlayerRole.Goalie),
			JerseyIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.Jersey, PlayerTeam.Red, PlayerRole.Goalie),
			StickSkinIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickSkin, PlayerTeam.Blue, PlayerRole.Attacker),
			StickSkinIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickSkin, PlayerTeam.Red, PlayerRole.Attacker),
			StickSkinIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickSkin, PlayerTeam.Blue, PlayerRole.Goalie),
			StickSkinIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickSkin, PlayerTeam.Red, PlayerRole.Goalie),
			StickShaftTapeIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Blue, PlayerRole.Attacker),
			StickShaftTapeIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Red, PlayerRole.Attacker),
			StickShaftTapeIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Blue, PlayerRole.Goalie),
			StickShaftTapeIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Red, PlayerRole.Goalie),
			StickBladeTapeIDBlueAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Blue, PlayerRole.Attacker),
			StickBladeTapeIDRedAttacker = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Red, PlayerRole.Attacker),
			StickBladeTapeIDBlueGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Blue, PlayerRole.Goalie),
			StickBladeTapeIDRedGoalie = SettingsManager.GetTeamRoleItemId(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Red, PlayerRole.Goalie)
		};
	}
}
