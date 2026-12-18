using System;
using System.Globalization;
using Humanizer;
using UnityEngine;

public static class TimeUtils
{
	public static double GetTimestamp()
	{
		return DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
	}

	public static DateTimeOffset GetTime(double timestamp)
	{
		return DateTimeOffset.FromUnixTimeMilliseconds((long)timestamp);
	}

	public static TimeSpan GetTimeUntil(double timestamp)
	{
		double num = timestamp - GetTimestamp();
		if (!(num > 0.0))
		{
			return TimeSpan.Zero;
		}
		return TimeSpan.FromMilliseconds(num);
	}

	public static string HumanizeDuration(TimeSpan duration)
	{
		return duration.Humanize(3, CultureInfo.InvariantCulture, TimeUnit.Hour, TimeUnit.Second);
	}

	public static string HumanizeCountdown(TimeSpan duration)
	{
		return duration.Humanize(2, CultureInfo.InvariantCulture, TimeUnit.Day, TimeUnit.Second);
	}

	public static string HumanizeRelativeTime(DateTimeOffset time)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return time.Humanize(null, invariantCulture);
	}

	public static string HumanizeDate(DateTime date)
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
		try
		{
			return date.ToOrdinalWords();
		}
		finally
		{
			CultureInfo.CurrentCulture = currentCulture;
			CultureInfo.CurrentUICulture = currentUICulture;
		}
	}

	private static bool TryParseSeconds(string value, out float seconds)
	{
		seconds = 0f;
		if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		if (result < 0f || float.IsNaN(result) || float.IsInfinity(result))
		{
			return false;
		}
		seconds = result;
		return true;
	}

	public static bool TryParseDuration(string value, out float seconds)
	{
		seconds = 0f;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string[] array = value.Split(':');
		if (array.Length == 1)
		{
			return TryParseSeconds(array[0], out seconds);
		}
		if (array.Length != 2)
		{
			return false;
		}
		if (!int.TryParse(array[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		if (!TryParseSeconds(array[1], out var seconds2))
		{
			return false;
		}
		if (result < 0 || seconds2 >= 60f)
		{
			return false;
		}
		seconds = (float)(result * 60) + seconds2;
		return true;
	}

	public static string FormatClock(int seconds)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
		if (timeSpan.TotalHours < 1.0)
		{
			return $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		return $"{(int)timeSpan.TotalHours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
	}

	public static string FormatDuration(float seconds)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Mathf.Max(seconds, 0f));
		return $"{(int)timeSpan.TotalMinutes}:{timeSpan.Seconds:D2}";
	}
}
