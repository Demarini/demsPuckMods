using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class WorldAnchor : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		public override object CreateInstance()
		{
			return new WorldAnchor();
		}
	}

	public WorldAnchor()
	{
		AddToClassList("worldAnchor");
		base.pickingMode = PickingMode.Ignore;
	}

	public void Follow(Camera camera, Vector3 worldPosition)
	{
		VisualElement visualElement = base.hierarchy.parent;
		if (base.panel != null && visualElement != null)
		{
			bool isBehindCamera;
			Vector2 p = UIUtils.WorldToPanel(base.panel, camera, worldPosition, out isBehindCamera);
			Vector2 vector = visualElement.WorldToLocal(p);
			base.style.left = vector.x;
			base.style.top = vector.y;
			base.style.visibility = (isBehindCamera ? ((StyleEnum<Visibility>)Visibility.Hidden) : ((StyleEnum<Visibility>)StyleKeyword.Null));
		}
	}
}
