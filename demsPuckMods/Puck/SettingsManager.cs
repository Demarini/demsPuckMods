using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x020004B8 RID: 1208
public static class SettingsManager
{
	// Token: 0x1700068C RID: 1676
	// (get) Token: 0x06002B2A RID: 11050 RVA: 0x00070F77 File Offset: 0x0006F177
	public static DebugMode Debug
	{
		get
		{
			return SettingsManager.debug;
		}
	}

	// Token: 0x1700068D RID: 1677
	// (get) Token: 0x06002B2B RID: 11051 RVA: 0x00070F7E File Offset: 0x0006F17E
	public static float CameraAngle
	{
		get
		{
			return SettingsManager.cameraAngle;
		}
	}

	// Token: 0x1700068E RID: 1678
	// (get) Token: 0x06002B2C RID: 11052 RVA: 0x00070F85 File Offset: 0x0006F185
	public static PlayerHandedness Handedness
	{
		get
		{
			return SettingsManager.handedness;
		}
	}

	// Token: 0x1700068F RID: 1679
	// (get) Token: 0x06002B2D RID: 11053 RVA: 0x00070F8C File Offset: 0x0006F18C
	public static PuckSpawnLocation PracticePuckSpawnLocation
	{
		get
		{
			return SettingsManager.practicePuckSpawnLocation;
		}
	}

	// Token: 0x17000690 RID: 1680
	// (get) Token: 0x06002B2E RID: 11054 RVA: 0x00070F93 File Offset: 0x0006F193
	public static bool ShowPuckSilhouette
	{
		get
		{
			return SettingsManager.showPuckSilhouette;
		}
	}

	// Token: 0x17000691 RID: 1681
	// (get) Token: 0x06002B2F RID: 11055 RVA: 0x00070F9A File Offset: 0x0006F19A
	public static bool ShowPuckOutline
	{
		get
		{
			return SettingsManager.showPuckOutline;
		}
	}

	// Token: 0x17000692 RID: 1682
	// (get) Token: 0x06002B30 RID: 11056 RVA: 0x00070FA1 File Offset: 0x0006F1A1
	public static bool ShowPuckElevation
	{
		get
		{
			return SettingsManager.showPuckElevation;
		}
	}

	// Token: 0x17000693 RID: 1683
	// (get) Token: 0x06002B31 RID: 11057 RVA: 0x00070FA8 File Offset: 0x0006F1A8
	public static bool ShowPlayerUsernames
	{
		get
		{
			return SettingsManager.showPlayerUsernames;
		}
	}

	// Token: 0x17000694 RID: 1684
	// (get) Token: 0x06002B32 RID: 11058 RVA: 0x00070FAF File Offset: 0x0006F1AF
	public static float PlayerUsernamesFadeThreshold
	{
		get
		{
			return SettingsManager.playerUsernamesFadeThreshold;
		}
	}

	// Token: 0x17000695 RID: 1685
	// (get) Token: 0x06002B33 RID: 11059 RVA: 0x00070FB6 File Offset: 0x0006F1B6
	public static int MaxMatchmakingPing
	{
		get
		{
			return SettingsManager.maxMatchmakingPing;
		}
	}

	// Token: 0x17000696 RID: 1686
	// (get) Token: 0x06002B34 RID: 11060 RVA: 0x00070FBD File Offset: 0x0006F1BD
	public static NetworkBuffering NetworkBuffering
	{
		get
		{
			return SettingsManager.networkBuffering;
		}
	}

	// Token: 0x17000697 RID: 1687
	// (get) Token: 0x06002B35 RID: 11061 RVA: 0x00070FC4 File Offset: 0x0006F1C4
	public static int PracticeLatency
	{
		get
		{
			return SettingsManager.practiceLatency;
		}
	}

	// Token: 0x17000698 RID: 1688
	// (get) Token: 0x06002B36 RID: 11062 RVA: 0x00070FCB File Offset: 0x0006F1CB
	public static bool FilterChatProfanity
	{
		get
		{
			return SettingsManager.filterChatProfanity;
		}
	}

	// Token: 0x17000699 RID: 1689
	// (get) Token: 0x06002B37 RID: 11063 RVA: 0x00070FD2 File Offset: 0x0006F1D2
	public static Units Units
	{
		get
		{
			return SettingsManager.units;
		}
	}

	// Token: 0x1700069A RID: 1690
	// (get) Token: 0x06002B38 RID: 11064 RVA: 0x00070FD9 File Offset: 0x0006F1D9
	public static bool ShowGameUserInterface
	{
		get
		{
			return SettingsManager.showGameUserInterface;
		}
	}

	// Token: 0x1700069B RID: 1691
	// (get) Token: 0x06002B39 RID: 11065 RVA: 0x00070FE0 File Offset: 0x0006F1E0
	public static bool HideMyIdentity
	{
		get
		{
			return SettingsManager.hideMyIdentity;
		}
	}

	// Token: 0x1700069C RID: 1692
	// (get) Token: 0x06002B3A RID: 11066 RVA: 0x00070FE7 File Offset: 0x0006F1E7
	public static bool HideOthersIdentity
	{
		get
		{
			return SettingsManager.hideOthersIdentity;
		}
	}

	// Token: 0x1700069D RID: 1693
	// (get) Token: 0x06002B3B RID: 11067 RVA: 0x00070FEE File Offset: 0x0006F1EE
	public static bool HideServerIdentity
	{
		get
		{
			return SettingsManager.hideServerIdentity;
		}
	}

	// Token: 0x1700069E RID: 1694
	// (get) Token: 0x06002B3C RID: 11068 RVA: 0x00070FF5 File Offset: 0x0006F1F5
	public static bool HideMyPatreonLevel
	{
		get
		{
			return SettingsManager.hideMyPatreonLevel;
		}
	}

	// Token: 0x1700069F RID: 1695
	// (get) Token: 0x06002B3D RID: 11069 RVA: 0x00070FFC File Offset: 0x0006F1FC
	public static bool HideMyAdminLevel
	{
		get
		{
			return SettingsManager.hideMyAdminLevel;
		}
	}

	// Token: 0x170006A0 RID: 1696
	// (get) Token: 0x06002B3E RID: 11070 RVA: 0x00071003 File Offset: 0x0006F203
	public static bool ShowTeamColorBar
	{
		get
		{
			return SettingsManager.showTeamColorBar;
		}
	}

	// Token: 0x170006A1 RID: 1697
	// (get) Token: 0x06002B3F RID: 11071 RVA: 0x0007100A File Offset: 0x0006F20A
	public static float UserInterfaceScale
	{
		get
		{
			return SettingsManager.userInterfaceScale;
		}
	}

	// Token: 0x170006A2 RID: 1698
	// (get) Token: 0x06002B40 RID: 11072 RVA: 0x00071011 File Offset: 0x0006F211
	public static float ChatOpacity
	{
		get
		{
			return SettingsManager.chatOpacity;
		}
	}

	// Token: 0x170006A3 RID: 1699
	// (get) Token: 0x06002B41 RID: 11073 RVA: 0x00071018 File Offset: 0x0006F218
	public static float ChatScale
	{
		get
		{
			return SettingsManager.chatScale;
		}
	}

	// Token: 0x170006A4 RID: 1700
	// (get) Token: 0x06002B42 RID: 11074 RVA: 0x0007101F File Offset: 0x0006F21F
	public static float MinimapOpacity
	{
		get
		{
			return SettingsManager.minimapOpacity;
		}
	}

	// Token: 0x170006A5 RID: 1701
	// (get) Token: 0x06002B43 RID: 11075 RVA: 0x00071026 File Offset: 0x0006F226
	public static float MinimapBackgroundOpacity
	{
		get
		{
			return SettingsManager.minimapBackgroundOpacity;
		}
	}

	// Token: 0x170006A6 RID: 1702
	// (get) Token: 0x06002B44 RID: 11076 RVA: 0x0007102D File Offset: 0x0006F22D
	public static float MinimapHorizontalPosition
	{
		get
		{
			return SettingsManager.minimapHorizontalPosition;
		}
	}

	// Token: 0x170006A7 RID: 1703
	// (get) Token: 0x06002B45 RID: 11077 RVA: 0x00071034 File Offset: 0x0006F234
	public static float MinimapVerticalPosition
	{
		get
		{
			return SettingsManager.minimapVerticalPosition;
		}
	}

	// Token: 0x170006A8 RID: 1704
	// (get) Token: 0x06002B46 RID: 11078 RVA: 0x0007103B File Offset: 0x0006F23B
	public static float MinimapScale
	{
		get
		{
			return SettingsManager.minimapScale;
		}
	}

	// Token: 0x170006A9 RID: 1705
	// (get) Token: 0x06002B47 RID: 11079 RVA: 0x00071042 File Offset: 0x0006F242
	public static bool ShowMinimapSticks
	{
		get
		{
			return SettingsManager.showMinimapSticks;
		}
	}

	// Token: 0x170006AA RID: 1706
	// (get) Token: 0x06002B48 RID: 11080 RVA: 0x00071049 File Offset: 0x0006F249
	public static bool ShowMinimapPuckElevation
	{
		get
		{
			return SettingsManager.showMinimapPuckElevation;
		}
	}

	// Token: 0x170006AB RID: 1707
	// (get) Token: 0x06002B49 RID: 11081 RVA: 0x00071050 File Offset: 0x0006F250
	public static bool ShowMinimapFallenIndicator
	{
		get
		{
			return SettingsManager.showMinimapFallenIndicator;
		}
	}

	// Token: 0x170006AC RID: 1708
	// (get) Token: 0x06002B4A RID: 11082 RVA: 0x00071057 File Offset: 0x0006F257
	public static float GlobalStickSensitivity
	{
		get
		{
			return SettingsManager.globalStickSensitivity;
		}
	}

	// Token: 0x170006AD RID: 1709
	// (get) Token: 0x06002B4B RID: 11083 RVA: 0x0007105E File Offset: 0x0006F25E
	public static float HorizontalStickSensitivity
	{
		get
		{
			return SettingsManager.horizontalStickSensitivity;
		}
	}

	// Token: 0x170006AE RID: 1710
	// (get) Token: 0x06002B4C RID: 11084 RVA: 0x00071065 File Offset: 0x0006F265
	public static float VerticalStickSensitivity
	{
		get
		{
			return SettingsManager.verticalStickSensitivity;
		}
	}

	// Token: 0x170006AF RID: 1711
	// (get) Token: 0x06002B4D RID: 11085 RVA: 0x0007106C File Offset: 0x0006F26C
	public static float LookSensitivity
	{
		get
		{
			return SettingsManager.lookSensitivity;
		}
	}

	// Token: 0x170006B0 RID: 1712
	// (get) Token: 0x06002B4E RID: 11086 RVA: 0x00071073 File Offset: 0x0006F273
	public static float GlobalVolume
	{
		get
		{
			return SettingsManager.globalVolume;
		}
	}

	// Token: 0x170006B1 RID: 1713
	// (get) Token: 0x06002B4F RID: 11087 RVA: 0x0007107A File Offset: 0x0006F27A
	public static float AmbientVolume
	{
		get
		{
			return SettingsManager.ambientVolume;
		}
	}

	// Token: 0x170006B2 RID: 1714
	// (get) Token: 0x06002B50 RID: 11088 RVA: 0x00071081 File Offset: 0x0006F281
	public static float GameVolume
	{
		get
		{
			return SettingsManager.gameVolume;
		}
	}

	// Token: 0x170006B3 RID: 1715
	// (get) Token: 0x06002B51 RID: 11089 RVA: 0x00071088 File Offset: 0x0006F288
	public static float VoiceVolume
	{
		get
		{
			return SettingsManager.voiceVolume;
		}
	}

	// Token: 0x170006B4 RID: 1716
	// (get) Token: 0x06002B52 RID: 11090 RVA: 0x0007108F File Offset: 0x0006F28F
	public static float UIVolume
	{
		get
		{
			return SettingsManager.uIVolume;
		}
	}

	// Token: 0x170006B5 RID: 1717
	// (get) Token: 0x06002B53 RID: 11091 RVA: 0x00071096 File Offset: 0x0006F296
	public static float MusicVolume
	{
		get
		{
			return SettingsManager.musicVolume;
		}
	}

	// Token: 0x170006B6 RID: 1718
	// (get) Token: 0x06002B54 RID: 11092 RVA: 0x0007109D File Offset: 0x0006F29D
	public static FullScreenMode FullScreenMode
	{
		get
		{
			return SettingsManager.fullScreenMode;
		}
	}

