using UnityEngine;

public class StickControlLesson : TutorialLesson
{
	private const string SettingsTip = "Press {Pause} to change this in Settings at any time";

	private static readonly Vector2 RightOnIceAim = new Vector2(40f, 60f);

	private static readonly Vector2 LeftOnIceAim = new Vector2(40f, -60f);

	private static readonly Vector2 CenterRaisedAim = new Vector2(0f, 0f);

	private static readonly Vector2 CenterOnIceAim = new Vector2(40f, 0f);

	public StickControlLesson()
		: base("STICK CONTROL", new HandednessObjective("Press {Arrow Left} or {Arrow Right} to choose the side you hold your stick on", UIHighlight.SettingsGameTab, UIHighlight.SettingsHandedness)
		{
			Tips = new string[1] { "Press {Pause} to change this in Settings at any time" }
		}, new StickPoseObjective("Use {<Mouse>/delta} to move your stick", RightOnIceAim, LeftOnIceAim, CenterRaisedAim, CenterOnIceAim), new StickSensitivityObjective("Press {Arrow Left} or {Arrow Right} to adjust your stick sensitivity", UIHighlight.SettingsControlsTab, UIHighlight.SettingsStickSensitivity)
		{
			Details = new string[1] { "A good baseline matches your mousepad's edges to the stick's limits" },
			Tips = new string[1] { "Press {Pause} to change this in Settings at any time" }
		})
	{
	}
}
