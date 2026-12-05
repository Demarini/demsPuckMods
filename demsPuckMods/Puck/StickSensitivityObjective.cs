using System;
using UnityEngine;

// Token: 0x02000519 RID: 1305
public class StickSensitivityObjective : SettingsObjective
{
	// Token: 0x06002F02 RID: 12034 RVA: 0x00079BA8 File Offset: 0x00077DA8
	public StickSensitivityObjective(string instruction, params UIHighlight[] highlights) : base(instruction, highlights)
	{
	}

	// Token: 0x06002F03 RID: 12035 RVA: 0x0007A648 File Offset: 0x00078848
	public override bool TryGetSlider(out float lowValue, out float highValue, out float value)
	{
		lowValue = 0f;
		highValue = 1f;
		value = SettingsManager.GlobalStickSensitivity;
		return true;
	}

	// Token: 0x06002F04 RID: 12036 RVA: 0x0007A660 File Offset: 0x00078860
	public override void HandleAdjust(int direction)
	{
		base.HandleAdjust(direction);
		float value = Mathf.Round(SettingsManager.GlobalStickSensitivity * 100f) + (float)direction;
		float max = 100f;
		EventManager.Trigger<SettingsGlobalStickSensitivityChangeRequested>(new SettingsGlobalStickSensitivityChangeRequested(Mathf.Clamp(value, 1f, max) / 100f));
	}

	// Token: 0x040011E7 RID: 4583
	private const float StepsPerUnit = 100f;

	// Token: 0x040011E8 RID: 4584
	private const float LowestStep = 1f;
}
