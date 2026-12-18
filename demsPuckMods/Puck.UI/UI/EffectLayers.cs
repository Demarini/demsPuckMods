using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

public class EffectLayers : Manipulator
{
	private readonly VisualElement[] layers;

	public EffectLayers(params VisualElement[] layers)
	{
		this.layers = layers;
		for (int i = 0; i < layers.Length; i++)
		{
			layers[i].AddToClassList("effectLayer");
		}
	}

	protected override void RegisterCallbacksOnTarget()
	{
		base.target.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		if (HasArea(base.target.layout))
		{
			AttachLayers();
		}
	}

	protected override void UnregisterCallbacksFromTarget()
	{
		base.target.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		AttachLayers();
	}

	private void AttachLayers()
	{
		for (int i = 0; i < layers.Length; i++)
		{
			if (layers[i].hierarchy.parent != base.target)
			{
				base.target.hierarchy.Insert(i, layers[i]);
			}
		}
	}

	private void DetachLayers()
	{
		VisualElement[] array = layers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].RemoveFromHierarchy();
		}
	}

	private static bool HasArea(Rect rect)
	{
		if (rect.width > 0f)
		{
			return rect.height > 0f;
		}
		return false;
	}

	private void OnGeometryChanged(GeometryChangedEvent geometryChangedEvent)
	{
		if (HasArea(geometryChangedEvent.newRect))
		{
			AttachLayers();
		}
		else
		{
			DetachLayers();
		}
	}
}
