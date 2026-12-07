using System.Collections.Generic;
using UnityEngine;

public class AreaMarkerPool
{
	private readonly record struct Marker(GameObject GameObject, MarkerShape Shape, Renderer Renderer, float DefaultHeight, float DefaultAlpha);

	private readonly GameObject cylinderPrefab;

	private readonly GameObject boxPrefab;

	private readonly List<Marker> markers = new List<Marker>();

	private readonly List<Marker> spareMarkers = new List<Marker>();

	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	public AreaMarkerPool(GameObject cylinderPrefab, GameObject boxPrefab)
	{
		this.cylinderPrefab = cylinderPrefab;
		this.boxPrefab = boxPrefab;
	}

	public void Show(IReadOnlyList<MarkerArea> areas)
	{
		for (int num = markers.Count - 1; num >= areas.Count; num--)
		{
			StoreMarker(markers[num]);
			markers.RemoveAt(num);
		}
		for (int i = 0; i < areas.Count; i++)
		{
			MarkerArea area = areas[i];
			if (i == markers.Count)
			{
				markers.Add(TakeMarker(area.Shape));
			}
			else if (markers[i].GameObject == null || markers[i].Shape != area.Shape)
			{
				ReplaceMarker(i, area.Shape);
			}
			PlaceMarker(markers[i], area);
		}
	}

	public void Clear()
	{
		DestroyMarkers(markers);
		DestroyMarkers(spareMarkers);
	}

	private void PlaceMarker(Marker marker, MarkerArea area)
	{
		Transform transform = marker.GameObject.transform;
		float num = 0.02f;
		float num2 = area.Height ?? marker.DefaultHeight;
		transform.SetPositionAndRotation(area.Position + Vector3.up * num, area.Rotation);
		transform.localScale = new Vector3(area.Size.x - num * 2f, num2 / marker.DefaultHeight, area.Size.y - num * 2f);
		propertyBlock.Clear();
		propertyBlock.SetFloat(MarkerConstants.MARKER_OPACITY_ID, area.Opacity);
		propertyBlock.SetFloat(MarkerConstants.MARKER_HEIGHT_ID, num2);
		if (area.Color.HasValue)
		{
			MaterialPropertyBlock materialPropertyBlock = propertyBlock;
			int mARKER_COLOR_ID = MarkerConstants.MARKER_COLOR_ID;
			Color value = area.Color.Value;
			value.a = marker.DefaultAlpha;
			materialPropertyBlock.SetColor(mARKER_COLOR_ID, value);
		}
		marker.Renderer.SetPropertyBlock(propertyBlock);
	}

	private Marker TakeMarker(MarkerShape shape)
	{
		for (int num = spareMarkers.Count - 1; num >= 0; num--)
		{
			Marker result = spareMarkers[num];
			if (!(result.GameObject != null) || result.Shape == shape)
			{
				spareMarkers.RemoveAt(num);
				if (!(result.GameObject == null))
				{
					result.GameObject.SetActive(value: true);
					return result;
				}
			}
		}
		return CreateMarker(shape);
	}

	private Marker CreateMarker(MarkerShape shape)
	{
		GameObject gameObject = Object.Instantiate((shape == MarkerShape.Cylinder) ? cylinderPrefab : boxPrefab);
		Renderer componentInChildren = gameObject.GetComponentInChildren<Renderer>();
		Material sharedMaterial = componentInChildren.sharedMaterial;
		return new Marker(gameObject, shape, componentInChildren, sharedMaterial.GetFloat(MarkerConstants.MARKER_HEIGHT_ID), sharedMaterial.GetColor(MarkerConstants.MARKER_COLOR_ID).a);
	}

	private void ReplaceMarker(int index, MarkerShape shape)
	{
		StoreMarker(markers[index]);
		markers[index] = TakeMarker(shape);
	}

	private void StoreMarker(Marker marker)
	{
		if (!(marker.GameObject == null))
		{
			marker.GameObject.SetActive(value: false);
			spareMarkers.Add(marker);
		}
	}

	private static void DestroyMarkers(List<Marker> destroyedMarkers)
	{
		for (int i = 0; i < destroyedMarkers.Count; i++)
		{
			if (destroyedMarkers[i].GameObject != null)
			{
				Object.Destroy(destroyedMarkers[i].GameObject);
			}
		}
		destroyedMarkers.Clear();
	}
}