	// Token: 0x170006B7 RID: 1719
	// (get) Token: 0x06002B55 RID: 11093 RVA: 0x000710A4 File Offset: 0x0006F2A4
	public static int DisplayIndex
	{
		get
		{
			return SettingsManager.displayIndex;
		}
	}

	// Token: 0x170006B8 RID: 1720
	// (get) Token: 0x06002B56 RID: 11094 RVA: 0x000710AB File Offset: 0x0006F2AB
	public static int ResolutionIndex
	{
		get
		{
			return SettingsManager.resolutionIndex;
		}
	}

	// Token: 0x170006B9 RID: 1721
	// (get) Token: 0x06002B57 RID: 11095 RVA: 0x000710B2 File Offset: 0x0006F2B2
	public static bool VSync
	{
		get
		{
			return SettingsManager.vSync;
		}
	}

	// Token: 0x170006BA RID: 1722
	// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000710B9 File Offset: 0x0006F2B9
	public static int FpsLimit
	{
		get
		{
			return SettingsManager.fpsLimit;
		}
	}

	// Token: 0x170006BB RID: 1723
	// (get) Token: 0x06002B59 RID: 11097 RVA: 0x000710C0 File Offset: 0x0006F2C0
	public static float Fov
	{
		get
		{
			return SettingsManager.fov;
		}
	}

	// Token: 0x170006BC RID: 1724
	// (get) Token: 0x06002B5A RID: 11098 RVA: 0x000710C7 File Offset: 0x0006F2C7
	public static ApplicationQuality Quality
	{
		get
		{
			return SettingsManager.quality;
		}
	}

	// Token: 0x170006BD RID: 1725
	// (get) Token: 0x06002B5B RID: 11099 RVA: 0x000710CE File Offset: 0x0006F2CE
	public static global::ShadowQuality ShadowQuality
	{
		get
		{
			return SettingsManager.shadowQuality;
		}
	}

	// Token: 0x170006BE RID: 1726
	// (get) Token: 0x06002B5C RID: 11100 RVA: 0x000710D5 File Offset: 0x0006F2D5
	public static bool MotionBlur
	{
		get
		{
			return SettingsManager.motionBlur;
		}
	}

	// Token: 0x170006BF RID: 1727
	// (get) Token: 0x06002B5D RID: 11101 RVA: 0x000710DC File Offset: 0x0006F2DC
	public static PlayerTeam Team
	{
		get
		{
			return SettingsManager.team;
		}
	}

	// Token: 0x170006C0 RID: 1728
	// (get) Token: 0x06002B5E RID: 11102 RVA: 0x000710E3 File Offset: 0x0006F2E3
	public static PlayerRole Role
	{
		get
		{
			return SettingsManager.role;
		}
	}

	// Token: 0x170006C1 RID: 1729
	// (get) Token: 0x06002B5F RID: 11103 RVA: 0x000710EA File Offset: 0x0006F2EA
	public static bool ApplyForBothTeams
	{
		get
		{
			return SettingsManager.applyForBothTeams;
		}
	}

	// Token: 0x170006C2 RID: 1730
	// (get) Token: 0x06002B60 RID: 11104 RVA: 0x000710F1 File Offset: 0x0006F2F1
	public static int FlagID
	{
		get
		{
			return SettingsManager.flagID;
		}
	}

	// Token: 0x170006C3 RID: 1731
	// (get) Token: 0x06002B61 RID: 11105 RVA: 0x000710F8 File Offset: 0x0006F2F8
	public static int MustacheID
	{
		get
		{
			return SettingsManager.mustacheID;
		}
	}

	// Token: 0x170006C4 RID: 1732
	// (get) Token: 0x06002B62 RID: 11106 RVA: 0x000710FF File Offset: 0x0006F2FF
	public static int BeardID
	{
		get
		{
			return SettingsManager.beardID;
		}
	}

	// Token: 0x06002B63 RID: 11107 RVA: 0x00071108 File Offset: 0x0006F308
	public static void Initialize()
	{
		GlobalStateManager.AppearancePreview = new AppearancePreview();
		SettingsManager.debug = SaveManager.GetEnum<DebugMode>("debug", DebugMode.Off);
		SettingsManager.cameraAngle = SaveManager.GetFloat("cameraAngle", 30f);
		SettingsManager.handedness = SaveManager.GetEnum<PlayerHandedness>("handedness", PlayerHandedness.Right);
		SettingsManager.practicePuckSpawnLocation = SaveManager.GetEnum<PuckSpawnLocation>("practicePuckSpawnLocation", PuckSpawnLocation.OnIce);
		SettingsManager.showPuckSilhouette = SaveManager.GetBool("showPuckSilhouette", true);
		SettingsManager.showPuckOutline = SaveManager.GetBool("showPuckOutline", false);
		SettingsManager.showPuckElevation = SaveManager.GetBool("showPuckElevation", true);
		SettingsManager.showPlayerUsernames = SaveManager.GetBool("showPlayerUsernames", false);
		SettingsManager.playerUsernamesFadeThreshold = SaveManager.GetFloat("playerUsernamesFadeThreshold", 1f);
		SettingsManager.maxMatchmakingPing = SaveManager.GetInt("maxMatchmakingPing", 50);
		SettingsManager.networkBuffering = SaveManager.GetEnum<NetworkBuffering>("networkBuffering", NetworkBuffering.Responsive);
		SettingsManager.practiceLatency = SaveManager.GetInt("practiceLatency", 40);
		SettingsManager.filterChatProfanity = SaveManager.GetBool("filterChatProfanity", true);
		SettingsManager.units = SaveManager.GetEnum<Units>("units", Units.Metric);
		SettingsManager.showGameUserInterface = SaveManager.GetBool("showGameUserInterface", true);
		SettingsManager.hideMyIdentity = SaveManager.GetBool("hideMyIdentity", false);
		SettingsManager.hideOthersIdentity = SaveManager.GetBool("hideOthersIdentity", false);
		SettingsManager.hideServerIdentity = SaveManager.GetBool("hideServerIdentity", false);
		SettingsManager.hideMyPatreonLevel = SaveManager.GetBool("hideMyPatreonLevel", false);
		SettingsManager.hideMyAdminLevel = SaveManager.GetBool("hideMyAdminLevel", false);
		SettingsManager.showTeamColorBar = SaveManager.GetBool("showTeamColorBar", true);
		SettingsManager.userInterfaceScale = SaveManager.GetFloat("userInterfaceScale", 1f);
		SettingsManager.chatOpacity = SaveManager.GetFloat("chatOpacity", 1f);
		SettingsManager.chatScale = SaveManager.GetFloat("chatScale", 1f);
		SettingsManager.minimapOpacity = SaveManager.GetFloat("minimapOpacity", 1f);
		SettingsManager.minimapBackgroundOpacity = SaveManager.GetFloat("minimapBackgroundOpacity", 1f);
		SettingsManager.minimapHorizontalPosition = SaveManager.GetFloat("minimapHorizontalPosition", 100f);
		SettingsManager.minimapVerticalPosition = SaveManager.GetFloat("minimapVerticalPosition", 0f);
		SettingsManager.minimapScale = SaveManager.GetFloat("minimapScale", 1f);
		SettingsManager.showMinimapSticks = SaveManager.GetBool("showMinimapSticks", true);
		SettingsManager.showMinimapPuckElevation = SaveManager.GetBool("showMinimapPuckElevation", true);
		SettingsManager.showMinimapFallenIndicator = SaveManager.GetBool("showMinimapFallenIndicator", true);
		SettingsManager.globalStickSensitivity = SaveManager.GetFloat("globalStickSensitivity", 0.2f);
		SettingsManager.horizontalStickSensitivity = SaveManager.GetFloat("horizontalStickSensitivity", 1f);
		SettingsManager.verticalStickSensitivity = SaveManager.GetFloat("verticalStickSensitivity", 1f);
		SettingsManager.lookSensitivity = SaveManager.GetFloat("lookSensitivity", 0.2f);
		SettingsManager.globalVolume = SaveManager.GetFloat("globalVolume", 0.5f);
		SettingsManager.ambientVolume = SaveManager.GetFloat("ambientVolume", 1f);
		SettingsManager.gameVolume = SaveManager.GetFloat("gameVolume", 1f);
		SettingsManager.voiceVolume = SaveManager.GetFloat("voiceVolume", 1f);
		SettingsManager.uIVolume = SaveManager.GetFloat("uiVolume", 1f);
		SettingsManager.musicVolume = SaveManager.GetFloat("musicVolume", 1f);
		SettingsManager.fullScreenMode = SaveManager.GetEnum<FullScreenMode>("fullScreenMode", FullScreenMode.FullScreenWindow);
		SettingsManager.displayIndex = SaveManager.GetInt("displayIndex", 0);
		SettingsManager.resolutionIndex = SaveManager.GetInt("resolutionIndex", -1);
		SettingsManager.vSync = SaveManager.GetBool("vSync", false);
		SettingsManager.fpsLimit = SaveManager.GetInt("fpsLimit", 240);
		SettingsManager.fov = SaveManager.GetFloat("fov", 100f);
		SettingsManager.quality = SaveManager.GetEnum<ApplicationQuality>("quality", ApplicationQuality.High);
		SettingsManager.shadowQuality = SaveManager.GetEnum<global::ShadowQuality>("shadowQuality", global::ShadowQuality.High);
		SettingsManager.motionBlur = SaveManager.GetBool("motionBlur", true);
		SettingsManager.team = SaveManager.GetEnum<PlayerTeam>("team", PlayerTeam.Blue);
		SettingsManager.role = SaveManager.GetEnum<PlayerRole>("role", PlayerRole.Attacker);
		SettingsManager.applyForBothTeams = SaveManager.GetBool("applyForBothTeams", false);
		SettingsManager.flagID = SaveManager.GetInt("flagID", -1);
		SettingsManager.mustacheID = SaveManager.GetInt("mustacheID", -1);
		SettingsManager.beardID = SaveManager.GetInt("beardID", -1);
		SettingsManager.LoadTeamRoleItemIds();
		SettingsManager.eventListener.Subscribe<SettingsResetRequested>(new Action<SettingsResetRequested>(SettingsManager.OnSettingsResetRequested));
		SettingsManager.AddSettingsEventListeners();
		SettingsManager.AddAppearanceEventListeners();
		InputManager.Debug1Action.performed += SettingsManager.OnDebug1ActionPerformed;
	}

