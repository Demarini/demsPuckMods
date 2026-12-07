using UnityEngine;

public class StickSensitivityObjective : SettingsObjective
{
	private const float StepsPerUnit = 100f;

	private const float LowestStep = 1f;

	public StickSensitivityObjective(string instruction, params UIHighlight[] highlights)
		: base(instruction, highlights)
	{
	}

	public override bool TryGetSlider(out float lowValue, out float highValue, out float value)
	{
		lowValue = 0f;
		highValue = 1f;
		value = SettingsManager.GlobalStickSensitivity;
		return true;
	}

	public override void HandleAdjust(int direction)
	{
		base.HandleAdjust(direction);
		float value = Mathf.Round(SettingsManager.GlobalStickSensitivity * 100f) + (float)direction;
		float max = 100f;
		EventManager.Trigger(new SettingsGlobalStickSensitivityChangeRequested(Mathf.Clamp(value, 1f, max) / 100f));
	}
}
