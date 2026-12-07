using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class LogManager
{
	private class LogHandler : ILogHandler
	{
		public readonly ILogHandler BaseLogHandler;

		public LogHandler(ILogHandler blh)
		{
			BaseLogHandler = blh;
		}

		private static string GetColor(LogType type)
		{
			if (Application.isEditor)
			{
				return type switch
				{
					LogType.Warning => "<color=yellow>", 
					LogType.Error => "<color=red>", 
					LogType.Assert => "<color=magenta>", 
					LogType.Exception => "<color=red>", 
					_ => "<color=grey>", 
				};
			}
			if (!TerminalUtils.SupportsAnsiColor)
			{
				return "";
			}
			return type switch
			{
				LogType.Warning => "\u001b[33m", 
				LogType.Error => "\u001b[31m", 
				LogType.Assert => "\u001b[35m", 
				LogType.Exception => "\u001b[91m", 
				_ => "\u001b[90m", 
			};
		}

		private static string GetReset()
		{
			if (Application.isEditor)
			{
				return "</color>";
			}
			if (!TerminalUtils.SupportsAnsiColor)
			{
				return "";
			}
			return "\u001b[0m";
		}

		private static string FormatMessage(string format, object[] args)
		{
			if (args.Length == 1 && format == "{0}" && args[0] is string result)
			{
				return result;
			}
			if (args.Length == 0)
			{
				return format;
			}
			return string.Format(format, args);
		}

		[HideInCallstack]
		public void LogFormat(LogType type, UnityEngine.Object context, string format, params object[] args)
		{
			string text = FormatMessage(format, args);
			if (Admit(type, text))
			{
				string text2 = FormatPrefix(type);
				WriteToLogFile(type, text2, text);
				BaseLogHandler.LogFormat(type, context, GetColor(type) + text2 + GetReset() + " " + format, args);
			}
		}

		public void LogException(Exception exception, UnityEngine.Object context)
		{
			MethodBase targetSite = exception.TargetSite;
			string repeatKey = exception.GetType().FullName + ": " + exception.Message + " (thrown in " + targetSite?.DeclaringType?.Name + "." + targetSite?.Name + ")";
			if (Admit(LogType.Exception, repeatKey))
			{
				WriteToLogFile(LogType.Exception, FormatPrefix(LogType.Exception), exception.ToString());
				BaseLogHandler.LogException(exception, context);
			}
		}

		public void WriteSummary(LogType type, string message)
		{
			string text = FormatPrefix(type);
			WriteToLogFile(type, text, message);
			BaseLogHandler.LogFormat(type, null, GetColor(type) + text + GetReset() + " {0}", message);
		}

		private bool Admit(LogType type, string repeatKey)
		{
			if (!ShouldWrite(type, repeatKey, out var summary))
			{
				return false;
			}
			if (summary != null)
			{
				WriteSummary(type, summary);
			}
			return true;
		}
	}

	public const string DEFAULT_LOG_FILE_PATH = "./Logs/Puck.log";

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("LogManager");

	private static readonly string logFileRawPath = CommandLineUtils.GetCommandLineArgument("--logPath") ?? "./Logs/Puck.log";

	public static readonly string LogFilePath = Path.GetFullPath(logFileRawPath);

	private static readonly string logDirectoryPath = Path.GetDirectoryName(LogFilePath);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static StreamWriter streamWriter;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly object logLock = new object();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Stopwatch clock = Stopwatch.StartNew();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly LogSpamFilter spamFilter = new LogSpamFilter();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly List<(LogType Type, string Message)> summaries = new List<(LogType, string)>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static LogHandler logHandler;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static bool isSpamFilterEnabled = false;

	public static bool IsSpamFilterEnabled
	{
		get
		{
			return isSpamFilterEnabled;
		}
		set
		{
			if (isSpamFilterEnabled == value)
			{
				return;
			}
			WriteSummaries(double.PositiveInfinity);
			lock (logLock)
			{
				isSpamFilterEnabled = value;
				spamFilter.Clear();
			}
		}
	}

	public static void Initialize()
	{
		TerminalUtils.TryEnableUtf8Output();
		logHandler = new LogHandler(UnityEngine.Debug.unityLogger.logHandler);
		UnityEngine.Debug.unityLogger.logHandler = logHandler;
		IsSpamFilterEnabled = true;
		if (!Directory.Exists(logDirectoryPath))
		{
			Directory.CreateDirectory(logDirectoryPath);
		}
		try
		{
			streamWriter = new StreamWriter(LogFilePath, append: false, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			Logger.Error("Failed to initialize StreamWriter: " + ex.Message);
			streamWriter = null;
		}
	}

	public static void Dispose()
	{
		IsSpamFilterEnabled = false;
		if (logHandler != null && UnityEngine.Debug.unityLogger.logHandler == logHandler)
		{
			UnityEngine.Debug.unityLogger.logHandler = logHandler.BaseLogHandler;
		}
		lock (logLock)
		{
			logHandler = null;
			if (streamWriter != null)
			{
				streamWriter.Flush();
				streamWriter.Close();
				streamWriter = null;
			}
		}
	}

	public static void Update()
	{
		WriteSummaries(clock.Elapsed.TotalSeconds);
		lock (logLock)
		{
			streamWriter?.Flush();
		}
	}

	private static void WriteSummaries(double now)
	{
		lock (logLock)
		{
			summaries.Clear();
			spamFilter.CollectSummaries(now, summaries);
		}
		for (int i = 0; i < summaries.Count; i++)
		{
			logHandler?.WriteSummary(summaries[i].Type, summaries[i].Message);
		}
	}

	private static bool ShouldWrite(LogType type, string message, out string summary)
	{
		lock (logLock)
		{
			summary = null;
			return !isSpamFilterEnabled || spamFilter.ShouldWrite(type, message, clock.Elapsed.TotalSeconds, out summary);
		}
	}

	private static bool IsFlushedImmediately(LogType type)
	{
		if (type != LogType.Error && type != LogType.Exception)
		{
			return type == LogType.Assert;
		}
		return true;
	}

	private static string ParseLogType(LogType type)
	{
		return type switch
		{
			LogType.Error => "ERROR", 
			LogType.Warning => "WARNING", 
			LogType.Log => "INFO", 
			LogType.Assert => "ASSERT", 
			LogType.Exception => "EXCEPTION", 
			_ => "UNKNOWN", 
		};
	}

	private static string FormatPrefix(LogType type)
	{
		return $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff}] [{ParseLogType(type)}]";
	}

	private static void WriteToLogFile(LogType type, string prefix, string message)
	{
		string value = TerminalUtils.StripColors(prefix + " " + message);
		lock (logLock)
		{
			if (streamWriter != null)
			{
				streamWriter.WriteLine(value);
				if (IsFlushedImmediately(type))
				{
					streamWriter.Flush();
				}
			}
		}
	}
}
