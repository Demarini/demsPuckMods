using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class MousePollingRateMeter
{
	private readonly double windowSeconds;

	private readonly Dictionary<int, int> frameReportsByMouse = new Dictionary<int, int>();

	private int lastCountedEventId;

	private int currentFrame;

	private double currentFrameStart;

	private double currentFrameSeconds;

	private int windowReports;

	private double windowElapsedSeconds;

	public MousePollingRateMeter(double windowSeconds)
	{
		this.windowSeconds = windowSeconds;
		currentFrame = Time.frameCount;
		currentFrameStart = Time.realtimeSinceStartupAsDouble;
	}

	public bool TryMeasureWindow(InputEventBuffer eventBuffer, out MousePollingRateWindow window)
	{
		window = default(MousePollingRateWindow);
		bool result = false;
		if (Time.frameCount != currentFrame)
		{
			result = TryEndFrame(out window);
			StartFrame();
		}
		CountMouseReports(eventBuffer);
		return result;
	}

	private void StartFrame()
	{
		double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
		currentFrame = Time.frameCount;
		currentFrameSeconds = realtimeSinceStartupAsDouble - currentFrameStart;
		currentFrameStart = realtimeSinceStartupAsDouble;
		frameReportsByMouse.Clear();
	}

	private void CountMouseReports(InputEventBuffer eventBuffer)
	{
		InputEventPtr eventPtr = eventBuffer.bufferPtr;
		int num = 0;
		while (num < eventBuffer.eventCount)
		{
			if (eventPtr.id > lastCountedEventId)
			{
				lastCountedEventId = eventPtr.id;
				if (IsMouseReport(eventPtr))
				{
					CountMouseReport(eventPtr.deviceId);
				}
			}
			num++;
			eventPtr = eventPtr.Next();
		}
	}

	private static bool IsMouseReport(InputEventPtr eventPtr)
	{
		if (eventPtr.IsA<StateEvent>() || eventPtr.IsA<DeltaStateEvent>())
		{
			return InputSystem.GetDeviceById(eventPtr.deviceId) is Mouse;
		}
		return false;
	}

	private void CountMouseReport(int deviceId)
	{
		frameReportsByMouse.TryGetValue(deviceId, out var value);
		frameReportsByMouse[deviceId] = value + 1;
	}

	private int GetBusiestMouseFrameReports()
	{
		int num = 0;
		foreach (int value in frameReportsByMouse.Values)
		{
			num = Mathf.Max(num, value);
		}
		return num;
	}

	private bool TryEndFrame(out MousePollingRateWindow window)
	{
		window = default(MousePollingRateWindow);
		windowReports += GetBusiestMouseFrameReports();
		windowElapsedSeconds += currentFrameSeconds;
		if (windowElapsedSeconds < windowSeconds)
		{
			return false;
		}
		window = new MousePollingRateWindow(windowReports, windowElapsedSeconds);
		windowReports = 0;
		windowElapsedSeconds = 0.0;
		return true;
	}
}
