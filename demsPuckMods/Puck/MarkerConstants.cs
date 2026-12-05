using System;
using UnityEngine;

// Token: 0x020002C5 RID: 709
public static class MarkerConstants
{
	// Token: 0x0400089A RID: 2202
	public const float MARKER_SURFACE_CLEARANCE = 0.02f;

	// Token: 0x0400089B RID: 2203
	public const float PATH_WIDTH = 1f;

	// Token: 0x0400089C RID: 2204
	public static readonly int MARKER_OPACITY_ID = Shader.PropertyToID("_Opacity");

	// Token: 0x0400089D RID: 2205
	public static readonly int MARKER_COLOR_ID = Shader.PropertyToID("_BaseColor");

	// Token: 0x0400089E RID: 2206
	public static readonly int MARKER_HEIGHT_ID = Shader.PropertyToID("_Height");

	// Token: 0x0400089F RID: 2207
	public static readonly int PATH_LENGTH_ID = Shader.PropertyToID("_Length");

	// Token: 0x040008A0 RID: 2208
	public static readonly int SECTOR_RADIUS_ID = Shader.PropertyToID("_Radius");

	// Token: 0x040008A1 RID: 2209
	public static readonly int SECTOR_HALF_ANGLE_ID = Shader.PropertyToID("_HalfAngle");

	// Token: 0x040008A2 RID: 2210
	public static readonly int SECTOR_SPOT_RADIUS_ID = Shader.PropertyToID("_SpotRadius");

	// Token: 0x040008A3 RID: 2211
	public static readonly int SECTOR_LINE_WIDTH_ID = Shader.PropertyToID("_LineWidth");
}
