using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class SettingRow<TControl, TValue> : ISettingRow where TControl : BaseField<TValue>
{
	private readonly string name;

	private readonly Func<TValue> getValue;

	private readonly Action<TValue> request;

	private readonly Action<TControl> setUp;

	private TControl control;

	public SettingRow(string name, Func<TValue> getValue, Action<TValue> request, Action<TControl> setUp = null)
	{
		this.name = name;
		this.getValue = getValue;
		this.request = request;
		this.setUp = setUp;
	}

	public void Bind(VisualElement root)
	{
		control = root.Q(name).Q<TControl>();
		setUp?.Invoke(control);
		control.RegisterValueChangedCallback(delegate(ChangeEvent<TValue> changeEvent)
		{
			request(changeEvent.newValue);
		});
	}

	public void Paint()
	{
		if (!UIUtils.IsBeingEdited(control))
		{
			control.SetValueWithoutNotify(getValue());
		}
	}
}
public static class SettingRow
{
	public static ISettingRow Dropdown<TValue>(string name, Func<List<string>> getChoices, Func<TValue, string> toName, Func<string, TValue> fromName, Func<TValue> getValue, Action<TValue> request)
	{
		Action<DropdownField> setUp = ((getChoices == null) ? null : ((Action<DropdownField>)delegate(DropdownField dropdown)
		{
			dropdown.choices = getChoices();
		}));
		return new SettingRow<DropdownField, string>(name, () => toName(getValue()), delegate(string choice)
		{
			request(fromName(choice));
		}, setUp);
	}
}
