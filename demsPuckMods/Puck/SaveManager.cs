using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000115 RID: 277
public static class SaveManager
{
	// Token: 0x0600079C RID: 1948 RVA: 0x00002111 File Offset: 0x00000311
	public static void Initialize()
	{
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x00025C55 File Offset: 0x00023E55
	public static void Dispose()
	{
		Tween tween = SaveManager.saveDebounceTween;
		if (tween == null)
		{
			return;
		}
		tween.Kill(false);
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x00025C67 File Offset: 0x00023E67
	public static void SetBool(string key, bool value)
	{
		PlayerPrefs.SetInt(key, value ? 1 : 0);
		SaveManager.Save();
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x00025C7C File Offset: 0x00023E7C
	public static bool GetBool(string key, bool defaultValue)
	{
		int defaultValue2 = defaultValue ? 1 : 0;
		return PlayerPrefs.GetInt(key, defaultValue2) == 1;
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x00025C9B File Offset: 0x00023E9B
	public static void SetInt(string key, int value)
	{
		PlayerPrefs.SetInt(key, value);
		SaveManager.Save();
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x00025CA9 File Offset: 0x00023EA9
	public static int GetInt(string key, int defaultValue)
	{
		return PlayerPrefs.GetInt(key, defaultValue);
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x00025CB2 File Offset: 0x00023EB2
	public static void SetFloat(string key, float value)
	{
		PlayerPrefs.SetFloat(key, value);
		SaveManager.Save();
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x00025CC0 File Offset: 0x00023EC0
	public static float GetFloat(string key, float defaultValue)
	{
		return PlayerPrefs.GetFloat(key, defaultValue);
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x00025CC9 File Offset: 0x00023EC9
	public static void SetString(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
		SaveManager.Save();
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x00025CD7 File Offset: 0x00023ED7
	public static string GetString(string key, string defaultValue)
	{
		return PlayerPrefs.GetString(key, defaultValue);
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x00025CE0 File Offset: 0x00023EE0
	public static void SetEnum<T>(string key, T value) where T : Enum
	{
		PlayerPrefs.SetInt(key, Convert.ToInt32(value));
		SaveManager.Save();
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x00025CF8 File Offset: 0x00023EF8
	public static T GetEnum<T>(string key, T defaultValue) where T : Enum
	{
		int defaultValue2 = Convert.ToInt32(defaultValue);
		int @int = PlayerPrefs.GetInt(key, defaultValue2);
		return (T)((object)Enum.ToObject(typeof(T), @int));
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x00025D30 File Offset: 0x00023F30
	private static void Save()
	{
		Tween tween = SaveManager.saveDebounceTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		SaveManager.saveDebounceTween = DOVirtual.DelayedCall(0f, delegate
		{
			PlayerPrefs.Save();
		}, true);
	}

	// Token: 0x040004B6 RID: 1206
	private static Tween saveDebounceTween;
}
