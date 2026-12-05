using System;
using UnityEngine;
using UnityEngine.UIElements;

public class MinimapMarkerRow
{
	private const string RootClass = "minimapMarker";

	private const string OverlayClass = "minimapMarkerOverlay";

	private const string IconAnchorClass = "minimapMarkerIconAnchor";

	private const string IconClass = "minimapMarkerIcon";

	private const int ArcSegments = 24;

	private const float SectorFillOpacity = 0.25f;

	private const float SectorLineWidth = 1f;

	private const float AimSpotRadius = 2f;

	private const float IconOutlineWidth = 1f;

	private const float IconForwardDegrees = 180f;

	private static readonly Color IconOutlineColor = new Color(0f, 0f, 0f, 0.6f);

	private readonly MinimapMarker marker;

	private readonly Func<Vector3, PlayerTeam, Vector2> getOffset;

	private readonly VisualElement overlay;

	private readonly VisualElement iconAnchor;

	private readonly VisualElement icon;

	private MarkerSector? paintedSector;

	private PlayerTeam paintedLocalTeam;

	public VisualElement Root { get; }

	public MinimapMarkerRow(MinimapMarker marker, Func<Vector3, PlayerTeam, Vector2> getOffset)
	{
		this.marker = marker;
		this.getOffset = getOffset;
		Root = CreateElement("minimapMarker");
		overlay = CreateElement("minimapMarkerOverlay");
		iconAnchor = CreateElement("minimapMarkerIconAnchor");
		icon = CreateElement("minimapMarkerIcon");
		overlay.generateVisualContent = PaintOverlay;
		icon.generateVisualContent = PaintIcon;
		iconAnchor.Add(icon);
		Root.Add(overlay);
		Root.Add(iconAnchor);
	}

	public void Paint()
	{
		UIUtils.SetTeamClass(Root, marker.Team);
		icon.MarkDirtyRepaint();
		overlay.MarkDirtyRepaint();
	}

	public void Follow(PlayerTeam localTeam)
	{
		Transform transform = marker.transform;
		Vector2 vector = getOffset(transform.position, localTeam);
		iconAnchor.style.translate = new Translate(vector.x, vector.y);
		if (marker.IsTurnedWithObject)
		{
			icon.style.rotate = new Rotate(GetIconRotation(transform.eulerAngles.y, localTeam));
		}
		MarkerSector? sector = marker.Sector;
		MarkerSector? markerSector = sector;
		MarkerSector? markerSector2 = paintedSector;
		if (markerSector.HasValue != markerSector2.HasValue || (markerSector.HasValue && !(markerSector.GetValueOrDefault() == markerSector2.GetValueOrDefault())) || localTeam != paintedLocalTeam)
		{
			paintedSector = sector;
			paintedLocalTeam = localTeam;
			overlay.MarkDirtyRepaint();
		}
	}

	private static VisualElement CreateElement(string className)
	{
		VisualElement visualElement = new VisualElement();
		visualElement.pickingMode = PickingMode.Ignore;
		visualElement.AddToClassList(className);
		return visualElement;
	}

	private static float GetIconRotation(float yaw, PlayerTeam localTeam)
	{
		if (localTeam != PlayerTeam.Red)
		{
			return yaw + 180f;
		}
		return yaw;
	}

	private Vector2 ToLocal(Rect rect, Vector3 worldPosition)
	{
		return rect.center + getOffset(worldPosition, paintedLocalTeam);
	}

	private void PaintOverlay(MeshGenerationContext context)
	{
		Rect contentRect = context.visualElement.contentRect;
		if (paintedSector.HasValue && !(contentRect.width <= 0f) && !(contentRect.height <= 0f))
		{
			MarkerSector value = paintedSector.Value;
			Color color = context.visualElement.resolvedStyle.color;
			Painter2D painter2D = context.painter2D;
			Vector3 vector = VectorMath.Flatten(value.Toward).normalized * value.Radius;
			Vector2 vector2 = ToLocal(contentRect, value.Apex);
			painter2D.BeginPath();
			painter2D.MoveTo(vector2);
			for (int i = 0; i <= 24; i++)
			{
				float angle = Mathf.Lerp(0f - value.HalfAngle, value.HalfAngle, (float)i / 24f);
				painter2D.LineTo(ToLocal(contentRect, value.Apex + Quaternion.AngleAxis(angle, Vector3.up) * vector));
			}
			painter2D.ClosePath();
			Color fillColor = color;
			fillColor.a = 0.25f;
			painter2D.fillColor = fillColor;
			painter2D.Fill();
			painter2D.strokeColor = color;
			painter2D.lineWidth = 1f;
			painter2D.lineJoin = LineJoin.Round;
			painter2D.Stroke();
			UIUtils.FillCircle(painter2D, vector2, 2f, color);
		}
	}

	private void PaintIcon(MeshGenerationContext context)
	{
		Rect contentRect = context.visualElement.contentRect;
		if (!(contentRect.width <= 0f) && !(contentRect.height <= 0f))
		{
			Painter2D painter2D = context.painter2D;
			painter2D.BeginPath();
			if (marker.IconShape == MinimapIconShape.Triangle)
			{
				painter2D.MoveTo(new Vector2(contentRect.center.x, contentRect.yMin));
				painter2D.LineTo(new Vector2(contentRect.xMax, contentRect.yMax));
				painter2D.LineTo(new Vector2(contentRect.xMin, contentRect.yMax));
			}
			else
			{
				painter2D.MoveTo(new Vector2(contentRect.xMin, contentRect.yMin));
				painter2D.LineTo(new Vector2(contentRect.xMax, contentRect.yMin));
				painter2D.LineTo(new Vector2(contentRect.xMax, contentRect.yMax));
				painter2D.LineTo(new Vector2(contentRect.xMin, contentRect.yMax));
			}
			painter2D.ClosePath();
			painter2D.fillColor = context.visualElement.resolvedStyle.color;
			painter2D.Fill();
			painter2D.strokeColor = IconOutlineColor;
			painter2D.lineWidth = 1f;
			painter2D.lineJoin = LineJoin.Miter;
			painter2D.Stroke();
		}
	}
}
