using System;
using System.Collections.Generic;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class CountryUtils
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static List<Country> Countries { get; private set; }

	static CountryUtils()
	{
		Logger = new Logger("CountryUtils");
		Countries = new List<Country>();
		LoadCountries();
	}

	public static Country GetCountryByCode(string code)
	{
		return Countries.Find((Country country) => country.code.Equals(code, StringComparison.OrdinalIgnoreCase));
	}

	public static Country GetCountryByName(string name)
	{
		return Countries.Find((Country country) => country.name.Equals(name, StringComparison.OrdinalIgnoreCase));
	}

	private static void LoadCountries()
	{
		try
		{
			Countries = JsonSerializer.Deserialize<List<Country>>(Resources.Load<TextAsset>("countries").text);
			Logger.Info($"Loaded {Countries.Count} countries");
		}
		catch (Exception ex)
		{
			Logger.Error("Error loading countries asset: " + ex.Message);
		}
	}
}
