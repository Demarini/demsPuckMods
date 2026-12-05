using System;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class ValidatedInput : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		public override object CreateInstance()
		{
			return new ValidatedInput();
		}
	}

	private string error;

	public string Error
	{
		get
		{
			return error;
		}
		set
		{
			if (!(error == value))
			{
				error = value;
				EnableInClassList("invalid", !IsValid);
				this.Q<Label>("Error").text = error ?? string.Empty;
			}
		}
	}

	public bool IsValid => string.IsNullOrEmpty(error);
}
