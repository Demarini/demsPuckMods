using System;
using System.Collections.Generic;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000033 RID: 51
public static class CountryUtils
{
	// Token: 0x17000044 RID: 68
	// (get) Token: 0x06000183 RID: 387 RVA: 0x0000568B File Offset: 0x0000388B
	// (set) Token: 0x06000184 RID: 388 RVA: 0x00005692 File Offset: 0x00003892
	[NoAutoStaticsCleanup]
	public static List<Country> Countries { get; private set; } = new List<Country>();

	// Token: 0x06000185 RID: 389 RVA: 0x0000569A File Offset: 0x0000389A
	static CountryUtils()
	{
		CountryUtils.LoadCountries();
	}

	// Token: 0x06000186 RID: 390 RVA: 0x000056BC File Offset: 0x000038BC
	public static Country GetCountryByCode(string code)
	{
		return CountryUtils.Countries.Find((Country country) => country.code.Equals(code, StringComparison.OrdinalIgnoreCase));
	}

	// Token: 0x06000187 RID: 391 RVA: 0x000056EC File Offset: 0x000038EC
	public static Country GetCountryByName(string name)
	{
		return CountryUtils.Countries.Find((Country country) => country.name.Equals(name, StringComparison.OrdinalIgnoreCase));
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000571C File Offset: 0x0000391C
	private static void LoadCountries()
	{
		try
		{
			CountryUtils.Countries = JsonSerializer.Deserialize<List<Country>>(Resources.Load<TextAsset>("countries").text, null);
			CountryUtils.Logger.Info(string.Format("Loaded {0} countries", CountryUtils.Countries.Count));
		}
		catch (Exception ex)
		{
			CountryUtils.Logger.Error("Error loading countries asset: " + ex.Message);
		}
	}

	// Token: 0x040000CC RID: 204
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("CountryUtils");
}
