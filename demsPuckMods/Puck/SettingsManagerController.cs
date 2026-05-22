using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

// Token: 0x02000135 RID: 309
public static class SettingsManagerController
{
	// Token: 0x060008EC RID: 2284 RVA: 0x0002AD38 File Offset: 0x00028F38
	public static void Initialize()
	{
		EventManager.AddEventListener("Event_OnDisplayIndexChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnDisplayIndexChanged));
		EventManager.AddEventListener("Event_OnIsDisplayChangeInProgressChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnIsDisplayChangeInProgressChanged));
		EventManager.AddEventListener("Event_OnBaseCameraEnabled", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnBaseCameraEnabled));
		EventManager.AddEventListener("Event_OnPopupClickOk", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnPopupClickOk));
		SettingsManagerController.AddSettingsEventListeners();
		SettingsManagerController.AddAppearanceEventListeners();
		InputManager.Debug1Action.performed += SettingsManagerController.OnDebug1ActionPerformed;
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x0002ADC0 File Offset: 0x00028FC0
	public static void Dispose()
	{
		EventManager.RemoveEventListener("Event_OnDisplayIndexChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnDisplayIndexChanged));
		EventManager.RemoveEventListener("Event_OnIsDisplayChangeInProgressChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnIsDisplayChangeInProgressChanged));
		EventManager.RemoveEventListener("Event_OnBaseCameraEnabled", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnBaseCameraEnabled));
		EventManager.RemoveEventListener("Event_OnPopupClickOk", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnPopupClickOk));
		SettingsManagerController.RemoveSettingsEventListeners();
		SettingsManagerController.RemoveAppearanceEventListeners();
		InputManager.Debug1Action.performed -= SettingsManagerController.OnDebug1ActionPerformed;
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x0002AE48 File Offset: 0x00029048
	private static void AddSettingsEventListeners()
	{
		EventManager.AddEventListener("Event_OnSettingsCameraAngleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsCameraAngleChanged));
		EventManager.AddEventListener("Event_OnSettingsHandednessChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsHandednessChanged));
		EventManager.AddEventListener("Event_OnSettingsShowPuckSilhouetteChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowPuckSilhouetteChanged));
		EventManager.AddEventListener("Event_OnSettingsShowPuckOutlineChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowPuckOutlineChanged));
		EventManager.AddEventListener("Event_OnSettingsShowPuckElevationChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowPuckElevationChanged));
		EventManager.AddEventListener("Event_OnSettingsShowPlayerUsernamesChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowPlayerUsernamesChanged));
		EventManager.AddEventListener("Event_OnSettingsPlayerUsernamesFadeThresholdChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsPlayerUsernamesFadeThresholdChanged));
		EventManager.AddEventListener("Event_OnSettingsUseNetworkSmoothingChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsUseNetworkSmoothingChanged));
		EventManager.AddEventListener("Event_OnSettingsNetworkSmoothingStrengthChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsNetworkSmoothingStrengthChanged));
		EventManager.AddEventListener("Event_OnSettingsMaxMatchmakingPingChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMaxMatchmakingPingChanged));
		EventManager.AddEventListener("Event_OnSettingsFilterChatProfanityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsFilterChatProfanityChanged));
		EventManager.AddEventListener("Event_OnSettingsUnitsChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsUnitsChanged));
		EventManager.AddEventListener("Event_OnSettingsShowGameUserInterfaceChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowGameUserInterfaceChanged));
		EventManager.AddEventListener("Event_OnSettingsUserInterfaceScaleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsUserInterfaceScaleChanged));
		EventManager.AddEventListener("Event_OnSettingsChatOpacityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsChatOpacityChanged));
		EventManager.AddEventListener("Event_OnSettingsChatScaleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsChatScaleChanged));
		EventManager.AddEventListener("Event_OnSettingsMinimapOpacityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapOpacityChanged));
		EventManager.AddEventListener("Event_OnSettingsMinimapBackgroundOpacityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapBackgroundOpacityChanged));
		EventManager.AddEventListener("Event_OnSettingsMinimapHorizontalPositionChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapHorizontalPositionChanged));
		EventManager.AddEventListener("Event_OnSettingsMinimapVerticalPositionChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapVerticalPositionChanged));
		EventManager.AddEventListener("Event_OnSettingsMinimapScaleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapScaleChanged));
		EventManager.AddEventListener("Event_OnSettingsGlobalStickSensitivityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsGlobalStickSensitivityChanged));
		EventManager.AddEventListener("Event_OnSettingsHorizontalStickSensitivityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsHorizontalStickSensitivityChanged));
		EventManager.AddEventListener("Event_OnSettingsVerticalStickSensitivityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsVerticalStickSensitivityChanged));
		EventManager.AddEventListener("Event_OnSettingsLookSensitivityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsLookSensitivityChanged));
		EventManager.AddEventListener("Event_OnSettingsGlobalVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsGlobalVolumeChanged));
		EventManager.AddEventListener("Event_OnSettingsAmbientVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsAmbientVolumeChanged));
		EventManager.AddEventListener("Event_OnSettingsGameVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsGameVolumeChanged));
		EventManager.AddEventListener("Event_OnSettingsVoiceVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsVoiceVolumeChanged));
		EventManager.AddEventListener("Event_OnSettingsUIVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsUIVolumeChanged));
		EventManager.AddEventListener("Event_OnSettingsFullScreenModeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsFullScreenModeChanged));
		EventManager.AddEventListener("Event_OnSettingsDisplayChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsDisplayChanged));
		EventManager.AddEventListener("Event_OnSettingsResolutionChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsResolutionChanged));
		EventManager.AddEventListener("Event_OnSettingsVSyncChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsVSyncChanged));
		EventManager.AddEventListener("Event_OnSettingsFpsLimitChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsFpsLimitChanged));
		EventManager.AddEventListener("Event_OnSettingsFovChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsFovChanged));
		EventManager.AddEventListener("Event_OnSettingsQualityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsQualityChanged));
		EventManager.AddEventListener("Event_OnSettingsMotionBlurChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMotionBlurChanged));
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0002B19C File Offset: 0x0002939C
	private static void AddAppearanceEventListeners()
	{
		EventManager.AddEventListener("Event_OnAppearanceTeamChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnAppearanceTeamChanged));
		EventManager.AddEventListener("Event_OnAppearanceRoleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnAppearanceRoleChanged));
		EventManager.AddEventListener("Event_OnAppearanceApplyForBothTeamsChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnAppearanceApplyForBothTeamsChanged));
		EventManager.AddEventListener("Event_OnAppearanceClickItem", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnAppearanceClickItem));
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0002B204 File Offset: 0x00029404
	private static void RemoveSettingsEventListeners()
	{
		EventManager.RemoveEventListener("Event_OnSettingsCameraAngleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsCameraAngleChanged));
		EventManager.RemoveEventListener("Event_OnSettingsHandednessChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsHandednessChanged));
		EventManager.RemoveEventListener("Event_OnSettingsShowPuckSilhouetteChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowPuckSilhouetteChanged));
		EventManager.RemoveEventListener("Event_OnSettingsShowPuckOutlineChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowPuckOutlineChanged));
		EventManager.RemoveEventListener("Event_OnSettingsShowPuckElevationChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowPuckElevationChanged));
		EventManager.RemoveEventListener("Event_OnSettingsShowPlayerUsernamesChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowPlayerUsernamesChanged));
		EventManager.RemoveEventListener("Event_OnSettingsPlayerUsernamesFadeThresholdChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsPlayerUsernamesFadeThresholdChanged));
		EventManager.RemoveEventListener("Event_OnSettingsUseNetworkSmoothingChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsUseNetworkSmoothingChanged));
		EventManager.RemoveEventListener("Event_OnSettingsNetworkSmoothingStrengthChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsNetworkSmoothingStrengthChanged));
		EventManager.RemoveEventListener("Event_OnSettingsMaxMatchmakingPingChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMaxMatchmakingPingChanged));
		EventManager.RemoveEventListener("Event_OnSettingsFilterChatProfanityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsFilterChatProfanityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsUnitsChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsUnitsChanged));
		EventManager.RemoveEventListener("Event_OnSettingsShowGameUserInterfaceChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsShowGameUserInterfaceChanged));
		EventManager.RemoveEventListener("Event_OnSettingsUserInterfaceScaleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsUserInterfaceScaleChanged));
		EventManager.RemoveEventListener("Event_OnSettingsChatOpacityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsChatOpacityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsChatScaleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsChatScaleChanged));
		EventManager.RemoveEventListener("Event_OnSettingsMinimapOpacityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapOpacityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsMinimapBackgroundOpacityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapBackgroundOpacityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsMinimapHorizontalPositionChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapHorizontalPositionChanged));
		EventManager.RemoveEventListener("Event_OnSettingsMinimapVerticalPositionChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapVerticalPositionChanged));
		EventManager.RemoveEventListener("Event_OnSettingsMinimapScaleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMinimapScaleChanged));
		EventManager.RemoveEventListener("Event_OnSettingsGlobalStickSensitivityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsGlobalStickSensitivityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsHorizontalStickSensitivityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsHorizontalStickSensitivityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsVerticalStickSensitivityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsVerticalStickSensitivityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsLookSensitivityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsLookSensitivityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsGlobalVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsGlobalVolumeChanged));
		EventManager.RemoveEventListener("Event_OnSettingsAmbientVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsAmbientVolumeChanged));
		EventManager.RemoveEventListener("Event_OnSettingsGameVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsGameVolumeChanged));
		EventManager.RemoveEventListener("Event_OnSettingsVoiceVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsVoiceVolumeChanged));
		EventManager.RemoveEventListener("Event_OnSettingsUIVolumeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsUIVolumeChanged));
		EventManager.RemoveEventListener("Event_OnSettingsFullScreenModeChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsFullScreenModeChanged));
		EventManager.RemoveEventListener("Event_OnSettingsDisplayChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsDisplayChanged));
		EventManager.RemoveEventListener("Event_OnSettingsResolutionChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsResolutionChanged));
		EventManager.RemoveEventListener("Event_OnSettingsVSyncChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsVSyncChanged));
		EventManager.RemoveEventListener("Event_OnSettingsFpsLimitChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsFpsLimitChanged));
		EventManager.RemoveEventListener("Event_OnSettingsFovChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsFovChanged));
		EventManager.RemoveEventListener("Event_OnSettingsQualityChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsQualityChanged));
		EventManager.RemoveEventListener("Event_OnSettingsMotionBlurChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnSettingsMotionBlurChanged));
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x0002B558 File Offset: 0x00029758
	private static void RemoveAppearanceEventListeners()
	{
		EventManager.RemoveEventListener("Event_OnAppearanceTeamChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnAppearanceTeamChanged));
		EventManager.RemoveEventListener("Event_OnAppearanceRoleChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnAppearanceRoleChanged));
		EventManager.RemoveEventListener("Event_OnAppearanceApplyForBothTeamsChanged", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnAppearanceApplyForBothTeamsChanged));
		EventManager.RemoveEventListener("Event_OnAppearanceClickItem", new Action<Dictionary<string, object>>(SettingsManagerController.Event_OnAppearanceClickItem));
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0002B5BD File Offset: 0x000297BD
	private static void OnDebug1ActionPerformed(InputAction.CallbackContext context)
	{
		SettingsManager.UpdateDebug(!SettingsManager.Debug);
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x0002B5CC File Offset: 0x000297CC
	private static void Event_OnSettingsCameraAngleChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateCameraAngle((float)message["value"]);
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x0002B5E3 File Offset: 0x000297E3
	private static void Event_OnSettingsHandednessChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateHandedness(Utils.GetHandednessFromName((string)message["value"]));
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x0002B5FF File Offset: 0x000297FF
	private static void Event_OnSettingsShowPuckSilhouetteChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateShowPuckSilhouette((bool)message["value"]);
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x0002B616 File Offset: 0x00029816
	private static void Event_OnSettingsShowPuckOutlineChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateShowPuckOutline((bool)message["value"]);
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0002B62D File Offset: 0x0002982D
	private static void Event_OnSettingsShowPuckElevationChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateShowPuckElevation((bool)message["value"]);
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x0002B644 File Offset: 0x00029844
	private static void Event_OnSettingsShowPlayerUsernamesChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateShowPlayerUsernames((bool)message["value"]);
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0002B65B File Offset: 0x0002985B
	private static void Event_OnSettingsPlayerUsernamesFadeThresholdChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdatePlayerUsernamesFadeThreshold((float)message["value"]);
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x0002B672 File Offset: 0x00029872
	private static void Event_OnSettingsUseNetworkSmoothingChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateUseNetworkSmoothing((bool)message["value"]);
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x0002B689 File Offset: 0x00029889
	private static void Event_OnSettingsNetworkSmoothingStrengthChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateNetworkSmoothingStrength((int)message["value"]);
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x0002B6A0 File Offset: 0x000298A0
	private static void Event_OnSettingsMaxMatchmakingPingChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateMaxMatchmakingPing((int)message["value"]);
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x0002B6B7 File Offset: 0x000298B7
	private static void Event_OnSettingsFilterChatProfanityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateFilterChatProfanity((bool)message["value"]);
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x0002B6CE File Offset: 0x000298CE
	private static void Event_OnSettingsUnitsChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateUnits(Utils.GetUnitsFromName((string)message["value"]));
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x0002B6EA File Offset: 0x000298EA
	private static void Event_OnSettingsShowGameUserInterfaceChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateShowGameUserInterface((bool)message["value"]);
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x0002B701 File Offset: 0x00029901
	private static void Event_OnSettingsUserInterfaceScaleChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateUserInterfaceScale((float)message["value"]);
	}

	// Token: 0x06000901 RID: 2305 RVA: 0x0002B718 File Offset: 0x00029918
	private static void Event_OnSettingsChatOpacityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateChatOpacity((float)message["value"]);
	}

	// Token: 0x06000902 RID: 2306 RVA: 0x0002B72F File Offset: 0x0002992F
	private static void Event_OnSettingsChatScaleChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateChatScale((float)message["value"]);
	}

	// Token: 0x06000903 RID: 2307 RVA: 0x0002B746 File Offset: 0x00029946
	private static void Event_OnSettingsMinimapOpacityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateMinimapOpacity((float)message["value"]);
	}

	// Token: 0x06000904 RID: 2308 RVA: 0x0002B75D File Offset: 0x0002995D
	private static void Event_OnSettingsMinimapBackgroundOpacityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateMinimapBackgroundOpacity((float)message["value"]);
	}

	// Token: 0x06000905 RID: 2309 RVA: 0x0002B774 File Offset: 0x00029974
	private static void Event_OnSettingsMinimapHorizontalPositionChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateMinimapHorizontalPosition((float)message["value"]);
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x0002B78B File Offset: 0x0002998B
	private static void Event_OnSettingsMinimapVerticalPositionChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateMinimapVerticalPosition((float)message["value"]);
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x0002B7A2 File Offset: 0x000299A2
	private static void Event_OnSettingsMinimapScaleChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateMinimapScale((float)message["value"]);
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x0002B7B9 File Offset: 0x000299B9
	private static void Event_OnSettingsGlobalStickSensitivityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateGlobalStickSensitivity((float)message["value"]);
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x0002B7D0 File Offset: 0x000299D0
	private static void Event_OnSettingsHorizontalStickSensitivityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateHorizontalStickSensitivity((float)message["value"]);
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x0002B7E7 File Offset: 0x000299E7
	private static void Event_OnSettingsVerticalStickSensitivityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateVerticalStickSensitivity((float)message["value"]);
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x0002B7FE File Offset: 0x000299FE
	private static void Event_OnSettingsLookSensitivityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateLookSensitivity((float)message["value"]);
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x0002B815 File Offset: 0x00029A15
	private static void Event_OnSettingsGlobalVolumeChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateGlobalVolume((float)message["value"]);
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x0002B82C File Offset: 0x00029A2C
	private static void Event_OnSettingsAmbientVolumeChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateAmbientVolume((float)message["value"]);
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0002B843 File Offset: 0x00029A43
	private static void Event_OnSettingsGameVolumeChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateGameVolume((float)message["value"]);
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0002B85A File Offset: 0x00029A5A
	private static void Event_OnSettingsVoiceVolumeChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateVoiceVolume((float)message["value"]);
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0002B871 File Offset: 0x00029A71
	private static void Event_OnSettingsUIVolumeChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateUIVolume((float)message["value"]);
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0002B888 File Offset: 0x00029A88
	private static void Event_OnSettingsFullScreenModeChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateFullScreenMode(Utils.GetFullScreenModeFromName((string)message["value"]));
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x0002B8A4 File Offset: 0x00029AA4
	private static void Event_OnSettingsDisplayChanged(Dictionary<string, object> message)
	{
		string text = (string)message["value"];
		int displayIndexFromName = Utils.GetDisplayIndexFromName(text);
		if (displayIndexFromName == -1)
		{
			SettingsManagerController.Logger.Warning("Could not find display index for display name " + text + ", skipping update");
			return;
		}
		SettingsManager.UpdateDisplayIndex(displayIndexFromName);
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x0002B8F0 File Offset: 0x00029AF0
	private static void Event_OnSettingsResolutionChanged(Dictionary<string, object> message)
	{
		string text = (string)message["value"];
		int resolutionIndexFromName = Utils.GetResolutionIndexFromName(text);
		if (resolutionIndexFromName == -1)
		{
			SettingsManagerController.Logger.Warning("Could not find resolution index for resolution name " + text + ", skipping update");
			return;
		}
		SettingsManager.UpdateResolutionIndex(resolutionIndexFromName);
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x0002B93A File Offset: 0x00029B3A
	private static void Event_OnSettingsVSyncChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateVSync((bool)message["value"]);
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0002B951 File Offset: 0x00029B51
	private static void Event_OnSettingsFpsLimitChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateFpsLimit((int)message["value"]);
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0002B968 File Offset: 0x00029B68
	private static void Event_OnSettingsFovChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateFov((float)message["value"]);
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0002B97F File Offset: 0x00029B7F
	private static void Event_OnSettingsQualityChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateQuality(Utils.GetApplicationQualityFromName((string)message["value"]));
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0002B99B File Offset: 0x00029B9B
	private static void Event_OnSettingsMotionBlurChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateMotionBlur((bool)message["value"]);
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x0002B9B2 File Offset: 0x00029BB2
	private static void Event_OnAppearanceTeamChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateTeam(Utils.GetTeamFromName((string)message["value"]));
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x0002B9CE File Offset: 0x00029BCE
	private static void Event_OnAppearanceRoleChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateRole(Utils.GetRoleFromName((string)message["value"]));
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x0002B9EA File Offset: 0x00029BEA
	private static void Event_OnAppearanceApplyForBothTeamsChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateApplyForBothTeams((bool)message["value"]);
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x0002BA04 File Offset: 0x00029C04
	private static void Event_OnAppearanceClickItem(Dictionary<string, object> message)
	{
		Item item = (Item)message["item"];
		AppearanceCategory appearanceCategory = (AppearanceCategory)message["category"];
		AppearanceSubcategory appearanceSubcategory = (AppearanceSubcategory)message["subcategory"];
		PlayerTeam playerTeam = (PlayerTeam)message["team"];
		PlayerRole role = (PlayerRole)message["role"];
		if (!item.IsOwned)
		{
			return;
		}
		PlayerTeam team = (playerTeam == PlayerTeam.Blue) ? PlayerTeam.Red : PlayerTeam.Blue;
		switch (appearanceSubcategory)
		{
		case AppearanceSubcategory.Headgear:
			SettingsManager.UpdateHeadgearID(playerTeam, role, item.id);
			if (SettingsManager.ApplyForBothTeams)
			{
				SettingsManager.UpdateHeadgearID(team, role, item.id);
				return;
			}
			break;
		case AppearanceSubcategory.Flags:
			SettingsManager.UpdateFlagID(item.id);
			return;
		case AppearanceSubcategory.Mustaches:
			SettingsManager.UpdateMustacheID(item.id);
			return;
		case AppearanceSubcategory.Beards:
			SettingsManager.UpdateBeardID(item.id);
			return;
		case AppearanceSubcategory.Jerseys:
			SettingsManager.UpdateJerseyID(playerTeam, role, item.id);
			if (SettingsManager.ApplyForBothTeams)
			{
				SettingsManager.UpdateJerseyID(team, role, item.id);
				return;
			}
			break;
		case AppearanceSubcategory.StickSkins:
			SettingsManager.UpdateStickSkinID(playerTeam, role, item.id);
			if (SettingsManager.ApplyForBothTeams)
			{
				SettingsManager.UpdateStickSkinID(team, role, item.id);
				return;
			}
			break;
		case AppearanceSubcategory.StickShaftTapes:
			SettingsManager.UpdateStickShaftTapeID(playerTeam, role, item.id);
			if (SettingsManager.ApplyForBothTeams)
			{
				SettingsManager.UpdateStickShaftTapeID(team, role, item.id);
				return;
			}
			break;
		case AppearanceSubcategory.StickBladeTapes:
			SettingsManager.UpdateStickBladeTapeID(playerTeam, role, item.id);
			if (SettingsManager.ApplyForBothTeams)
			{
				SettingsManager.UpdateStickBladeTapeID(team, role, item.id);
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x0002BB75 File Offset: 0x00029D75
	private static void Event_OnDisplayIndexChanged(Dictionary<string, object> message)
	{
		SettingsManager.UpdateResolutionIndex(-1);
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x0002BB7D File Offset: 0x00029D7D
	private static void Event_OnIsDisplayChangeInProgressChanged(Dictionary<string, object> message)
	{
		if ((bool)message["isDisplayChangeInProgress"])
		{
			return;
		}
		if (SettingsManager.ResolutionIndex == -1)
		{
			SettingsManager.UpdateResolutionIndex(Utils.GetResolutions().Count - 1);
		}
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x0002BBAB File Offset: 0x00029DAB
	private static void Event_OnBaseCameraEnabled(Dictionary<string, object> message)
	{
		((BaseCamera)message["baseCamera"]).SetFieldOfView(SettingsManager.Fov);
	}

	// Token: 0x06000920 RID: 2336 RVA: 0x0002BBC7 File Offset: 0x00029DC7
	private static void Event_OnPopupClickOk(Dictionary<string, object> message)
	{
		if (((Popup)message["popup"]).Name == "settingsResetToDefault")
		{
			SettingsManager.ResetToDefault();
		}
		EventManager.TriggerEvent("Event_OnSettingsResetToDefault", null);
	}

	// Token: 0x04000568 RID: 1384
	private static readonly Logger Logger = new Logger("SettingsManagerController");
}
