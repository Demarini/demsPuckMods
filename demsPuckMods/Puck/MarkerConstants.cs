using UnityEngine;

public static class MarkerConstants
{
	public const float MARKER_SURFACE_CLEARANCE = 0.02f;

	public const float PATH_WIDTH = 1f;

	public static readonly int MARKER_OPACITY_ID = Shader.PropertyToID("_Opacity");

	public static readonly int MARKER_COLOR_ID = Shader.PropertyToID("_BaseColor");

	public static readonly int MARKER_HEIGHT_ID = Shader.PropertyToID("_Height");

	public static readonly int PATH_LENGTH_ID = Shader.PropertyToID("_Length");

	public static readonly int SECTOR_RADIUS_ID = Shader.PropertyToID("_Radius");

	public static readonly int SECTOR_HALF_ANGLE_ID = Shader.PropertyToID("_HalfAngle");

	public static readonly int SECTOR_SPOT_RADIUS_ID = Shader.PropertyToID("_SpotRadius");

	public static readonly int SECTOR_LINE_WIDTH_ID = Shader.PropertyToID("_LineWidth");
}
