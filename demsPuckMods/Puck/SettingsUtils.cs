using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020004BB RID: 1211
public static class SettingsUtils
{
	// Token: 0x06002C2E RID: 11310 RVA: 0x000738F7 File Offset: 0x00071AF7
	public static float GameUnitsToMetric(float value)
	{
		return value * 3.6f;
	}

	// Token: 0x06002C2F RID: 11311 RVA: 0x00073900 File Offset: 0x00071B00
	public static float GameUnitsToImperial(float value)
	{
		return value * 2.2369363f;
	}

	// Token: 0x06002C30 RID: 11312 RVA: 0x0007390C File Offset: 0x00071B0C
	public static Units GetUnitsFromName(string name)
	{
		Units result;
		if (!(name == "METRIC"))
		{
			if (!(name == "IMPERIAL"))
			{
				result = Units.Metric;
			}
			else
			{
				result = Units.Imperial;
			}
		}
		else
		{
			result = Units.Metric;
		}
		return result;
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x00073940 File Offset: 0x00071B40
	public static string GetNameFromUnits(Units units)
	{
		string result;
		if (units != Units.Metric)
		{
			if (units != Units.Imperial)
			{
				result = "UNKNOWN";
			}
			else
			{
				result = "IMPERIAL";
			}
		}
		else
		{
			result = "METRIC";
		}
		return result;
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x00073970 File Offset: 0x00071B70
	public static NetworkBuffering GetNetworkBufferingFromName(string name)
	{
		NetworkBuffering result;
		if (!(name == "PREDICTIVE"))
		{
			if (!(name == "RESPONSIVE"))
			{
				if (!(name == "BALANCED"))
				{
					if (!(name == "SMOOTH"))
					{
						result = NetworkBuffering.Responsive;
					}
					else
					{
						result = NetworkBuffering.Smooth;
					}
				}
				else
				{
					result = NetworkBuffering.Balanced;
				}
			}
			else
			{
				result = NetworkBuffering.Responsive;
			}
		}
		else
		{
			result = NetworkBuffering.Predictive;
		}
		return result;
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x000739C8 File Offset: 0x00071BC8
	public static string GetNameFromNetworkBuffering(NetworkBuffering networkBuffering)
	{
		string result;
		switch (networkBuffering)
		{
		case NetworkBuffering.Predictive:
			result = "PREDICTIVE";
			break;
		case NetworkBuffering.Responsive:
			result = "RESPONSIVE";
			break;
		case NetworkBuffering.Balanced:
			result = "BALANCED";
			break;
		case NetworkBuffering.Smooth:
			result = "SMOOTH";
			break;
		default:
			result = "UNKNOWN";
			break;
		}
		return result;
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x00073A14 File Offset: 0x00071C14
	public static List<string> GetFullScreenModeNames()
	{
		return new List<string>
		{
			"FULLSCREEN",
			"BORDERLESS",
			"WINDOWED"
		};
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x00073A3C File Offset: 0x00071C3C
	public static FullScreenMode GetFullScreenModeFromName(string name)
	{
		FullScreenMode result;
		if (!(name == "FULLSCREEN"))
		{
			if (!(name == "BORDERLESS"))
			{
				if (!(name == "WINDOWED"))
				{
					result = FullScreenMode.FullScreenWindow;
				}
				else
				{
					result = FullScreenMode.Windowed;
				}
			}
			else
			{
				result = FullScreenMode.FullScreenWindow;
			}
		}
		else
		{
			result = FullScreenMode.ExclusiveFullScreen;
		}
		return result;
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x00073A84 File Offset: 0x00071C84
	public static string GetNameFromFullScreenMode(FullScreenMode mode)
	{
		switch (mode)
		{
		case FullScreenMode.ExclusiveFullScreen:
			return "FULLSCREEN";
		case FullScreenMode.FullScreenWindow:
			return "BORDERLESS";
		case FullScreenMode.Windowed:
			return "WINDOWED";
		}
		return "UNKNOWN";
	}

	// Token: 0x06002C37 RID: 11319 RVA: 0x00073AC8 File Offset: 0x00071CC8
	public static List<DisplayInfo> GetDisplayLayout()
	{
		List<DisplayInfo> list = new List<DisplayInfo>();
		Screen.GetDisplayLayout(list);
		return list;
	}

	// Token: 0x06002C38 RID: 11320 RVA: 0x00073AD5 File Offset: 0x00071CD5
	public static List<string> GetDisplayNames()
	{
		return SettingsUtils.GetDisplayLayout().Select((DisplayInfo displayInfo, int index) => SettingsUtils.FormatDisplay(index, displayInfo)).ToList<string>();
	}

	// Token: 0x06002C39 RID: 11321 RVA: 0x00073B08 File Offset: 0x00071D08
	public static string GetDisplayNameFromIndex(int index)
	{
		List<DisplayInfo> displayLayout = SettingsUtils.GetDisplayLayout();
		if (index < 0 || index > displayLayout.Count - 1)
		{
			return "UNKNOWN";
		}
		return SettingsUtils.FormatDisplay(index, displayLayout[index]);
	}

	// Token: 0x06002C3A RID: 11322 RVA: 0x00073B40 File Offset: 0x00071D40
	public static int GetDisplayIndexFromName(string name)
	{
		List<DisplayInfo> displayLayout = SettingsUtils.GetDisplayLayout();
		for (int i = 0; i < displayLayout.Count; i++)
		{
			if (SettingsUtils.FormatDisplay(i, displayLayout[i]) == name)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06002C3B RID: 11323 RVA: 0x00073B7C File Offset: 0x00071D7C
	private static string FormatDisplay(int index, DisplayInfo displayInfo)
	{
		return string.Format("{0} ({1})", displayInfo.name, index);
	}

	// Token: 0x06002C3C RID: 11324 RVA: 0x00073B94 File Offset: 0x00071D94
	public static List<Resolution> GetResolutions()
	{
		return Screen.resolutions.ToList<Resolution>();
	}

	// Token: 0x06002C3D RID: 11325 RVA: 0x00073BA0 File Offset: 0x00071DA0
	public static List<string> GetResolutionNames()
	{
		return (from resolution in SettingsUtils.GetResolutions()
		select SettingsUtils.FormatResolution(resolution)).ToList<string>();
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x00073BD0 File Offset: 0x00071DD0
	public static string GetResolutionNameFromIndex(int index)
	{
		List<Resolution> resolutions = SettingsUtils.GetResolutions();
		if (index < 0 || index > resolutions.Count - 1)
		{
			return "UNKNOWN";
		}
		return SettingsUtils.FormatResolution(resolutions[index]);
	}

	// Token: 0x06002C3F RID: 11327 RVA: 0x00073C04 File Offset: 0x00071E04
	public static int GetResolutionIndexFromName(string name)
	{
		List<Resolution> resolutions = SettingsUtils.GetResolutions();
		for (int i = 0; i < resolutions.Count; i++)
		{
			if (SettingsUtils.FormatResolution(resolutions[i]) == name)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x00073C40 File Offset: 0x00071E40
	private static string FormatResolution(Resolution resolution)
	{
		return string.Format("{0}x{1} @ {2}{3}Hz", new object[]
		{
			resolution.width,
			resolution.height,
			resolution.refreshRateRatio.value.ToString("F0"),
			"\u00a0"
		});
	}

	// Token: 0x06002C41 RID: 11329 RVA: 0x00073CA2 File Offset: 0x00071EA2
	public static List<string> GetApplicationQualityNames()
	{
		return new List<string>
		{
			"LOW",
			"MEDIUM",
			"HIGH",
			"ULTRA"
		};
	}

	// Token: 0x06002C42 RID: 11330 RVA: 0x00073CD8 File Offset: 0x00071ED8
	public static ApplicationQuality GetApplicationQualityFromName(string name)
	{
		ApplicationQuality result;
		if (!(name == "LOW"))
		{
			if (!(name == "MEDIUM"))
			{
				if (!(name == "HIGH"))
				{
					if (!(name == "ULTRA"))
					{
						result = ApplicationQuality.High;
					}
					else
					{
						result = ApplicationQuality.Ultra;
					}
				}
				else
				{
					result = ApplicationQuality.High;
				}
			}
			else
			{
				result = ApplicationQuality.Medium;
			}
		}
		else
		{
			result = ApplicationQuality.Low;
		}
		return result;
	}

	// Token: 0x06002C43 RID: 11331 RVA: 0x00073D30 File Offset: 0x00071F30
	public static string GetNameFromApplicationQuality(ApplicationQuality quality)
	{
		string result;
		switch (quality)
		{
		case ApplicationQuality.Low:
			result = "LOW";
			break;
		case ApplicationQuality.Medium:
			result = "MEDIUM";
			break;
		case ApplicationQuality.High:
			result = "HIGH";
			break;
		case ApplicationQuality.Ultra:
			result = "ULTRA";
			break;
		default:
			result = "UNKNOWN";
			break;
		}
		return result;
	}

	// Token: 0x06002C44 RID: 11332 RVA: 0x00073CA2 File Offset: 0x00071EA2
	public static List<string> GetShadowQualityNames()
	{
		return new List<string>
		{
			"LOW",
			"MEDIUM",
			"HIGH",
			"ULTRA"
		};
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x00073D7C File Offset: 0x00071F7C
	public static global::ShadowQuality GetShadowQualityFromName(string name)
	{
		global::ShadowQuality result;
		if (!(name == "LOW"))
		{
			if (!(name == "MEDIUM"))
			{
				if (!(name == "HIGH"))
				{
					if (!(name == "ULTRA"))
					{
						result = global::ShadowQuality.High;
					}
					else
					{
						result = global::ShadowQuality.Ultra;
					}
				}
				else
				{
					result = global::ShadowQuality.High;
				}
			}
			else
			{
				result = global::ShadowQuality.Medium;
			}
		}
		else
		{
			result = global::ShadowQuality.Low;
		}
		return result;
	}

	// Token: 0x06002C46 RID: 11334 RVA: 0x00073DD4 File Offset: 0x00071FD4
	public static string GetNameFromShadowQuality(global::ShadowQuality shadowQuality)
	{
		string result;
		switch (shadowQuality)
		{
		case global::ShadowQuality.Low:
			result = "LOW";
			break;
		case global::ShadowQuality.Medium:
			result = "MEDIUM";
			break;
		case global::ShadowQuality.High:
			result = "HIGH";
			break;
		case global::ShadowQuality.Ultra:
			result = "ULTRA";
			break;
		default:
			result = "UNKNOWN";
			break;
		}
		return result;
	}
}
