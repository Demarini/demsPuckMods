using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x020002C2 RID: 706
public class AreaMarkerPool
{
	// Token: 0x060016E7 RID: 5863 RVA: 0x00037F6A File Offset: 0x0003616A
	public AreaMarkerPool(GameObject cylinderPrefab, GameObject boxPrefab)
	{
		this.cylinderPrefab = cylinderPrefab;
		this.boxPrefab = boxPrefab;
	}

	// Token: 0x060016E8 RID: 5864 RVA: 0x00037FA4 File Offset: 0x000361A4
	public void Show(IReadOnlyList<MarkerArea> areas)
	{
		for (int i = this.markers.Count - 1; i >= areas.Count; i--)
		{
			this.StoreMarker(this.markers[i]);
			this.markers.RemoveAt(i);
		}
		for (int j = 0; j < areas.Count; j++)
		{
			MarkerArea area = areas[j];
			if (j == this.markers.Count)
			{
				this.markers.Add(this.TakeMarker(area.Shape));
			}
			else if (this.markers[j].GameObject == null || this.markers[j].Shape != area.Shape)
			{
				this.ReplaceMarker(j, area.Shape);
			}
			this.PlaceMarker(this.markers[j], area);
		}
	}

	// Token: 0x060016E9 RID: 5865 RVA: 0x0003808D File Offset: 0x0003628D
	public void Clear()
	{
		AreaMarkerPool.DestroyMarkers(this.markers);
		AreaMarkerPool.DestroyMarkers(this.spareMarkers);
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x000380A8 File Offset: 0x000362A8
	private void PlaceMarker(AreaMarkerPool.Marker marker, MarkerArea area)
	{
		Transform transform = marker.GameObject.transform;
		float num = 0.02f;
		float num2 = area.Height ?? marker.DefaultHeight;
		transform.SetPositionAndRotation(area.Position + Vector3.up * num, area.Rotation);
		transform.localScale = new Vector3(area.Size.x - num * 2f, num2 / marker.DefaultHeight, area.Size.y - num * 2f);
		this.propertyBlock.Clear();
		this.propertyBlock.SetFloat(MarkerConstants.MARKER_OPACITY_ID, area.Opacity);
		this.propertyBlock.SetFloat(MarkerConstants.MARKER_HEIGHT_ID, num2);
		if (area.Color != null)
		{
			MaterialPropertyBlock materialPropertyBlock = this.propertyBlock;
			int marker_COLOR_ID = MarkerConstants.MARKER_COLOR_ID;
			Color value = area.Color.Value;
			value.a = marker.DefaultAlpha;
			materialPropertyBlock.SetColor(marker_COLOR_ID, value);
		}
		marker.Renderer.SetPropertyBlock(this.propertyBlock);
	}

	// Token: 0x060016EB RID: 5867 RVA: 0x000381D0 File Offset: 0x000363D0
	private AreaMarkerPool.Marker TakeMarker(MarkerShape shape)
	{
		for (int i = this.spareMarkers.Count - 1; i >= 0; i--)
		{
			AreaMarkerPool.Marker result = this.spareMarkers[i];
			if (!(result.GameObject != null) || result.Shape == shape)
			{
				this.spareMarkers.RemoveAt(i);
				if (!(result.GameObject == null))
				{
					result.GameObject.SetActive(true);
					return result;
				}
			}
		}
		return this.CreateMarker(shape);
	}

	// Token: 0x060016EC RID: 5868 RVA: 0x0003824C File Offset: 0x0003644C
	private AreaMarkerPool.Marker CreateMarker(MarkerShape shape)
	{
		GameObject gameObject = Object.Instantiate<GameObject>((shape == MarkerShape.Cylinder) ? this.cylinderPrefab : this.boxPrefab);
		Renderer componentInChildren = gameObject.GetComponentInChildren<Renderer>();
		Material sharedMaterial = componentInChildren.sharedMaterial;
		return new AreaMarkerPool.Marker(gameObject, shape, componentInChildren, sharedMaterial.GetFloat(MarkerConstants.MARKER_HEIGHT_ID), sharedMaterial.GetColor(MarkerConstants.MARKER_COLOR_ID).a);
	}

	// Token: 0x060016ED RID: 5869 RVA: 0x0003829F File Offset: 0x0003649F
	private void ReplaceMarker(int index, MarkerShape shape)
	{
		this.StoreMarker(this.markers[index]);
		this.markers[index] = this.TakeMarker(shape);
	}

	// Token: 0x060016EE RID: 5870 RVA: 0x000382C6 File Offset: 0x000364C6
	private void StoreMarker(AreaMarkerPool.Marker marker)
	{
		if (marker.GameObject == null)
		{
			return;
		}
		marker.GameObject.SetActive(false);
		this.spareMarkers.Add(marker);
	}

	// Token: 0x060016EF RID: 5871 RVA: 0x000382F4 File Offset: 0x000364F4
	private static void DestroyMarkers(List<AreaMarkerPool.Marker> destroyedMarkers)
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

	// Token: 0x04000889 RID: 2185
	private readonly GameObject cylinderPrefab;

	// Token: 0x0400088A RID: 2186
	private readonly GameObject boxPrefab;

	// Token: 0x0400088B RID: 2187
	private readonly List<AreaMarkerPool.Marker> markers = new List<AreaMarkerPool.Marker>();

	// Token: 0x0400088C RID: 2188
	private readonly List<AreaMarkerPool.Marker> spareMarkers = new List<AreaMarkerPool.Marker>();

	// Token: 0x0400088D RID: 2189
	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	// Token: 0x020002C3 RID: 707
	private readonly struct Marker : IEquatable<AreaMarkerPool.Marker>
	{
		// Token: 0x060016F0 RID: 5872 RVA: 0x00038343 File Offset: 0x00036543
		public Marker(GameObject GameObject, MarkerShape Shape, Renderer Renderer, float DefaultHeight, float DefaultAlpha)
		{
			this.GameObject = GameObject;
			this.Shape = Shape;
			this.Renderer = Renderer;
			this.DefaultHeight = DefaultHeight;
			this.DefaultAlpha = DefaultAlpha;
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x0003836A File Offset: 0x0003656A
		// (set) Token: 0x060016F2 RID: 5874 RVA: 0x00038372 File Offset: 0x00036572
		public GameObject GameObject { get; set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x0003837B File Offset: 0x0003657B
		// (set) Token: 0x060016F4 RID: 5876 RVA: 0x00038383 File Offset: 0x00036583
		public MarkerShape Shape { get; set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060016F5 RID: 5877 RVA: 0x0003838C File Offset: 0x0003658C
		// (set) Token: 0x060016F6 RID: 5878 RVA: 0x00038394 File Offset: 0x00036594
		public Renderer Renderer { get; set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x060016F7 RID: 5879 RVA: 0x0003839D File Offset: 0x0003659D
		// (set) Token: 0x060016F8 RID: 5880 RVA: 0x000383A5 File Offset: 0x000365A5
		public float DefaultHeight { get; set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x060016F9 RID: 5881 RVA: 0x000383AE File Offset: 0x000365AE
		// (set) Token: 0x060016FA RID: 5882 RVA: 0x000383B6 File Offset: 0x000365B6
		public float DefaultAlpha { get; set; }

		// Token: 0x060016FB RID: 5883 RVA: 0x000383C0 File Offset: 0x000365C0
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Marker");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x0003840C File Offset: 0x0003660C
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("GameObject = ");
			builder.Append(this.GameObject);
			builder.Append(", Shape = ");
			builder.Append(this.Shape.ToString());
			builder.Append(", Renderer = ");
			builder.Append(this.Renderer);
			builder.Append(", DefaultHeight = ");
			builder.Append(this.DefaultHeight.ToString());
			builder.Append(", DefaultAlpha = ");
			builder.Append(this.DefaultAlpha.ToString());
			return true;
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x000384C1 File Offset: 0x000366C1
		[CompilerGenerated]
		public static bool operator !=(AreaMarkerPool.Marker left, AreaMarkerPool.Marker right)
		{
			return !(left == right);
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x000384CD File Offset: 0x000366CD
		[CompilerGenerated]
		public static bool operator ==(AreaMarkerPool.Marker left, AreaMarkerPool.Marker right)
		{
			return left.Equals(right);
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x000384D8 File Offset: 0x000366D8
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<GameObject>.Default.GetHashCode(this.<GameObject>k__BackingField) * -1521134295 + EqualityComparer<MarkerShape>.Default.GetHashCode(this.<Shape>k__BackingField)) * -1521134295 + EqualityComparer<Renderer>.Default.GetHashCode(this.<Renderer>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<DefaultHeight>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<DefaultAlpha>k__BackingField);
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x00038551 File Offset: 0x00036751
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is AreaMarkerPool.Marker && this.Equals((AreaMarkerPool.Marker)obj);
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x0003856C File Offset: 0x0003676C
		[CompilerGenerated]
		public bool Equals(AreaMarkerPool.Marker other)
		{
			return EqualityComparer<GameObject>.Default.Equals(this.<GameObject>k__BackingField, other.<GameObject>k__BackingField) && EqualityComparer<MarkerShape>.Default.Equals(this.<Shape>k__BackingField, other.<Shape>k__BackingField) && EqualityComparer<Renderer>.Default.Equals(this.<Renderer>k__BackingField, other.<Renderer>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<DefaultHeight>k__BackingField, other.<DefaultHeight>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<DefaultAlpha>k__BackingField, other.<DefaultAlpha>k__BackingField);
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x000385F1 File Offset: 0x000367F1
		[CompilerGenerated]
		public void Deconstruct(out GameObject GameObject, out MarkerShape Shape, out Renderer Renderer, out float DefaultHeight, out float DefaultAlpha)
		{
			GameObject = this.GameObject;
			Shape = this.Shape;
			Renderer = this.Renderer;
			DefaultHeight = this.DefaultHeight;
			DefaultAlpha = this.DefaultAlpha;
		}
	}
}
