using System;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Badge : Label
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : Label.UxmlSerializedData
	{
		public override object CreateInstance()
		{
			return new Badge();
		}
	}

	public Badge()
	{
		AddToClassList("badge");
		base.pickingMode = PickingMode.Ignore;
	}
}
