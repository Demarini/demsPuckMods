using System;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class LoadingBody : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		public override object CreateInstance()
		{
			return new LoadingBody();
		}
	}

	private readonly VisualElement content = new VisualElement
	{
		name = "BodyContent"
	};

	private readonly VisualElement spinnerArea = new VisualElement
	{
		name = "Loading",
		pickingMode = PickingMode.Ignore
	};

	public override VisualElement contentContainer => content;

	public LoadingBody()
	{
		AddToClassList("loadingBody");
		content.AddToClassList("loadingBodyContent");
		spinnerArea.AddToClassList("loadingBodySpinner");
		spinnerArea.Add(new Spinner());
		base.hierarchy.Add(content);
		base.hierarchy.Add(spinnerArea);
	}

	public void Paint(LoadPhase phase)
	{
		UIUtils.SetShown(spinnerArea, phase == LoadPhase.Loading);
	}
}
