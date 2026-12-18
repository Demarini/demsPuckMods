using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class SettingsUtils
{
	public static float GameUnitsToMetric(float value)
	{
		return value * 3.6f;
	}

	public static float GameUnitsToImperial(float value)
	{
		return value * 2.2369363f;
	}

	public static Units GetUnitsFromName(string name)
	{
		if (!(name == "METRIC"))
		{
			if (name == "IMPERIAL")
			{
				return Units.Imperial;
			}
			return Units.Metric;
		}
		return Units.Metric;
	}

	public static string GetNameFromUnits(Units units)
	{
		return units switch
		{
			Units.Metric => "METRIC", 
			Units.Imperial => "IMPERIAL", 
			_ => "UNKNOWN", 
		};
	}

	public static NetworkBuffering GetNetworkBufferingFromName(string name)
	{
		return name switch
		{
			"PREDICTIVE" => NetworkBuffering.Predictive, 
			"RESPONSIVE" => NetworkBuffering.Responsive, 
			"BALANCED" => NetworkBuffering.Balanced, 
			"SMOOTH" => NetworkBuffering.Smooth, 
			_ => NetworkBuffering.Responsive, 
		};
	}

	public static string GetNameFromNetworkBuffering(NetworkBuffering networkBuffering)
	{
		return networkBuffering switch
		{
			NetworkBuffering.Predictive => "PREDICTIVE", 
			NetworkBuffering.Responsive => "RESPONSIVE", 
			NetworkBuffering.Balanced => "BALANCED", 
			NetworkBuffering.Smooth => "SMOOTH", 
			_ => "UNKNOWN", 
		};
	}

	public static float GetTargetTimelinePositionFromNetworkBuffering(NetworkBuffering networkBuffering)
	{
		return networkBuffering switch
		{
			NetworkBuffering.Predictive => 0.5f, 
			NetworkBuffering.Responsive => 0f, 
			NetworkBuffering.Balanced => -0.5f, 
			NetworkBuffering.Smooth => -1f, 
			_ => 0f, 
		};
	}

	public static List<string> GetFullScreenModeNames()
	{
		return new List<string> { "FULLSCREEN", "BORDERLESS", "WINDOWED" };
	}

	public static FullScreenMode GetFullScreenModeFromName(string name)
	{
		return name switch
		{
			"FULLSCREEN" => FullScreenMode.ExclusiveFullScreen, 
			"BORDERLESS" => FullScreenMode.FullScreenWindow, 
			"WINDOWED" => FullScreenMode.Windowed, 
			_ => FullScreenMode.FullScreenWindow, 
		};
	}

	public static string GetNameFromFullScreenMode(FullScreenMode mode)
	{
		return mode switch
		{
			FullScreenMode.ExclusiveFullScreen => "FULLSCREEN", 
			FullScreenMode.FullScreenWindow => "BORDERLESS", 
			FullScreenMode.Windowed => "WINDOWED", 
			_ => "UNKNOWN", 
		};
	}

	public static List<DisplayInfo> GetDisplayLayout()
	{
		List<DisplayInfo> list = new List<DisplayInfo>();
		Screen.GetDisplayLayout(list);
		return list;
	}

	public static List<string> GetDisplayNames()
	{
		return GetDisplayLayout().Select((DisplayInfo displayInfo, int index) => FormatDisplay(index, displayInfo)).ToList();
	}

	public static string GetDisplayNameFromIndex(int index)
	{
		List<DisplayInfo> displayLayout = GetDisplayLayout();
		if (index < 0 || index > displayLayout.Count - 1)
		{
			return "UNKNOWN";
		}
		return FormatDisplay(index, displayLayout[index]);
	}

	public static int GetDisplayIndexFromName(string name)
	{
		List<DisplayInfo> displayLayout = GetDisplayLayout();
		for (int i = 0; i < displayLayout.Count; i++)
		{
			if (FormatDisplay(i, displayLayout[i]) == name)
			{
				return i;
			}
		}
		return -1;
	}

	private static string FormatDisplay(int index, DisplayInfo displayInfo)
	{
		return $"{displayInfo.name} ({index})";
	}

	public static List<Resolution> GetResolutions()
	{
		return Screen.resolutions.ToList();
	}

	public static List<string> GetResolutionNames()
	{
		return (from resolution in GetResolutions()
			select FormatResolution(resolution)).ToList();
	}

	public static string GetResolutionNameFromIndex(int index)
	{
		List<Resolution> resolutions = GetResolutions();
		if (index < 0 || index > resolutions.Count - 1)
		{
			return "UNKNOWN";
		}
		return FormatResolution(resolutions[index]);
	}

	public static int GetResolutionIndexFromName(string name)
	{
		List<Resolution> resolutions = GetResolutions();
		for (int i = 0; i < resolutions.Count; i++)
		{
			if (FormatResolution(resolutions[i]) == name)
			{
				return i;
			}
		}
		return -1;
	}

	private static string FormatResolution(Resolution resolution)
	{
		return string.Format("{0}x{1} @ {2}{3}Hz", resolution.width, resolution.height, resolution.refreshRateRatio.value.ToString("F0"), "\u00a0");
	}

	public static List<string> GetApplicationQualityNames()
	{
		return new List<string> { "LOW", "MEDIUM", "HIGH", "ULTRA" };
	}

	public static ApplicationQuality GetApplicationQualityFromName(string name)
	{
		return name switch
		{
			"LOW" => ApplicationQuality.Low, 
			"MEDIUM" => ApplicationQuality.Medium, 
			"HIGH" => ApplicationQuality.High, 
			"ULTRA" => ApplicationQuality.Ultra, 
			_ => ApplicationQuality.High, 
		};
	}

	public static string GetNameFromApplicationQuality(ApplicationQuality quality)
	{
		return quality switch
		{
			ApplicationQuality.Low => "LOW", 
			ApplicationQuality.Medium => "MEDIUM", 
			ApplicationQuality.High => "HIGH", 
			ApplicationQuality.Ultra => "ULTRA", 
			_ => "UNKNOWN", 
		};
	}

	public static List<string> GetShadowQualityNames()
	{
		return new List<string> { "LOW", "MEDIUM", "HIGH", "ULTRA" };
	}

	public static ShadowQuality GetShadowQualityFromName(string name)
	{
		return name switch
		{
			"LOW" => ShadowQuality.Low, 
			"MEDIUM" => ShadowQuality.Medium, 
			"HIGH" => ShadowQuality.High, 
			"ULTRA" => ShadowQuality.Ultra, 
			_ => ShadowQuality.High, 
		};
	}

	public static string GetNameFromShadowQuality(ShadowQuality shadowQuality)
	{
		return shadowQuality switch
		{
			ShadowQuality.Low => "LOW", 
			ShadowQuality.Medium => "MEDIUM", 
			ShadowQuality.High => "HIGH", 
			ShadowQuality.Ultra => "ULTRA", 
			_ => "UNKNOWN", 
		};
	}
}
