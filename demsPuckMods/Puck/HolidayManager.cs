using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class HolidayManager
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("HolidayManager");

	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	public static void Initialize()
	{
		eventListener.Subscribe<HolidayChangeRequested>(OnHolidayChangeRequested);
		GlobalStateManager.Holiday = LoadChosenHoliday();
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static Holiday LoadChosenHoliday()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("holiday");
		if (textAsset == null)
		{
			Logger.Error("Failed to load the holiday asset, showing no holiday");
			return Holiday.Default;
		}
		string text = textAsset.text.Trim();
		if (!Enum.TryParse<Holiday>(text, out var result) || !Enum.IsDefined(typeof(Holiday), result))
		{
			Logger.Error("Unknown holiday " + text + " in the holiday asset, showing no holiday");
			return Holiday.Default;
		}
		return result;
	}

	private static void OnHolidayChangeRequested(HolidayChangeRequested message)
	{
		GlobalStateManager.Holiday = message.Holiday;
	}
}