	// Token: 0x06002B64 RID: 11108 RVA: 0x00071544 File Offset: 0x0006F744
	public static void Dispose()
	{
		InputManager.Debug1Action.performed -= SettingsManager.OnDebug1ActionPerformed;
		SettingsManager.eventListener.Dispose();
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x00071568 File Offset: 0x0006F768
	public static void ResetToDefault()
	{
		SettingsManager.UpdateDebug(DebugMode.Off);
		SettingsManager.UpdateCameraAngle(30f);
		SettingsManager.UpdateHandedness(PlayerHandedness.Right);
		SettingsManager.UpdatePracticePuckSpawnLocation(PuckSpawnLocation.OnIce);
		SettingsManager.UpdateShowPuckSilhouette(true);
		SettingsManager.UpdateShowPuckOutline(false);
		SettingsManager.UpdateShowPuckElevation(true);
		SettingsManager.UpdateShowPlayerUsernames(false);
		SettingsManager.UpdatePlayerUsernamesFadeThreshold(1f);
		SettingsManager.UpdateMaxMatchmakingPing(50);
		SettingsManager.UpdateNetworkBuffering(NetworkBuffering.Responsive);
		SettingsManager.UpdatePracticeLatency(40);
		SettingsManager.UpdateFilterChatProfanity(true);
		SettingsManager.UpdateUnits(Units.Metric);
		SettingsManager.UpdateShowGameUserInterface(true);
		SettingsManager.UpdateHideMyIdentity(false);
		SettingsManager.UpdateHideOthersIdentity(false);
		SettingsManager.UpdateHideServerIdentity(false);
		SettingsManager.UpdateHideMyPatreonLevel(false);
		SettingsManager.UpdateHideMyAdminLevel(false);
		SettingsManager.UpdateShowTeamColorBar(true);
		SettingsManager.UpdateUserInterfaceScale(1f);
		SettingsManager.UpdateChatOpacity(1f);
		SettingsManager.UpdateChatScale(1f);
		SettingsManager.UpdateMinimapOpacity(1f);
		SettingsManager.UpdateMinimapBackgroundOpacity(1f);
		SettingsManager.UpdateMinimapHorizontalPosition(100f);
		SettingsManager.UpdateMinimapVerticalPosition(0f);
		SettingsManager.UpdateMinimapScale(1f);
		SettingsManager.UpdateShowMinimapSticks(true);
		SettingsManager.UpdateShowMinimapPuckElevation(true);
		SettingsManager.UpdateShowMinimapFallenIndicator(true);
		SettingsManager.UpdateGlobalStickSensitivity(0.2f);
		SettingsManager.UpdateHorizontalStickSensitivity(1f);
		SettingsManager.UpdateVerticalStickSensitivity(1f);
		SettingsManager.UpdateLookSensitivity(0.2f);
		SettingsManager.UpdateGlobalVolume(0.5f);
		SettingsManager.UpdateAmbientVolume(1f);
		SettingsManager.UpdateGameVolume(1f);
		SettingsManager.UpdateVoiceVolume(1f);
		SettingsManager.UpdateUIVolume(1f);
		SettingsManager.UpdateMusicVolume(1f);
		SettingsManager.UpdateFullScreenMode(FullScreenMode.FullScreenWindow);
		SettingsManager.UpdateDisplayIndex(0);
		SettingsManager.UpdateResolutionIndex(-1);
		SettingsManager.UpdateVSync(false);
		SettingsManager.UpdateFpsLimit(240);
		SettingsManager.UpdateFov(100f);
		SettingsManager.UpdateQuality(ApplicationQuality.High);
		SettingsManager.UpdateShadowQuality(global::ShadowQuality.High);
		SettingsManager.UpdateMotionBlur(true);
		SettingsManager.UpdateTeam(PlayerTeam.Blue);
		SettingsManager.UpdateRole(PlayerRole.Attacker);
		SettingsManager.UpdateApplyForBothTeams(false);
		SettingsManager.UpdateFlagID(-1);
		SettingsManager.UpdateMustacheID(-1);
		SettingsManager.UpdateBeardID(-1);
		SettingsManager.ResetTeamRoleItemIds();
	}

	// Token: 0x06002B66 RID: 11110 RVA: 0x0007172C File Offset: 0x0006F92C
	private static void ApplySetting<TValue, TEvent>(ref TValue field, TValue value, string key, Action<string, TValue> save, Func<TValue, TValue, TEvent> createChanged)
	{
		if (EqualityComparer<!!0>.Default.Equals(field, value))
		{
			return;
		}
		TValue arg = field;
		field = value;
		save(key, value);
		EventManager.Trigger<TEvent>(createChanged(arg, value));
		EventManager.Trigger<SettingChanged>(new SettingChanged(key));
	}

	// Token: 0x06002B67 RID: 11111 RVA: 0x0007177C File Offset: 0x0006F97C
	public static int GetTeamRoleItemId(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role)
	{
		int result;
		if (!SettingsManager.teamRoleItemIds.TryGetValue(new ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole>(slot, team, role), out result))
		{
			return -1;
		}
		return result;
	}

	// Token: 0x06002B68 RID: 11112 RVA: 0x000717A4 File Offset: 0x0006F9A4
	private static void LoadTeamRoleItemIds()
	{
		SettingsManager.teamRoleItemIds.Clear();
		foreach (ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole> valueTuple in SettingsManager.GetTeamRoleItemKeys())
		{
			TeamRoleItemSlot item = valueTuple.Item1;
			PlayerTeam item2 = valueTuple.Item2;
			PlayerRole item3 = valueTuple.Item3;
			SettingsManager.teamRoleItemIds[new ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole>(item, item2, item3)] = SaveManager.GetInt(SettingsManager.GetTeamRoleItemSaveKey(item, item2, item3), SettingsManager.GetDefaultTeamRoleItemId(item, item2, item3));
		}
	}

	// Token: 0x06002B69 RID: 11113 RVA: 0x00071830 File Offset: 0x0006FA30
	private static void ResetTeamRoleItemIds()
	{
		foreach (ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole> valueTuple in SettingsManager.GetTeamRoleItemKeys())
		{
			TeamRoleItemSlot item = valueTuple.Item1;
			PlayerTeam item2 = valueTuple.Item2;
			PlayerRole item3 = valueTuple.Item3;
			SettingsManager.UpdateTeamRoleItemId(item, item2, item3, SettingsManager.GetDefaultTeamRoleItemId(item, item2, item3));
		}
	}

	// Token: 0x06002B6A RID: 11114 RVA: 0x00071898 File Offset: 0x0006FA98
	[return: TupleElementNames(new string[]
	{
		"Slot",
		"Team",
		"Role"
	})]
	private static IEnumerable<ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole>> GetTeamRoleItemKeys()
	{
		foreach (object obj in Enum.GetValues(typeof(TeamRoleItemSlot)))
		{
			TeamRoleItemSlot slot = (TeamRoleItemSlot)obj;
			foreach (PlayerTeam team in new PlayerTeam[]
			{
				PlayerTeam.Blue,
				PlayerTeam.Red
			})
			{
				foreach (PlayerRole item in new PlayerRole[]
				{
					PlayerRole.Attacker,
					PlayerRole.Goalie
				})
				{
					yield return new ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole>(slot, team, item);
				}
				PlayerRole[] array2 = null;
			}
			PlayerTeam[] array = null;
		}
		IEnumerator enumerator = null;
		yield break;
		yield break;
	}

	// Token: 0x06002B6B RID: 11115 RVA: 0x000718A4 File Offset: 0x0006FAA4
	private static void UpdateTeamRoleItemId(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role, int value)
	{
		int num;
		if (!SettingsManager.teamRoleItemIds.TryGetValue(new ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole>(slot, team, role), out num) || num == value)
		{
			return;
		}
		SettingsManager.teamRoleItemIds[new ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole>(slot, team, role)] = value;
		string teamRoleItemSaveKey = SettingsManager.GetTeamRoleItemSaveKey(slot, team, role);
		SaveManager.SetInt(teamRoleItemSaveKey, value);
		SettingsManager.TriggerTeamRoleItemIdChanged(slot, team, role, num, value);
		EventManager.Trigger<SettingChanged>(new SettingChanged(teamRoleItemSaveKey));
	}

	// Token: 0x06002B6C RID: 11116 RVA: 0x00071904 File Offset: 0x0006FB04
	private static void TriggerTeamRoleItemIdChanged(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role, int oldValue, int newValue)
	{
		switch (slot)
		{
		case TeamRoleItemSlot.Headgear:
			EventManager.Trigger<HeadgearIDChanged>(new HeadgearIDChanged(team, role, oldValue, newValue));
			return;
		case TeamRoleItemSlot.Jersey:
			EventManager.Trigger<JerseyIDChanged>(new JerseyIDChanged(team, role, oldValue, newValue));
			return;
		case TeamRoleItemSlot.StickSkin:
			EventManager.Trigger<StickSkinIDChanged>(new StickSkinIDChanged(team, role, oldValue, newValue));
			return;
		case TeamRoleItemSlot.StickShaftTape:
			EventManager.Trigger<StickShaftTapeIDChanged>(new StickShaftTapeIDChanged(team, role, oldValue, newValue));
			return;
		case TeamRoleItemSlot.StickBladeTape:
			EventManager.Trigger<StickBladeTapeIDChanged>(new StickBladeTapeIDChanged(team, role, oldValue, newValue));
			return;
		default:
			return;
		}
	}

	// Token: 0x06002B6D RID: 11117 RVA: 0x0007197C File Offset: 0x0006FB7C
	private static string GetTeamRoleItemSaveKey(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role)
	{
		string text;
		switch (slot)
		{
		case TeamRoleItemSlot.Headgear:
			text = "headgearID";
			break;
		case TeamRoleItemSlot.Jersey:
			text = "jerseyID";
			break;
		case TeamRoleItemSlot.StickSkin:
			text = "stickSkinID";
			break;
		case TeamRoleItemSlot.StickShaftTape:
			text = "stickShaftTapeID";
			break;
		default:
			text = "stickBladeTapeID";
			break;
		}
		string arg = text;
		return string.Format("{0}{1}{2}", arg, team, role);
	}

	// Token: 0x06002B6E RID: 11118 RVA: 0x000719E0 File Offset: 0x0006FBE0
	private static int GetDefaultTeamRoleItemId(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role)
	{
		switch (slot)
		{
		case TeamRoleItemSlot.Headgear:
			if (team != PlayerTeam.Blue)
			{
				if (team == PlayerTeam.Red)
				{
					if (role == PlayerRole.Attacker)
					{
						return 513;
					}
					if (role == PlayerRole.Goalie)
					{
						return 527;
					}
				}
			}
			else
			{
				if (role == PlayerRole.Attacker)
				{
					return 513;
				}
				if (role == PlayerRole.Goalie)
				{
					return 527;
				}
			}
			break;
		case TeamRoleItemSlot.Jersey:
			if (team != PlayerTeam.Blue)
			{
				if (team == PlayerTeam.Red)
				{
					if (role == PlayerRole.Attacker)
					{
						return 2048;
					}
					if (role == PlayerRole.Goalie)
					{
						return 2048;
					}
				}
			}
			else
			{
				if (role == PlayerRole.Attacker)
				{
					return 2048;
				}
				if (role == PlayerRole.Goalie)
				{
					return 2048;
				}
			}
			break;
		case TeamRoleItemSlot.StickSkin:
			if (team != PlayerTeam.Blue)
			{
				if (team == PlayerTeam.Red)
				{
					if (role == PlayerRole.Attacker)
					{
						return 2621;
					}
					if (role == PlayerRole.Goalie)
					{
						return 2621;
					}
				}
			}
			else
			{
				if (role == PlayerRole.Attacker)
				{
					return 2621;
				}
				if (role == PlayerRole.Goalie)
				{
					return 2621;
				}
			}
			break;
		case TeamRoleItemSlot.StickShaftTape:
			if (team != PlayerTeam.Blue)
			{
				if (team == PlayerTeam.Red)
				{
					if (role == PlayerRole.Attacker)
					{
						return -1;
					}
					if (role == PlayerRole.Goalie)
					{
						return -1;
					}
				}
			}
			else
			{
				if (role == PlayerRole.Attacker)
				{
					return -1;
				}
				if (role == PlayerRole.Goalie)
				{
					return -1;
				}
			}
			break;
		case TeamRoleItemSlot.StickBladeTape:
			if (team != PlayerTeam.Blue)
			{
				if (team == PlayerTeam.Red)
				{
					if (role == PlayerRole.Attacker)
					{
						return -1;
					}
					if (role == PlayerRole.Goalie)
					{
						return -1;
					}
				}
			}
			else
			{
				if (role == PlayerRole.Attacker)
				{
					return -1;
				}
				if (role == PlayerRole.Goalie)
				{
					return -1;
				}
			}
			break;
		}
		return -1;
	}

	// Token: 0x06002B6F RID: 11119 RVA: 0x00071B8E File Offset: 0x0006FD8E
	private static void UpdateDebug(DebugMode value)
	{
		SettingsManager.ApplySetting<DebugMode, DebugChanged>(ref SettingsManager.debug, value, "debug", new Action<string, DebugMode>(SaveManager.SetEnum<DebugMode>), (DebugMode oldValue, DebugMode newValue) => new DebugChanged(oldValue, newValue));
	}

	// Token: 0x06002B70 RID: 11120 RVA: 0x00071BCB File Offset: 0x0006FDCB
	private static void UpdateCameraAngle(float value)
	{
		SettingsManager.ApplySetting<float, CameraAngleChanged>(ref SettingsManager.cameraAngle, value, "cameraAngle", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new CameraAngleChanged(oldValue, newValue));
	}

	// Token: 0x06002B71 RID: 11121 RVA: 0x00071C08 File Offset: 0x0006FE08
	private static void UpdateHandedness(PlayerHandedness value)
	{
		SettingsManager.ApplySetting<PlayerHandedness, HandednessChanged>(ref SettingsManager.handedness, value, "handedness", new Action<string, PlayerHandedness>(SaveManager.SetEnum<PlayerHandedness>), (PlayerHandedness oldValue, PlayerHandedness newValue) => new HandednessChanged(oldValue, newValue));
	}

	// Token: 0x06002B72 RID: 11122 RVA: 0x00071C45 File Offset: 0x0006FE45
	private static void UpdatePracticePuckSpawnLocation(PuckSpawnLocation value)
	{
		SettingsManager.ApplySetting<PuckSpawnLocation, PracticePuckSpawnLocationChanged>(ref SettingsManager.practicePuckSpawnLocation, value, "practicePuckSpawnLocation", new Action<string, PuckSpawnLocation>(SaveManager.SetEnum<PuckSpawnLocation>), (PuckSpawnLocation oldValue, PuckSpawnLocation newValue) => new PracticePuckSpawnLocationChanged(oldValue, newValue));
	}

	// Token: 0x06002B73 RID: 11123 RVA: 0x00071C82 File Offset: 0x0006FE82
	private static void UpdateShowPuckSilhouette(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowPuckSilhouetteChanged>(ref SettingsManager.showPuckSilhouette, value, "showPuckSilhouette", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowPuckSilhouetteChanged(oldValue, newValue));
	}

	// Token: 0x06002B74 RID: 11124 RVA: 0x00071CBF File Offset: 0x0006FEBF
	private static void UpdateShowPuckOutline(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowPuckOutlineChanged>(ref SettingsManager.showPuckOutline, value, "showPuckOutline", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowPuckOutlineChanged(oldValue, newValue));
	}

	// Token: 0x06002B75 RID: 11125 RVA: 0x00071CFC File Offset: 0x0006FEFC
	private static void UpdateShowPuckElevation(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowPuckElevationChanged>(ref SettingsManager.showPuckElevation, value, "showPuckElevation", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowPuckElevationChanged(oldValue, newValue));
	}

	// Token: 0x06002B76 RID: 11126 RVA: 0x00071D39 File Offset: 0x0006FF39
	private static void UpdateShowMinimapSticks(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowMinimapSticksChanged>(ref SettingsManager.showMinimapSticks, value, "showMinimapSticks", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowMinimapSticksChanged(oldValue, newValue));
	}

	// Token: 0x06002B77 RID: 11127 RVA: 0x00071D76 File Offset: 0x0006FF76
	private static void UpdateShowMinimapPuckElevation(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowMinimapPuckElevationChanged>(ref SettingsManager.showMinimapPuckElevation, value, "showMinimapPuckElevation", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowMinimapPuckElevationChanged(oldValue, newValue));
	}

	// Token: 0x06002B78 RID: 11128 RVA: 0x00071DB3 File Offset: 0x0006FFB3
	private static void UpdateShowMinimapFallenIndicator(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowMinimapFallenIndicatorChanged>(ref SettingsManager.showMinimapFallenIndicator, value, "showMinimapFallenIndicator", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowMinimapFallenIndicatorChanged(oldValue, newValue));
	}

	// Token: 0x06002B79 RID: 11129 RVA: 0x00071DF0 File Offset: 0x0006FFF0
	private static void UpdateShowPlayerUsernames(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowPlayerUsernamesChanged>(ref SettingsManager.showPlayerUsernames, value, "showPlayerUsernames", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowPlayerUsernamesChanged(oldValue, newValue));
	}

	// Token: 0x06002B7A RID: 11130 RVA: 0x00071E2D File Offset: 0x0007002D
	private static void UpdatePlayerUsernamesFadeThreshold(float value)
	{
		SettingsManager.ApplySetting<float, PlayerUsernamesFadeThresholdChanged>(ref SettingsManager.playerUsernamesFadeThreshold, value, "playerUsernamesFadeThreshold", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new PlayerUsernamesFadeThresholdChanged(oldValue, newValue));
	}

	// Token: 0x06002B7B RID: 11131 RVA: 0x00071E6A File Offset: 0x0007006A
	private static void UpdateMaxMatchmakingPing(int value)
	{
		SettingsManager.ApplySetting<int, MaxMatchmakingPingChanged>(ref SettingsManager.maxMatchmakingPing, value, "maxMatchmakingPing", new Action<string, int>(SaveManager.SetInt), (int oldValue, int newValue) => new MaxMatchmakingPingChanged(oldValue, newValue));
	}

	// Token: 0x06002B7C RID: 11132 RVA: 0x00071EA7 File Offset: 0x000700A7
	private static void UpdateNetworkBuffering(NetworkBuffering value)
	{
		SettingsManager.ApplySetting<NetworkBuffering, NetworkBufferingChanged>(ref SettingsManager.networkBuffering, value, "networkBuffering", new Action<string, NetworkBuffering>(SaveManager.SetEnum<NetworkBuffering>), (NetworkBuffering oldValue, NetworkBuffering newValue) => new NetworkBufferingChanged(oldValue, newValue));
	}

	// Token: 0x06002B7D RID: 11133 RVA: 0x00071EE4 File Offset: 0x000700E4
	private static void UpdatePracticeLatency(int value)
	{
		SettingsManager.ApplySetting<int, PracticeLatencyChanged>(ref SettingsManager.practiceLatency, value, "practiceLatency", new Action<string, int>(SaveManager.SetInt), (int oldValue, int newValue) => new PracticeLatencyChanged(oldValue, newValue));
	}

	// Token: 0x06002B7E RID: 11134 RVA: 0x00071F21 File Offset: 0x00070121
	private static void UpdateFilterChatProfanity(bool value)
	{
		SettingsManager.ApplySetting<bool, FilterChatProfanityChanged>(ref SettingsManager.filterChatProfanity, value, "filterChatProfanity", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new FilterChatProfanityChanged(oldValue, newValue));
	}

	// Token: 0x06002B7F RID: 11135 RVA: 0x00071F5E File Offset: 0x0007015E
	private static void UpdateUnits(Units value)
	{
		SettingsManager.ApplySetting<Units, UnitsChanged>(ref SettingsManager.units, value, "units", new Action<string, Units>(SaveManager.SetEnum<Units>), (Units oldValue, Units newValue) => new UnitsChanged(oldValue, newValue));
	}

	// Token: 0x06002B80 RID: 11136 RVA: 0x00071F9B File Offset: 0x0007019B
	private static void UpdateShowGameUserInterface(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowGameUserInterfaceChanged>(ref SettingsManager.showGameUserInterface, value, "showGameUserInterface", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowGameUserInterfaceChanged(oldValue, newValue));
	}

	// Token: 0x06002B81 RID: 11137 RVA: 0x00071FD8 File Offset: 0x000701D8
	private static void UpdateHideMyIdentity(bool value)
	{
		SettingsManager.ApplySetting<bool, HideMyIdentityChanged>(ref SettingsManager.hideMyIdentity, value, "hideMyIdentity", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new HideMyIdentityChanged(oldValue, newValue));
	}

	// Token: 0x06002B82 RID: 11138 RVA: 0x00072015 File Offset: 0x00070215
	private static void UpdateHideOthersIdentity(bool value)
	{
		SettingsManager.ApplySetting<bool, HideOthersIdentityChanged>(ref SettingsManager.hideOthersIdentity, value, "hideOthersIdentity", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new HideOthersIdentityChanged(oldValue, newValue));
	}

	// Token: 0x06002B83 RID: 11139 RVA: 0x00072052 File Offset: 0x00070252
	private static void UpdateHideServerIdentity(bool value)
	{
		SettingsManager.ApplySetting<bool, HideServerIdentityChanged>(ref SettingsManager.hideServerIdentity, value, "hideServerIdentity", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new HideServerIdentityChanged(oldValue, newValue));
	}

	// Token: 0x06002B84 RID: 11140 RVA: 0x0007208F File Offset: 0x0007028F
	private static void UpdateHideMyPatreonLevel(bool value)
	{
		SettingsManager.ApplySetting<bool, HideMyPatreonLevelChanged>(ref SettingsManager.hideMyPatreonLevel, value, "hideMyPatreonLevel", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new HideMyPatreonLevelChanged(oldValue, newValue));
	}

	// Token: 0x06002B85 RID: 11141 RVA: 0x000720CC File Offset: 0x000702CC
	private static void UpdateHideMyAdminLevel(bool value)
	{
		SettingsManager.ApplySetting<bool, HideMyAdminLevelChanged>(ref SettingsManager.hideMyAdminLevel, value, "hideMyAdminLevel", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new HideMyAdminLevelChanged(oldValue, newValue));
	}

	// Token: 0x06002B86 RID: 11142 RVA: 0x00072109 File Offset: 0x00070309
	private static void UpdateShowTeamColorBar(bool value)
	{
		SettingsManager.ApplySetting<bool, ShowTeamColorBarChanged>(ref SettingsManager.showTeamColorBar, value, "showTeamColorBar", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ShowTeamColorBarChanged(oldValue, newValue));
	}

	// Token: 0x06002B87 RID: 11143 RVA: 0x00072146 File Offset: 0x00070346
	private static void UpdateUserInterfaceScale(float value)
	{
		SettingsManager.ApplySetting<float, UserInterfaceScaleChanged>(ref SettingsManager.userInterfaceScale, value, "userInterfaceScale", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new UserInterfaceScaleChanged(oldValue, newValue));
	}

	// Token: 0x06002B88 RID: 11144 RVA: 0x00072183 File Offset: 0x00070383
	private static void UpdateChatOpacity(float value)
	{
		SettingsManager.ApplySetting<float, ChatOpacityChanged>(ref SettingsManager.chatOpacity, value, "chatOpacity", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new ChatOpacityChanged(oldValue, newValue));
	}

	// Token: 0x06002B89 RID: 11145 RVA: 0x000721C0 File Offset: 0x000703C0
	private static void UpdateChatScale(float value)
	{
		SettingsManager.ApplySetting<float, ChatScaleChanged>(ref SettingsManager.chatScale, value, "chatScale", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new ChatScaleChanged(oldValue, newValue));
	}

	// Token: 0x06002B8A RID: 11146 RVA: 0x000721FD File Offset: 0x000703FD
	private static void UpdateMinimapOpacity(float value)
	{
		SettingsManager.ApplySetting<float, MinimapOpacityChanged>(ref SettingsManager.minimapOpacity, value, "minimapOpacity", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new MinimapOpacityChanged(oldValue, newValue));
	}

	// Token: 0x06002B8B RID: 11147 RVA: 0x0007223A File Offset: 0x0007043A
	private static void UpdateMinimapBackgroundOpacity(float value)
	{
		SettingsManager.ApplySetting<float, MinimapBackgroundOpacityChanged>(ref SettingsManager.minimapBackgroundOpacity, value, "minimapBackgroundOpacity", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new MinimapBackgroundOpacityChanged(oldValue, newValue));
	}

	// Token: 0x06002B8C RID: 11148 RVA: 0x00072277 File Offset: 0x00070477
	private static void UpdateMinimapHorizontalPosition(float value)
	{
		SettingsManager.ApplySetting<float, MinimapHorizontalPositionChanged>(ref SettingsManager.minimapHorizontalPosition, value, "minimapHorizontalPosition", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new MinimapHorizontalPositionChanged(oldValue, newValue));
	}

	// Token: 0x06002B8D RID: 11149 RVA: 0x000722B4 File Offset: 0x000704B4
	private static void UpdateMinimapVerticalPosition(float value)
	{
		SettingsManager.ApplySetting<float, MinimapVerticalPositionChanged>(ref SettingsManager.minimapVerticalPosition, value, "minimapVerticalPosition", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new MinimapVerticalPositionChanged(oldValue, newValue));
	}

	// Token: 0x06002B8E RID: 11150 RVA: 0x000722F1 File Offset: 0x000704F1
	private static void UpdateMinimapScale(float value)
	{
		SettingsManager.ApplySetting<float, MinimapScaleChanged>(ref SettingsManager.minimapScale, value, "minimapScale", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new MinimapScaleChanged(oldValue, newValue));
	}

	// Token: 0x06002B8F RID: 11151 RVA: 0x0007232E File Offset: 0x0007052E
	private static void UpdateGlobalStickSensitivity(float value)
	{
		SettingsManager.ApplySetting<float, GlobalStickSensitivityChanged>(ref SettingsManager.globalStickSensitivity, value, "globalStickSensitivity", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new GlobalStickSensitivityChanged(oldValue, newValue));
	}

	// Token: 0x06002B90 RID: 11152 RVA: 0x0007236B File Offset: 0x0007056B
	private static void UpdateHorizontalStickSensitivity(float value)
	{
		SettingsManager.ApplySetting<float, HorizontalStickSensitivityChanged>(ref SettingsManager.horizontalStickSensitivity, value, "horizontalStickSensitivity", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new HorizontalStickSensitivityChanged(oldValue, newValue));
	}

	// Token: 0x06002B91 RID: 11153 RVA: 0x000723A8 File Offset: 0x000705A8
	private static void UpdateVerticalStickSensitivity(float value)
	{
		SettingsManager.ApplySetting<float, VerticalStickSensitivityChanged>(ref SettingsManager.verticalStickSensitivity, value, "verticalStickSensitivity", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new VerticalStickSensitivityChanged(oldValue, newValue));
	}

	// Token: 0x06002B92 RID: 11154 RVA: 0x000723E5 File Offset: 0x000705E5
	private static void UpdateLookSensitivity(float value)
	{
		SettingsManager.ApplySetting<float, LookSensitivityChanged>(ref SettingsManager.lookSensitivity, value, "lookSensitivity", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new LookSensitivityChanged(oldValue, newValue));
	}

	// Token: 0x06002B93 RID: 11155 RVA: 0x00072422 File Offset: 0x00070622
	private static void UpdateGlobalVolume(float value)
	{
		SettingsManager.ApplySetting<float, GlobalVolumeChanged>(ref SettingsManager.globalVolume, value, "globalVolume", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new GlobalVolumeChanged(oldValue, newValue));
	}

	// Token: 0x06002B94 RID: 11156 RVA: 0x0007245F File Offset: 0x0007065F
	private static void UpdateAmbientVolume(float value)
	{
		SettingsManager.ApplySetting<float, AmbientVolumeChanged>(ref SettingsManager.ambientVolume, value, "ambientVolume", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new AmbientVolumeChanged(oldValue, newValue));
	}

	// Token: 0x06002B95 RID: 11157 RVA: 0x0007249C File Offset: 0x0007069C
	private static void UpdateGameVolume(float value)
	{
		SettingsManager.ApplySetting<float, GameVolumeChanged>(ref SettingsManager.gameVolume, value, "gameVolume", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new GameVolumeChanged(oldValue, newValue));
	}

	// Token: 0x06002B96 RID: 11158 RVA: 0x000724D9 File Offset: 0x000706D9
	private static void UpdateVoiceVolume(float value)
	{
		SettingsManager.ApplySetting<float, VoiceVolumeChanged>(ref SettingsManager.voiceVolume, value, "voiceVolume", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new VoiceVolumeChanged(oldValue, newValue));
	}

	// Token: 0x06002B97 RID: 11159 RVA: 0x00072516 File Offset: 0x00070716
	private static void UpdateUIVolume(float value)
	{
		SettingsManager.ApplySetting<float, UIVolumeChanged>(ref SettingsManager.uIVolume, value, "uiVolume", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new UIVolumeChanged(oldValue, newValue));
	}

	// Token: 0x06002B98 RID: 11160 RVA: 0x00072553 File Offset: 0x00070753
	private static void UpdateMusicVolume(float value)
	{
		SettingsManager.ApplySetting<float, MusicVolumeChanged>(ref SettingsManager.musicVolume, value, "musicVolume", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new MusicVolumeChanged(oldValue, newValue));
	}

	// Token: 0x06002B99 RID: 11161 RVA: 0x00072590 File Offset: 0x00070790
	private static void UpdateFullScreenMode(FullScreenMode value)
	{
		SettingsManager.ApplySetting<FullScreenMode, FullScreenModeChanged>(ref SettingsManager.fullScreenMode, value, "fullScreenMode", new Action<string, FullScreenMode>(SaveManager.SetEnum<FullScreenMode>), (FullScreenMode oldValue, FullScreenMode newValue) => new FullScreenModeChanged(oldValue, newValue));
	}

	// Token: 0x06002B9A RID: 11162 RVA: 0x000725CD File Offset: 0x000707CD
	private static void UpdateDisplayIndex(int value)
	{
		SettingsManager.ApplySetting<int, DisplayIndexChanged>(ref SettingsManager.displayIndex, value, "displayIndex", new Action<string, int>(SaveManager.SetInt), (int oldValue, int newValue) => new DisplayIndexChanged(oldValue, newValue));
	}

	// Token: 0x06002B9B RID: 11163 RVA: 0x0007260A File Offset: 0x0007080A
	private static void UpdateResolutionIndex(int value)
	{
		SettingsManager.ApplySetting<int, ResolutionIndexChanged>(ref SettingsManager.resolutionIndex, value, "resolutionIndex", new Action<string, int>(SaveManager.SetInt), (int oldValue, int newValue) => new ResolutionIndexChanged(oldValue, newValue));
	}

	// Token: 0x06002B9C RID: 11164 RVA: 0x00072647 File Offset: 0x00070847
	private static void UpdateVSync(bool value)
	{
		SettingsManager.ApplySetting<bool, VSyncChanged>(ref SettingsManager.vSync, value, "vSync", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new VSyncChanged(oldValue, newValue));
	}

	// Token: 0x06002B9D RID: 11165 RVA: 0x00072684 File Offset: 0x00070884
	private static void UpdateFpsLimit(int value)
	{
		SettingsManager.ApplySetting<int, FpsLimitChanged>(ref SettingsManager.fpsLimit, value, "fpsLimit", new Action<string, int>(SaveManager.SetInt), (int oldValue, int newValue) => new FpsLimitChanged(oldValue, newValue));
	}

	// Token: 0x06002B9E RID: 11166 RVA: 0x000726C1 File Offset: 0x000708C1
	private static void UpdateFov(float value)
	{
		SettingsManager.ApplySetting<float, FovChanged>(ref SettingsManager.fov, value, "fov", new Action<string, float>(SaveManager.SetFloat), (float oldValue, float newValue) => new FovChanged(oldValue, newValue));
	}

	// Token: 0x06002B9F RID: 11167 RVA: 0x000726FE File Offset: 0x000708FE
	private static void UpdateQuality(ApplicationQuality value)
	{
		SettingsManager.ApplySetting<ApplicationQuality, QualityChanged>(ref SettingsManager.quality, value, "quality", new Action<string, ApplicationQuality>(SaveManager.SetEnum<ApplicationQuality>), (ApplicationQuality oldValue, ApplicationQuality newValue) => new QualityChanged(oldValue, newValue));
	}

	// Token: 0x06002BA0 RID: 11168 RVA: 0x0007273B File Offset: 0x0007093B
	private static void UpdateShadowQuality(global::ShadowQuality value)
	{
		SettingsManager.ApplySetting<global::ShadowQuality, ShadowQualityChanged>(ref SettingsManager.shadowQuality, value, "shadowQuality", new Action<string, global::ShadowQuality>(SaveManager.SetEnum<global::ShadowQuality>), (global::ShadowQuality oldValue, global::ShadowQuality newValue) => new ShadowQualityChanged(oldValue, newValue));
	}

	// Token: 0x06002BA1 RID: 11169 RVA: 0x00072778 File Offset: 0x00070978
	private static void UpdateMotionBlur(bool value)
	{
		SettingsManager.ApplySetting<bool, MotionBlurChanged>(ref SettingsManager.motionBlur, value, "motionBlur", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new MotionBlurChanged(oldValue, newValue));
	}

	// Token: 0x06002BA2 RID: 11170 RVA: 0x000727B5 File Offset: 0x000709B5
	private static void UpdateTeam(PlayerTeam value)
	{
		SettingsManager.ApplySetting<PlayerTeam, TeamChanged>(ref SettingsManager.team, value, "team", new Action<string, PlayerTeam>(SaveManager.SetEnum<PlayerTeam>), (PlayerTeam oldValue, PlayerTeam newValue) => new TeamChanged(oldValue, newValue));
	}

	// Token: 0x06002BA3 RID: 11171 RVA: 0x000727F2 File Offset: 0x000709F2
	private static void UpdateRole(PlayerRole value)
	{
		SettingsManager.ApplySetting<PlayerRole, RoleChanged>(ref SettingsManager.role, value, "role", new Action<string, PlayerRole>(SaveManager.SetEnum<PlayerRole>), (PlayerRole oldValue, PlayerRole newValue) => new RoleChanged(oldValue, newValue));
	}

	// Token: 0x06002BA4 RID: 11172 RVA: 0x0007282F File Offset: 0x00070A2F
	private static void UpdateApplyForBothTeams(bool value)
	{
		SettingsManager.ApplySetting<bool, ApplyForBothTeamsChanged>(ref SettingsManager.applyForBothTeams, value, "applyForBothTeams", new Action<string, bool>(SaveManager.SetBool), (bool oldValue, bool newValue) => new ApplyForBothTeamsChanged(oldValue, newValue));
	}

	// Token: 0x06002BA5 RID: 11173 RVA: 0x0007286C File Offset: 0x00070A6C
	private static void UpdateFlagID(int value)
	{
		SettingsManager.ApplySetting<int, FlagIDChanged>(ref SettingsManager.flagID, value, "flagID", new Action<string, int>(SaveManager.SetInt), (int oldValue, int newValue) => new FlagIDChanged(oldValue, newValue));
	}

	// Token: 0x06002BA6 RID: 11174 RVA: 0x000728A9 File Offset: 0x00070AA9
	private static void UpdateMustacheID(int value)
	{
		SettingsManager.ApplySetting<int, MustacheIDChanged>(ref SettingsManager.mustacheID, value, "mustacheID", new Action<string, int>(SaveManager.SetInt), (int oldValue, int newValue) => new MustacheIDChanged(oldValue, newValue));
	}

	// Token: 0x06002BA7 RID: 11175 RVA: 0x000728E6 File Offset: 0x00070AE6
	private static void UpdateBeardID(int value)
	{
		SettingsManager.ApplySetting<int, BeardIDChanged>(ref SettingsManager.beardID, value, "beardID", new Action<string, int>(SaveManager.SetInt), (int oldValue, int newValue) => new BeardIDChanged(oldValue, newValue));
	}

	// Token: 0x06002BA8 RID: 11176 RVA: 0x00072924 File Offset: 0x00070B24
	private static void AddSettingsEventListeners()
	{
		SettingsManager.eventListener.Subscribe<SettingsCameraAngleChangeRequested>(new Action<SettingsCameraAngleChangeRequested>(SettingsManager.OnSettingsCameraAngleChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsHandednessChangeRequested>(new Action<SettingsHandednessChangeRequested>(SettingsManager.OnSettingsHandednessChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsPracticePuckSpawnLocationChangeRequested>(new Action<SettingsPracticePuckSpawnLocationChangeRequested>(SettingsManager.OnSettingsPracticePuckSpawnLocationChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowPuckSilhouetteChangeRequested>(new Action<SettingsShowPuckSilhouetteChangeRequested>(SettingsManager.OnSettingsShowPuckSilhouetteChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowTeamColorBarChangeRequested>(new Action<SettingsShowTeamColorBarChangeRequested>(SettingsManager.OnSettingsShowTeamColorBarChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowPuckOutlineChangeRequested>(new Action<SettingsShowPuckOutlineChangeRequested>(SettingsManager.OnSettingsShowPuckOutlineChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowPuckElevationChangeRequested>(new Action<SettingsShowPuckElevationChangeRequested>(SettingsManager.OnSettingsShowPuckElevationChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowMinimapSticksChangeRequested>(new Action<SettingsShowMinimapSticksChangeRequested>(SettingsManager.OnSettingsShowMinimapSticksChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowMinimapPuckElevationChangeRequested>(new Action<SettingsShowMinimapPuckElevationChangeRequested>(SettingsManager.OnSettingsShowMinimapPuckElevationChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowMinimapFallenIndicatorChangeRequested>(new Action<SettingsShowMinimapFallenIndicatorChangeRequested>(SettingsManager.OnSettingsShowMinimapFallenIndicatorChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowPlayerUsernamesChangeRequested>(new Action<SettingsShowPlayerUsernamesChangeRequested>(SettingsManager.OnSettingsShowPlayerUsernamesChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsPlayerUsernamesFadeThresholdChangeRequested>(new Action<SettingsPlayerUsernamesFadeThresholdChangeRequested>(SettingsManager.OnSettingsPlayerUsernamesFadeThresholdChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsMaxMatchmakingPingChangeRequested>(new Action<SettingsMaxMatchmakingPingChangeRequested>(SettingsManager.OnSettingsMaxMatchmakingPingChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsNetworkBufferingChangeRequested>(new Action<SettingsNetworkBufferingChangeRequested>(SettingsManager.OnSettingsNetworkBufferingChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsPracticeLatencyChangeRequested>(new Action<SettingsPracticeLatencyChangeRequested>(SettingsManager.OnSettingsPracticeLatencyChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsFilterChatProfanityChangeRequested>(new Action<SettingsFilterChatProfanityChangeRequested>(SettingsManager.OnSettingsFilterChatProfanityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsUnitsChangeRequested>(new Action<SettingsUnitsChangeRequested>(SettingsManager.OnSettingsUnitsChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShowGameUserInterfaceChangeRequested>(new Action<SettingsShowGameUserInterfaceChangeRequested>(SettingsManager.OnSettingsShowGameUserInterfaceChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsHideMyIdentityChangeRequested>(new Action<SettingsHideMyIdentityChangeRequested>(SettingsManager.OnSettingsHideMyIdentityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsHideOthersIdentityChangeRequested>(new Action<SettingsHideOthersIdentityChangeRequested>(SettingsManager.OnSettingsHideOthersIdentityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsHideServerIdentityChangeRequested>(new Action<SettingsHideServerIdentityChangeRequested>(SettingsManager.OnSettingsHideServerIdentityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsHideMyPatreonLevelChangeRequested>(new Action<SettingsHideMyPatreonLevelChangeRequested>(SettingsManager.OnSettingsHideMyPatreonLevelChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsHideMyAdminLevelChangeRequested>(new Action<SettingsHideMyAdminLevelChangeRequested>(SettingsManager.OnSettingsHideMyAdminLevelChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsUserInterfaceScaleChangeRequested>(new Action<SettingsUserInterfaceScaleChangeRequested>(SettingsManager.OnSettingsUserInterfaceScaleChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsChatOpacityChangeRequested>(new Action<SettingsChatOpacityChangeRequested>(SettingsManager.OnSettingsChatOpacityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsChatScaleChangeRequested>(new Action<SettingsChatScaleChangeRequested>(SettingsManager.OnSettingsChatScaleChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsMinimapOpacityChangeRequested>(new Action<SettingsMinimapOpacityChangeRequested>(SettingsManager.OnSettingsMinimapOpacityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsMinimapBackgroundOpacityChangeRequested>(new Action<SettingsMinimapBackgroundOpacityChangeRequested>(SettingsManager.OnSettingsMinimapBackgroundOpacityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsMinimapHorizontalPositionChangeRequested>(new Action<SettingsMinimapHorizontalPositionChangeRequested>(SettingsManager.OnSettingsMinimapHorizontalPositionChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsMinimapVerticalPositionChangeRequested>(new Action<SettingsMinimapVerticalPositionChangeRequested>(SettingsManager.OnSettingsMinimapVerticalPositionChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsMinimapScaleChangeRequested>(new Action<SettingsMinimapScaleChangeRequested>(SettingsManager.OnSettingsMinimapScaleChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsGlobalStickSensitivityChangeRequested>(new Action<SettingsGlobalStickSensitivityChangeRequested>(SettingsManager.OnSettingsGlobalStickSensitivityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsHorizontalStickSensitivityChangeRequested>(new Action<SettingsHorizontalStickSensitivityChangeRequested>(SettingsManager.OnSettingsHorizontalStickSensitivityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsVerticalStickSensitivityChangeRequested>(new Action<SettingsVerticalStickSensitivityChangeRequested>(SettingsManager.OnSettingsVerticalStickSensitivityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsLookSensitivityChangeRequested>(new Action<SettingsLookSensitivityChangeRequested>(SettingsManager.OnSettingsLookSensitivityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsGlobalVolumeChangeRequested>(new Action<SettingsGlobalVolumeChangeRequested>(SettingsManager.OnSettingsGlobalVolumeChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsAmbientVolumeChangeRequested>(new Action<SettingsAmbientVolumeChangeRequested>(SettingsManager.OnSettingsAmbientVolumeChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsGameVolumeChangeRequested>(new Action<SettingsGameVolumeChangeRequested>(SettingsManager.OnSettingsGameVolumeChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsVoiceVolumeChangeRequested>(new Action<SettingsVoiceVolumeChangeRequested>(SettingsManager.OnSettingsVoiceVolumeChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsUIVolumeChangeRequested>(new Action<SettingsUIVolumeChangeRequested>(SettingsManager.OnSettingsUIVolumeChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsMusicVolumeChangeRequested>(new Action<SettingsMusicVolumeChangeRequested>(SettingsManager.OnSettingsMusicVolumeChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsFullScreenModeChangeRequested>(new Action<SettingsFullScreenModeChangeRequested>(SettingsManager.OnSettingsFullScreenModeChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsDisplayChangeRequested>(new Action<SettingsDisplayChangeRequested>(SettingsManager.OnSettingsDisplayChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsResolutionChangeRequested>(new Action<SettingsResolutionChangeRequested>(SettingsManager.OnSettingsResolutionChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsVSyncChangeRequested>(new Action<SettingsVSyncChangeRequested>(SettingsManager.OnSettingsVSyncChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsFpsLimitChangeRequested>(new Action<SettingsFpsLimitChangeRequested>(SettingsManager.OnSettingsFpsLimitChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsFovChangeRequested>(new Action<SettingsFovChangeRequested>(SettingsManager.OnSettingsFovChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsQualityChangeRequested>(new Action<SettingsQualityChangeRequested>(SettingsManager.OnSettingsQualityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsShadowQualityChangeRequested>(new Action<SettingsShadowQualityChangeRequested>(SettingsManager.OnSettingsShadowQualityChangeRequested));
		SettingsManager.eventListener.Subscribe<SettingsMotionBlurChangeRequested>(new Action<SettingsMotionBlurChangeRequested>(SettingsManager.OnSettingsMotionBlurChangeRequested));
	}

	// Token: 0x06002BA9 RID: 11177 RVA: 0x00072D80 File Offset: 0x00070F80
	private static void AddAppearanceEventListeners()
	{
		SettingsManager.eventListener.Subscribe<AppearanceTeamChangeRequested>(new Action<AppearanceTeamChangeRequested>(SettingsManager.OnAppearanceTeamChangeRequested));
		SettingsManager.eventListener.Subscribe<AppearanceRoleChangeRequested>(new Action<AppearanceRoleChangeRequested>(SettingsManager.OnAppearanceRoleChangeRequested));
		SettingsManager.eventListener.Subscribe<AppearanceApplyForBothTeamsChangeRequested>(new Action<AppearanceApplyForBothTeamsChangeRequested>(SettingsManager.OnAppearanceApplyForBothTeamsChangeRequested));
		SettingsManager.eventListener.Subscribe<ItemSelectRequested>(new Action<ItemSelectRequested>(SettingsManager.OnItemSelectRequested));
		SettingsManager.eventListener.Subscribe<UINavigationChanged>(new Action<UINavigationChanged>(SettingsManager.OnUINavigationChanged));
	}

	// Token: 0x06002BAA RID: 11178 RVA: 0x00072DFB File Offset: 0x00070FFB
	private static DebugMode GetNextDebugMode(DebugMode debugMode)
	{
		if (debugMode == DebugMode.Off)
		{
			return DebugMode.Simple;
		}
		if (debugMode != DebugMode.Simple)
		{
			return DebugMode.Off;
		}
		return DebugMode.Advanced;
	}

	// Token: 0x06002BAB RID: 11179 RVA: 0x00072E0B File Offset: 0x0007100B
	private static void OnDebug1ActionPerformed(InputAction.CallbackContext context)
	{
		SettingsManager.UpdateDebug(SettingsManager.GetNextDebugMode(SettingsManager.Debug));
	}

	// Token: 0x06002BAC RID: 11180 RVA: 0x00072E1C File Offset: 0x0007101C
	private static void OnSettingsCameraAngleChangeRequested(SettingsCameraAngleChangeRequested message)
	{
		SettingsManager.UpdateCameraAngle(message.Value);
	}

	// Token: 0x06002BAD RID: 11181 RVA: 0x00072E2A File Offset: 0x0007102A
	private static void OnSettingsHandednessChangeRequested(SettingsHandednessChangeRequested message)
	{
		SettingsManager.UpdateHandedness(message.Handedness);
	}

	// Token: 0x06002BAE RID: 11182 RVA: 0x00072E38 File Offset: 0x00071038
	private static void OnSettingsPracticePuckSpawnLocationChangeRequested(SettingsPracticePuckSpawnLocationChangeRequested message)
	{
		SettingsManager.UpdatePracticePuckSpawnLocation(message.Value);
	}

	// Token: 0x06002BAF RID: 11183 RVA: 0x00072E46 File Offset: 0x00071046
	private static void OnSettingsShowPuckSilhouetteChangeRequested(SettingsShowPuckSilhouetteChangeRequested message)
	{
		SettingsManager.UpdateShowPuckSilhouette(message.Value);
	}

	// Token: 0x06002BB0 RID: 11184 RVA: 0x00072E54 File Offset: 0x00071054
	private static void OnSettingsShowTeamColorBarChangeRequested(SettingsShowTeamColorBarChangeRequested message)
	{
		SettingsManager.UpdateShowTeamColorBar(message.Value);
	}

	// Token: 0x06002BB1 RID: 11185 RVA: 0x00072E62 File Offset: 0x00071062
	private static void OnSettingsShowPuckOutlineChangeRequested(SettingsShowPuckOutlineChangeRequested message)
	{
		SettingsManager.UpdateShowPuckOutline(message.Value);
	}

	// Token: 0x06002BB2 RID: 11186 RVA: 0x00072E70 File Offset: 0x00071070
	private static void OnSettingsShowPuckElevationChangeRequested(SettingsShowPuckElevationChangeRequested message)
	{
		SettingsManager.UpdateShowPuckElevation(message.Value);
	}

	// Token: 0x06002BB3 RID: 11187 RVA: 0x00072E7E File Offset: 0x0007107E
	private static void OnSettingsShowMinimapSticksChangeRequested(SettingsShowMinimapSticksChangeRequested message)
	{
		SettingsManager.UpdateShowMinimapSticks(message.Value);
	}

	// Token: 0x06002BB4 RID: 11188 RVA: 0x00072E8C File Offset: 0x0007108C
	private static void OnSettingsShowMinimapPuckElevationChangeRequested(SettingsShowMinimapPuckElevationChangeRequested message)
	{
		SettingsManager.UpdateShowMinimapPuckElevation(message.Value);
	}

	// Token: 0x06002BB5 RID: 11189 RVA: 0x00072E9A File Offset: 0x0007109A
	private static void OnSettingsShowMinimapFallenIndicatorChangeRequested(SettingsShowMinimapFallenIndicatorChangeRequested message)
	{
		SettingsManager.UpdateShowMinimapFallenIndicator(message.Value);
	}

	// Token: 0x06002BB6 RID: 11190 RVA: 0x00072EA8 File Offset: 0x000710A8
	private static void OnSettingsShowPlayerUsernamesChangeRequested(SettingsShowPlayerUsernamesChangeRequested message)
	{
		SettingsManager.UpdateShowPlayerUsernames(message.Value);
	}

	// Token: 0x06002BB7 RID: 11191 RVA: 0x00072EB6 File Offset: 0x000710B6
	private static void OnSettingsPlayerUsernamesFadeThresholdChangeRequested(SettingsPlayerUsernamesFadeThresholdChangeRequested message)
	{
		SettingsManager.UpdatePlayerUsernamesFadeThreshold(message.Value);
	}

	// Token: 0x06002BB8 RID: 11192 RVA: 0x00072EC4 File Offset: 0x000710C4
	private static void OnSettingsMaxMatchmakingPingChangeRequested(SettingsMaxMatchmakingPingChangeRequested message)
	{
		SettingsManager.UpdateMaxMatchmakingPing(message.Value);
	}

	// Token: 0x06002BB9 RID: 11193 RVA: 0x00072ED2 File Offset: 0x000710D2
	private static void OnSettingsNetworkBufferingChangeRequested(SettingsNetworkBufferingChangeRequested message)
	{
		SettingsManager.UpdateNetworkBuffering(message.NetworkBuffering);
	}

	// Token: 0x06002BBA RID: 11194 RVA: 0x00072EE0 File Offset: 0x000710E0
	private static void OnSettingsPracticeLatencyChangeRequested(SettingsPracticeLatencyChangeRequested message)
	{
		SettingsManager.UpdatePracticeLatency(message.Value);
	}

	// Token: 0x06002BBB RID: 11195 RVA: 0x00072EEE File Offset: 0x000710EE
	private static void OnSettingsFilterChatProfanityChangeRequested(SettingsFilterChatProfanityChangeRequested message)
	{
		SettingsManager.UpdateFilterChatProfanity(message.Value);
	}

	// Token: 0x06002BBC RID: 11196 RVA: 0x00072EFC File Offset: 0x000710FC
	private static void OnSettingsUnitsChangeRequested(SettingsUnitsChangeRequested message)
	{
		SettingsManager.UpdateUnits(message.Units);
	}

	// Token: 0x06002BBD RID: 11197 RVA: 0x00072F0A File Offset: 0x0007110A
	private static void OnSettingsShowGameUserInterfaceChangeRequested(SettingsShowGameUserInterfaceChangeRequested message)
	{
		SettingsManager.UpdateShowGameUserInterface(message.Value);
	}

	// Token: 0x06002BBE RID: 11198 RVA: 0x00072F18 File Offset: 0x00071118
	private static void OnSettingsHideMyIdentityChangeRequested(SettingsHideMyIdentityChangeRequested message)
	{
		SettingsManager.UpdateHideMyIdentity(message.Value);
	}

	// Token: 0x06002BBF RID: 11199 RVA: 0x00072F26 File Offset: 0x00071126
	private static void OnSettingsHideOthersIdentityChangeRequested(SettingsHideOthersIdentityChangeRequested message)
	{
		SettingsManager.UpdateHideOthersIdentity(message.Value);
	}

	// Token: 0x06002BC0 RID: 11200 RVA: 0x00072F34 File Offset: 0x00071134
	private static void OnSettingsHideServerIdentityChangeRequested(SettingsHideServerIdentityChangeRequested message)
	{
		SettingsManager.UpdateHideServerIdentity(message.Value);
	}

	// Token: 0x06002BC1 RID: 11201 RVA: 0x00072F42 File Offset: 0x00071142
	private static void OnSettingsHideMyPatreonLevelChangeRequested(SettingsHideMyPatreonLevelChangeRequested message)
	{
		SettingsManager.UpdateHideMyPatreonLevel(message.Value);
	}

	// Token: 0x06002BC2 RID: 11202 RVA: 0x00072F50 File Offset: 0x00071150
	private static void OnSettingsHideMyAdminLevelChangeRequested(SettingsHideMyAdminLevelChangeRequested message)
	{
		SettingsManager.UpdateHideMyAdminLevel(message.Value);
	}

	// Token: 0x06002BC3 RID: 11203 RVA: 0x00072F5E File Offset: 0x0007115E
	private static void OnSettingsUserInterfaceScaleChangeRequested(SettingsUserInterfaceScaleChangeRequested message)
	{
		SettingsManager.UpdateUserInterfaceScale(message.Value);
	}

	// Token: 0x06002BC4 RID: 11204 RVA: 0x00072F6C File Offset: 0x0007116C
	private static void OnSettingsChatOpacityChangeRequested(SettingsChatOpacityChangeRequested message)
	{
		SettingsManager.UpdateChatOpacity(message.Value);
	}

	// Token: 0x06002BC5 RID: 11205 RVA: 0x00072F7A File Offset: 0x0007117A
	private static void OnSettingsChatScaleChangeRequested(SettingsChatScaleChangeRequested message)
	{
		SettingsManager.UpdateChatScale(message.Value);
	}

	// Token: 0x06002BC6 RID: 11206 RVA: 0x00072F88 File Offset: 0x00071188
	private static void OnSettingsMinimapOpacityChangeRequested(SettingsMinimapOpacityChangeRequested message)
	{
		SettingsManager.UpdateMinimapOpacity(message.Value);
	}

	// Token: 0x06002BC7 RID: 11207 RVA: 0x00072F96 File Offset: 0x00071196
	private static void OnSettingsMinimapBackgroundOpacityChangeRequested(SettingsMinimapBackgroundOpacityChangeRequested message)
	{
		SettingsManager.UpdateMinimapBackgroundOpacity(message.Value);
	}

	// Token: 0x06002BC8 RID: 11208 RVA: 0x00072FA4 File Offset: 0x000711A4
	private static void OnSettingsMinimapHorizontalPositionChangeRequested(SettingsMinimapHorizontalPositionChangeRequested message)
	{
		SettingsManager.UpdateMinimapHorizontalPosition(message.Value);
	}

	// Token: 0x06002BC9 RID: 11209 RVA: 0x00072FB2 File Offset: 0x000711B2
	private static void OnSettingsMinimapVerticalPositionChangeRequested(SettingsMinimapVerticalPositionChangeRequested message)
	{
		SettingsManager.UpdateMinimapVerticalPosition(message.Value);
	}

	// Token: 0x06002BCA RID: 11210 RVA: 0x00072FC0 File Offset: 0x000711C0
	private static void OnSettingsMinimapScaleChangeRequested(SettingsMinimapScaleChangeRequested message)
	{
		SettingsManager.UpdateMinimapScale(message.Value);
	}

	// Token: 0x06002BCB RID: 11211 RVA: 0x00072FCE File Offset: 0x000711CE
	private static void OnSettingsGlobalStickSensitivityChangeRequested(SettingsGlobalStickSensitivityChangeRequested message)
	{
		SettingsManager.UpdateGlobalStickSensitivity(message.Value);
	}

	// Token: 0x06002BCC RID: 11212 RVA: 0x00072FDC File Offset: 0x000711DC
	private static void OnSettingsHorizontalStickSensitivityChangeRequested(SettingsHorizontalStickSensitivityChangeRequested message)
	{
		SettingsManager.UpdateHorizontalStickSensitivity(message.Value);
	}

	// Token: 0x06002BCD RID: 11213 RVA: 0x00072FEA File Offset: 0x000711EA
	private static void OnSettingsVerticalStickSensitivityChangeRequested(SettingsVerticalStickSensitivityChangeRequested message)
	{
		SettingsManager.UpdateVerticalStickSensitivity(message.Value);
	}

	// Token: 0x06002BCE RID: 11214 RVA: 0x00072FF8 File Offset: 0x000711F8
	private static void OnSettingsLookSensitivityChangeRequested(SettingsLookSensitivityChangeRequested message)
	{
		SettingsManager.UpdateLookSensitivity(message.Value);
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x00073006 File Offset: 0x00071206
	private static void OnSettingsGlobalVolumeChangeRequested(SettingsGlobalVolumeChangeRequested message)
	{
		SettingsManager.UpdateGlobalVolume(message.Value);
	}

	// Token: 0x06002BD0 RID: 11216 RVA: 0x00073014 File Offset: 0x00071214
	private static void OnSettingsAmbientVolumeChangeRequested(SettingsAmbientVolumeChangeRequested message)
	{
		SettingsManager.UpdateAmbientVolume(message.Value);
	}

	// Token: 0x06002BD1 RID: 11217 RVA: 0x00073022 File Offset: 0x00071222
	private static void OnSettingsGameVolumeChangeRequested(SettingsGameVolumeChangeRequested message)
	{
		SettingsManager.UpdateGameVolume(message.Value);
	}

	// Token: 0x06002BD2 RID: 11218 RVA: 0x00073030 File Offset: 0x00071230
	private static void OnSettingsVoiceVolumeChangeRequested(SettingsVoiceVolumeChangeRequested message)
	{
		SettingsManager.UpdateVoiceVolume(message.Value);
	}

	// Token: 0x06002BD3 RID: 11219 RVA: 0x0007303E File Offset: 0x0007123E
	private static void OnSettingsUIVolumeChangeRequested(SettingsUIVolumeChangeRequested message)
	{
		SettingsManager.UpdateUIVolume(message.Value);
	}

	// Token: 0x06002BD4 RID: 11220 RVA: 0x0007304C File Offset: 0x0007124C
	private static void OnSettingsMusicVolumeChangeRequested(SettingsMusicVolumeChangeRequested message)
	{
		SettingsManager.UpdateMusicVolume(message.Value);
	}

	// Token: 0x06002BD5 RID: 11221 RVA: 0x0007305A File Offset: 0x0007125A
	private static void OnSettingsFullScreenModeChangeRequested(SettingsFullScreenModeChangeRequested message)
	{
		SettingsManager.UpdateFullScreenMode(message.FullScreenMode);
	}

	// Token: 0x06002BD6 RID: 11222 RVA: 0x00073068 File Offset: 0x00071268
	private static void OnSettingsDisplayChangeRequested(SettingsDisplayChangeRequested message)
	{
		if (message.DisplayIndex == -1)
		{
			SettingsManager.Logger.Warning("Could not find the requested display, skipping update");
			return;
		}
		SettingsManager.UpdateDisplayIndex(message.DisplayIndex);
	}

	// Token: 0x06002BD7 RID: 11223 RVA: 0x00073090 File Offset: 0x00071290
	private static void OnSettingsResolutionChangeRequested(SettingsResolutionChangeRequested message)
	{
		if (message.ResolutionIndex == -1)
		{
			SettingsManager.Logger.Warning("Could not find the requested resolution, skipping update");
			return;
		}
		SettingsManager.UpdateResolutionIndex(message.ResolutionIndex);
	}

	// Token: 0x06002BD8 RID: 11224 RVA: 0x000730B8 File Offset: 0x000712B8
	private static void OnSettingsVSyncChangeRequested(SettingsVSyncChangeRequested message)
	{
		SettingsManager.UpdateVSync(message.Value);
	}

	// Token: 0x06002BD9 RID: 11225 RVA: 0x000730C6 File Offset: 0x000712C6
	private static void OnSettingsFpsLimitChangeRequested(SettingsFpsLimitChangeRequested message)
	{
		SettingsManager.UpdateFpsLimit(message.Value);
	}

	// Token: 0x06002BDA RID: 11226 RVA: 0x000730D4 File Offset: 0x000712D4
	private static void OnSettingsFovChangeRequested(SettingsFovChangeRequested message)
	{
		SettingsManager.UpdateFov(message.Value);
	}

	// Token: 0x06002BDB RID: 11227 RVA: 0x000730E2 File Offset: 0x000712E2
	private static void OnSettingsQualityChangeRequested(SettingsQualityChangeRequested message)
	{
		SettingsManager.UpdateQuality(message.Quality);
	}

	// Token: 0x06002BDC RID: 11228 RVA: 0x000730F0 File Offset: 0x000712F0
	private static void OnSettingsShadowQualityChangeRequested(SettingsShadowQualityChangeRequested message)
	{
		SettingsManager.UpdateShadowQuality(message.ShadowQuality);
	}

	// Token: 0x06002BDD RID: 11229 RVA: 0x000730FE File Offset: 0x000712FE
	private static void OnSettingsMotionBlurChangeRequested(SettingsMotionBlurChangeRequested message)
	{
		SettingsManager.UpdateMotionBlur(message.Value);
	}

	// Token: 0x06002BDE RID: 11230 RVA: 0x0007310C File Offset: 0x0007130C
	private static void OnAppearanceTeamChangeRequested(AppearanceTeamChangeRequested message)
	{
		SettingsManager.ClearAppearancePreview();
		SettingsManager.UpdateTeam(message.Team);
	}

	// Token: 0x06002BDF RID: 11231 RVA: 0x0007311F File Offset: 0x0007131F
	private static void OnAppearanceRoleChangeRequested(AppearanceRoleChangeRequested message)
	{
		SettingsManager.ClearAppearancePreview();
		SettingsManager.UpdateRole(message.Role);
	}

	// Token: 0x06002BE0 RID: 11232 RVA: 0x00073132 File Offset: 0x00071332
	private static void OnAppearanceApplyForBothTeamsChangeRequested(AppearanceApplyForBothTeamsChangeRequested message)
	{
		SettingsManager.UpdateApplyForBothTeams(message.Value);
	}

	// Token: 0x06002BE1 RID: 11233 RVA: 0x00073140 File Offset: 0x00071340
	private static void SelectTeamRoleItem(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role, int itemId)
	{
		SettingsManager.UpdateTeamRoleItemId(slot, team, role, itemId);
		if (SettingsManager.ApplyForBothTeams)
		{
			SettingsManager.UpdateTeamRoleItemId(slot, (team == PlayerTeam.Blue) ? PlayerTeam.Red : PlayerTeam.Blue, role, itemId);
		}
	}

	// Token: 0x06002BE2 RID: 11234 RVA: 0x00073164 File Offset: 0x00071364
	private static void OnItemSelectRequested(ItemSelectRequested message)
	{
		Item item = message.Item;
		PlayerTeam playerTeam = message.Team;
		PlayerRole playerRole = message.Role;
		if (!item.IsOwned)
		{
			SettingsManager.PreviewItem(message.Subcategory, item.id);
			return;
		}
		SettingsManager.StopPreviewingItem(message.Subcategory);
		TeamRoleItemSlot slot;
		if (AppearanceUtils.TryGetTeamRoleItemSlot(message.Subcategory, out slot))
		{
			SettingsManager.SelectTeamRoleItem(slot, playerTeam, playerRole, item.id);
			return;
		}
		switch (message.Subcategory)
		{
		case AppearanceSubcategory.Flags:
			SettingsManager.UpdateFlagID(item.id);
			return;
		case AppearanceSubcategory.Mustaches:
			SettingsManager.UpdateMustacheID(item.id);
			return;
		case AppearanceSubcategory.Beards:
			SettingsManager.UpdateBeardID(item.id);
			return;
		default:
			return;
		}
	}

	// Token: 0x06002BE3 RID: 11235 RVA: 0x00073214 File Offset: 0x00071414
	private static void PreviewItem(AppearanceSubcategory subcategory, int itemId)
	{
		GlobalStateManager.AppearancePreview = GlobalStateManager.AppearancePreview.WithItemId(subcategory, itemId);
	}

	// Token: 0x06002BE4 RID: 11236 RVA: 0x00073238 File Offset: 0x00071438
	private static void StopPreviewingItem(AppearanceSubcategory subcategory)
	{
		GlobalStateManager.AppearancePreview = GlobalStateManager.AppearancePreview.WithoutItemId(subcategory);
	}

	// Token: 0x06002BE5 RID: 11237 RVA: 0x00073258 File Offset: 0x00071458
	private static void ClearAppearancePreview()
	{
		GlobalStateManager.AppearancePreview = new AppearancePreview();
	}

	// Token: 0x06002BE6 RID: 11238 RVA: 0x00073264 File Offset: 0x00071464
	private static void OnUINavigationChanged(UINavigationChanged message)
	{
		if (message.NewUINavigation.Screen != UIScreen.Appearance)
		{
			SettingsManager.ClearAppearancePreview();
		}
	}

	// Token: 0x06002BE7 RID: 11239 RVA: 0x00073288 File Offset: 0x00071488
	private static void OnSettingsResetRequested(SettingsResetRequested message)
	{
		SettingsManager.ResetToDefault();
		EventManager.Trigger<SettingsResetToDefault>();
	}

	// Token: 0x06002BE8 RID: 11240 RVA: 0x00073294 File Offset: 0x00071494
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		SettingsManager.debug = DebugMode.Off;
		SettingsManager.cameraAngle = 0f;
		SettingsManager.handedness = PlayerHandedness.None;
		SettingsManager.practicePuckSpawnLocation = PuckSpawnLocation.OnIce;
		SettingsManager.showPuckSilhouette = false;
		SettingsManager.showPuckOutline = false;
		SettingsManager.showPuckElevation = false;
		SettingsManager.showPlayerUsernames = false;
		SettingsManager.playerUsernamesFadeThreshold = 0f;
		SettingsManager.maxMatchmakingPing = 0;
		SettingsManager.networkBuffering = NetworkBuffering.Predictive;
		SettingsManager.practiceLatency = 0;
		SettingsManager.filterChatProfanity = false;
		SettingsManager.units = Units.Metric;
		SettingsManager.showGameUserInterface = false;
		SettingsManager.hideMyIdentity = false;
		SettingsManager.hideOthersIdentity = false;
		SettingsManager.hideServerIdentity = false;
		SettingsManager.hideMyPatreonLevel = false;
		SettingsManager.hideMyAdminLevel = false;
		SettingsManager.showTeamColorBar = false;
		SettingsManager.userInterfaceScale = 0f;
		SettingsManager.chatOpacity = 0f;
		SettingsManager.chatScale = 0f;
		SettingsManager.minimapOpacity = 0f;
		SettingsManager.minimapBackgroundOpacity = 0f;
		SettingsManager.minimapHorizontalPosition = 0f;
		SettingsManager.minimapVerticalPosition = 0f;
		SettingsManager.minimapScale = 0f;
		SettingsManager.showMinimapSticks = false;
		SettingsManager.showMinimapPuckElevation = false;
		SettingsManager.showMinimapFallenIndicator = false;
		SettingsManager.globalStickSensitivity = 0f;
		SettingsManager.horizontalStickSensitivity = 0f;
		SettingsManager.verticalStickSensitivity = 0f;
		SettingsManager.lookSensitivity = 0f;
		SettingsManager.globalVolume = 0f;
		SettingsManager.ambientVolume = 0f;
		SettingsManager.gameVolume = 0f;
		SettingsManager.voiceVolume = 0f;
		SettingsManager.uIVolume = 0f;
		SettingsManager.musicVolume = 0f;
		SettingsManager.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		SettingsManager.displayIndex = 0;
		SettingsManager.resolutionIndex = 0;
		SettingsManager.vSync = false;
		SettingsManager.fpsLimit = 0;
		SettingsManager.fov = 0f;
		SettingsManager.quality = ApplicationQuality.Low;
		SettingsManager.shadowQuality = global::ShadowQuality.Low;
		SettingsManager.motionBlur = false;
		SettingsManager.team = PlayerTeam.None;
		SettingsManager.role = PlayerRole.None;
		SettingsManager.applyForBothTeams = false;
		SettingsManager.flagID = 0;
		SettingsManager.mustacheID = 0;
		SettingsManager.beardID = 0;
		SettingsManager.teamRoleItemIds.Clear();
	}

	// Token: 0x0400109C RID: 4252
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SettingsManager");

	// Token: 0x0400109D RID: 4253
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x0400109E RID: 4254
	[AutoStaticsCleanup]
	private static DebugMode debug;

	// Token: 0x0400109F RID: 4255
	[AutoStaticsCleanup]
	private static float cameraAngle;

	// Token: 0x040010A0 RID: 4256
	[AutoStaticsCleanup]
	private static PlayerHandedness handedness;

	// Token: 0x040010A1 RID: 4257
	[AutoStaticsCleanup]
	private static PuckSpawnLocation practicePuckSpawnLocation;

	// Token: 0x040010A2 RID: 4258
	[AutoStaticsCleanup]
	private static bool showPuckSilhouette;

	// Token: 0x040010A3 RID: 4259
	[AutoStaticsCleanup]
	private static bool showPuckOutline;

	// Token: 0x040010A4 RID: 4260
	[AutoStaticsCleanup]
	private static bool showPuckElevation;

	// Token: 0x040010A5 RID: 4261
	[AutoStaticsCleanup]
	private static bool showPlayerUsernames;

	// Token: 0x040010A6 RID: 4262
	[AutoStaticsCleanup]
	private static float playerUsernamesFadeThreshold;

	// Token: 0x040010A7 RID: 4263
	[AutoStaticsCleanup]
	private static int maxMatchmakingPing;

	// Token: 0x040010A8 RID: 4264
	[AutoStaticsCleanup]
	private static NetworkBuffering networkBuffering;

	// Token: 0x040010A9 RID: 4265
	[AutoStaticsCleanup]
	private static int practiceLatency;

	// Token: 0x040010AA RID: 4266
	[AutoStaticsCleanup]
	private static bool filterChatProfanity;

	// Token: 0x040010AB RID: 4267
	[AutoStaticsCleanup]
	private static Units units;

	// Token: 0x040010AC RID: 4268
	[AutoStaticsCleanup]
	private static bool showGameUserInterface;

	// Token: 0x040010AD RID: 4269
	[AutoStaticsCleanup]
	private static bool hideMyIdentity;

	// Token: 0x040010AE RID: 4270
	[AutoStaticsCleanup]
	private static bool hideOthersIdentity;

	// Token: 0x040010AF RID: 4271
	[AutoStaticsCleanup]
	private static bool hideServerIdentity;

	// Token: 0x040010B0 RID: 4272
	[AutoStaticsCleanup]
	private static bool hideMyPatreonLevel;

	// Token: 0x040010B1 RID: 4273
	[AutoStaticsCleanup]
	private static bool hideMyAdminLevel;

	// Token: 0x040010B2 RID: 4274
	[AutoStaticsCleanup]
	private static bool showTeamColorBar;

	// Token: 0x040010B3 RID: 4275
	[AutoStaticsCleanup]
	private static float userInterfaceScale;

	// Token: 0x040010B4 RID: 4276
	[AutoStaticsCleanup]
	private static float chatOpacity;

	// Token: 0x040010B5 RID: 4277
	[AutoStaticsCleanup]
	private static float chatScale;

	// Token: 0x040010B6 RID: 4278
	[AutoStaticsCleanup]
	private static float minimapOpacity;

	// Token: 0x040010B7 RID: 4279
	[AutoStaticsCleanup]
	private static float minimapBackgroundOpacity;

	// Token: 0x040010B8 RID: 4280
	[AutoStaticsCleanup]
	private static float minimapHorizontalPosition;

	// Token: 0x040010B9 RID: 4281
	[AutoStaticsCleanup]
	private static float minimapVerticalPosition;

	// Token: 0x040010BA RID: 4282
	[AutoStaticsCleanup]
	private static float minimapScale;

	// Token: 0x040010BB RID: 4283
	[AutoStaticsCleanup]
	private static bool showMinimapSticks;

	// Token: 0x040010BC RID: 4284
	[AutoStaticsCleanup]
	private static bool showMinimapPuckElevation;

	// Token: 0x040010BD RID: 4285
	[AutoStaticsCleanup]
	private static bool showMinimapFallenIndicator;

	// Token: 0x040010BE RID: 4286
	[AutoStaticsCleanup]
	private static float globalStickSensitivity;

	// Token: 0x040010BF RID: 4287
	[AutoStaticsCleanup]
	private static float horizontalStickSensitivity;

	// Token: 0x040010C0 RID: 4288
	[AutoStaticsCleanup]
	private static float verticalStickSensitivity;

	// Token: 0x040010C1 RID: 4289
	[AutoStaticsCleanup]
	private static float lookSensitivity;

	// Token: 0x040010C2 RID: 4290
	[AutoStaticsCleanup]
	private static float globalVolume;

	// Token: 0x040010C3 RID: 4291
	[AutoStaticsCleanup]
	private static float ambientVolume;

	// Token: 0x040010C4 RID: 4292
	[AutoStaticsCleanup]
	private static float gameVolume;

	// Token: 0x040010C5 RID: 4293
	[AutoStaticsCleanup]
	private static float voiceVolume;

	// Token: 0x040010C6 RID: 4294
	[AutoStaticsCleanup]
	private static float uIVolume;

	// Token: 0x040010C7 RID: 4295
	[AutoStaticsCleanup]
	private static float musicVolume;

	// Token: 0x040010C8 RID: 4296
	[AutoStaticsCleanup]
	private static FullScreenMode fullScreenMode;

	// Token: 0x040010C9 RID: 4297
	[AutoStaticsCleanup]
	private static int displayIndex;

	// Token: 0x040010CA RID: 4298
	[AutoStaticsCleanup]
	private static int resolutionIndex;

	// Token: 0x040010CB RID: 4299
	[AutoStaticsCleanup]
	private static bool vSync;

	// Token: 0x040010CC RID: 4300
	[AutoStaticsCleanup]
	private static int fpsLimit;

	// Token: 0x040010CD RID: 4301
	[AutoStaticsCleanup]
	private static float fov;

	// Token: 0x040010CE RID: 4302
	[AutoStaticsCleanup]
	private static ApplicationQuality quality;

	// Token: 0x040010CF RID: 4303
	[AutoStaticsCleanup]
	private static global::ShadowQuality shadowQuality;

	// Token: 0x040010D0 RID: 4304
	[AutoStaticsCleanup]
	private static bool motionBlur;

	// Token: 0x040010D1 RID: 4305
	[AutoStaticsCleanup]
	private static PlayerTeam team;

	// Token: 0x040010D2 RID: 4306
	[AutoStaticsCleanup]
	private static PlayerRole role;

	// Token: 0x040010D3 RID: 4307
	[AutoStaticsCleanup]
	private static bool applyForBothTeams;

	// Token: 0x040010D4 RID: 4308
	[AutoStaticsCleanup]
	private static int flagID;

	// Token: 0x040010D5 RID: 4309
	[AutoStaticsCleanup]
	private static int mustacheID;

	// Token: 0x040010D6 RID: 4310
	[AutoStaticsCleanup]
	private static int beardID;

	// Token: 0x040010D7 RID: 4311
	[TupleElementNames(new string[]
	{
		"Slot",
		"Team",
		"Role"
	})]
	[AutoStaticsCleanup]
	private static readonly Dictionary<ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole>, int> teamRoleItemIds = new Dictionary<ValueTuple<TeamRoleItemSlot, PlayerTeam, PlayerRole>, int>();

	// Token: 0x040010D8 RID: 4312
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(SettingsManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "SettingsManager");
}
