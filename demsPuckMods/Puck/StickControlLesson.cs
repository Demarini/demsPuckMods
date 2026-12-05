using System;
using UnityEngine;

// Token: 0x020004FE RID: 1278
public class StickControlLesson : TutorialLesson
{
	// Token: 0x06002E9F RID: 11935 RVA: 0x00079764 File Offset: 0x00077964
	public StickControlLesson() : base("STICK CONTROL", new TutorialObjective[]
	{
		new HandednessObjective("Press {Arrow Left} or {Arrow Right} to choose the side you hold your stick on", new UIHighlight[]
		{
			UIHighlight.SettingsGameTab,
			UIHighlight.SettingsHandedness
		})
		{
			Tips = new string[]
			{
				"Press {Pause} to change this in Settings at any time"
			}
		},
		new StickPoseObjective("Use {<Mouse>/delta} to move your stick", new Vector2[]
		{
			StickControlLesson.RightOnIceAim,
			StickControlLesson.LeftOnIceAim,
			StickControlLesson.CenterRaisedAim,
			StickControlLesson.CenterOnIceAim
		}),
		new StickSensitivityObjective("Press {Arrow Left} or {Arrow Right} to adjust your stick sensitivity", new UIHighlight[]
		{
			UIHighlight.SettingsControlsTab,
			UIHighlight.SettingsStickSensitivity
		})
		{
			Details = new string[]
			{
				"A good baseline matches your mousepad's edges to the stick's limits"
			},
			Tips = new string[]
			{
				"Press {Pause} to change this in Settings at any time"
			}
		}
	})
	{
	}

	// Token: 0x040011C2 RID: 4546
	private const string SettingsTip = "Press {Pause} to change this in Settings at any time";

	// Token: 0x040011C3 RID: 4547
	private static readonly Vector2 RightOnIceAim = new Vector2(40f, 60f);

	// Token: 0x040011C4 RID: 4548
	private static readonly Vector2 LeftOnIceAim = new Vector2(40f, -60f);

	// Token: 0x040011C5 RID: 4549
	private static readonly Vector2 CenterRaisedAim = new Vector2(0f, 0f);

	// Token: 0x040011C6 RID: 4550
	private static readonly Vector2 CenterOnIceAim = new Vector2(40f, 0f);
}
