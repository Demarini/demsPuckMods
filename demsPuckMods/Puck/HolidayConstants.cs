using UnityEngine;

public static class HolidayConstants
{
	public const string HOLIDAY_ASSET_NAME = "holiday";

	public static readonly int STRING_LIGHT_PATTERN_ID = Shader.PropertyToID("_Pattern");

	public static readonly int STRING_LIGHT_PATTERN_TIME_ID = Shader.PropertyToID("_PatternTime");

	public static readonly int STRING_LIGHT_PATTERN_FADE_ID = Shader.PropertyToID("_PatternFade");

	public static readonly int STRING_LIGHT_BULB_COLORS_ID = Shader.PropertyToID("_BulbColors");

	public static readonly int STRING_LIGHT_BULB_COLOR_COUNT_ID = Shader.PropertyToID("_BulbColorCount");
}
