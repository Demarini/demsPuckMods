using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class LogSpamFilter
{
	private readonly struct RepeatKey(LogType type, string message) : IEquatable<RepeatKey>
	{
		public readonly LogType Type = type;

		public readonly string Message = message;

		public bool Equals(RepeatKey other)
		{
			if (Type == other.Type)
			{
				return string.Equals(Message, other.Message);
			}
			return false;
		}

		public override bool Equals(object other)
		{
			if (other is RepeatKey other2)
			{
				return Equals(other2);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)(Message.GetHashCode() * 31 + Type);
		}
	}

	private sealed class Repeat
	{
		public double WindowEnd;

		public int SuppressedCount;
	}

	public const double REPEAT_WINDOW_SECONDS = 1.0;

	private const int MaxSummaryMessageLength = 300;

	private readonly Dictionary<RepeatKey, Repeat> repeats = new Dictionary<RepeatKey, Repeat>();

	private readonly List<RepeatKey> expiredKeys = new List<RepeatKey>();

	public bool ShouldWrite(LogType type, string message, double now, out string summary)
	{
		RepeatKey key = new RepeatKey(type, message);
		summary = null;
		if (!repeats.TryGetValue(key, out var value))
		{
			value = new Repeat();
			repeats.Add(key, value);
		}
		else
		{
			if (now < value.WindowEnd)
			{
				value.SuppressedCount++;
				return false;
			}
			if (value.SuppressedCount > 0)
			{
				summary = Summarize(message, value);
			}
		}
		value.WindowEnd = now + 1.0;
		value.SuppressedCount = 0;
		return true;
	}

	public void Clear()
	{
		repeats.Clear();
	}

	public void CollectSummaries(double now, List<(LogType Type, string Message)> summaries)
	{
		expiredKeys.Clear();
		foreach (KeyValuePair<RepeatKey, Repeat> repeat in repeats)
		{
			if (!(now < repeat.Value.WindowEnd))
			{
				expiredKeys.Add(repeat.Key);
				if (repeat.Value.SuppressedCount > 0)
				{
					summaries.Add((repeat.Key.Type, Summarize(repeat.Key.Message, repeat.Value)));
				}
			}
		}
		for (int i = 0; i < expiredKeys.Count; i++)
		{
			repeats.Remove(expiredKeys[i]);
		}
	}

	private static string Summarize(string message, Repeat repeat)
	{
		return $"Repeated {repeat.SuppressedCount} more times within {1.0:0} s: {Shorten(message)}";
	}

	private static string Shorten(string message)
	{
		if (message.Length > 300)
		{
			return message.Substring(0, 300) + "…";
		}
		return message;
	}
}
