using System;
using UI;
using UnityEngine.UIElements;

public class CurvedSliderSettingRow : ISettingRow
{
	private readonly string name;

	private readonly Func<int> getValue;

	private readonly Action<int> request;

	private CurvedSlider slider;

	public CurvedSliderSettingRow(string name, Func<int> getValue, Action<int> request)
	{
		this.name = name;
		this.getValue = getValue;
		this.request = request;
	}

	public void Bind(VisualElement root)
	{
		slider = root.Q(name).Q<CurvedSlider>();
		CurvedSlider curvedSlider = slider;
		curvedSlider.MappedValueChanged = (Action<int>)Delegate.Combine(curvedSlider.MappedValueChanged, (Action<int>)delegate(int value)
		{
			request(value);
		});
	}

	public void Paint()
	{
		if (!UIUtils.IsBeingEdited(slider))
		{
			slider.SetMappedValueWithoutNotify(getValue());
		}
	}
}
