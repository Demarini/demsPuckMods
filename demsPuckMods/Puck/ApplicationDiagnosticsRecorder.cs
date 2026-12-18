using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Profiling;

public sealed class ApplicationDiagnosticsRecorder : IDisposable
{
	private const int FrameTimeBucketCount = 201;

	private readonly TimeHistogram frameTimeHistogram = new TimeHistogram(0.0005f, 201);

	private readonly TimeHistogram frameWorkTimeHistogram = new TimeHistogram(0.0005f, 201);

	private readonly TimeHistogram frameLatenessHistogram = new TimeHistogram(0.0005f, 201);

	private readonly MemoryCounters memoryCounters = new MemoryCounters();

	private float windowTime;

	private int overBudgetFrameCount;

	private int physicsStepsThisFrame;

	private int physicsStepsLastFrame;

	private int catchUpFrameCount;

	private long lastGcUsedBytes;

	private long heapGrowthBytes;

	private int lastGcCollectionCount;

	private bool isAfterGcCollection;

	private int gcCollectionCount;

	private double maxFrameTimeNearGc;

	public ApplicationDiagnosticsRecorder()
	{
		lastGcCollectionCount = GC.CollectionCount(0);
		lastGcUsedBytes = Profiler.GetMonoUsedSizeLong();
		PhysicsManager.OnAfterSimulate += OnAfterSimulate;
		FrameWorkTimer.Start();
	}

	public void Dispose()
	{
		PhysicsManager.OnAfterSimulate -= OnAfterSimulate;
		FrameWorkTimer.Stop();
		memoryCounters.Dispose();
	}

	public void RecordFrame(float frameTime, float frameBudget)
	{
		int physicsSteps = physicsStepsLastFrame;
		physicsStepsLastFrame = physicsStepsThisFrame;
		physicsStepsThisFrame = 0;
		if (!(frameTime <= 0f))
		{
			windowTime += frameTime;
			frameTimeHistogram.Add(frameTime);
			RecordLastFrameWork(frameBudget, physicsSteps);
			RecordLastFrameLateness();
			RecordHeapGrowth();
			RecordGcCollections(frameTime);
		}
	}

	public bool TryTakeWindow(float windowSeconds, out ApplicationDiagnostics diagnostics)
	{
		if (windowTime < windowSeconds)
		{
			diagnostics = default(ApplicationDiagnostics);
			return false;
		}
		diagnostics = GetDiagnostics();
		ResetWindow();
		return true;
	}

	private void RecordLastFrameWork(float frameBudget, int physicsSteps)
	{
		double lastFrameWorkTime = FrameWorkTimer.LastFrameWorkTime;
		if (lastFrameWorkTime > 0.0)
		{
			frameWorkTimeHistogram.Add((float)lastFrameWorkTime);
		}
		if (lastFrameWorkTime > (double)frameBudget)
		{
			overBudgetFrameCount++;
		}
		if (physicsSteps > 1)
		{
			catchUpFrameCount++;
		}
	}

	private void RecordLastFrameLateness()
	{
		double lastFrameLateness = FramePacer.LastFrameLateness;
		if (lastFrameLateness > 0.0)
		{
			frameLatenessHistogram.Add((float)lastFrameLateness);
		}
	}

	private void RecordHeapGrowth()
	{
		long monoUsedSizeLong = Profiler.GetMonoUsedSizeLong();
		heapGrowthBytes += Math.Max(0L, monoUsedSizeLong - lastGcUsedBytes);
		lastGcUsedBytes = monoUsedSizeLong;
	}

	private void RecordGcCollections(float frameTime)
	{
		int num = GC.CollectionCount(0);
		bool flag = num != lastGcCollectionCount;
		if (flag || isAfterGcCollection)
		{
			maxFrameTimeNearGc = Math.Max(maxFrameTimeNearGc, frameTime);
		}
		gcCollectionCount += num - lastGcCollectionCount;
		lastGcCollectionCount = num;
		isAfterGcCollection = flag;
	}

	private void ResetWindow()
	{
		windowTime = 0f;
		frameTimeHistogram.Reset();
		frameWorkTimeHistogram.Reset();
		frameLatenessHistogram.Reset();
		overBudgetFrameCount = 0;
		catchUpFrameCount = 0;
		heapGrowthBytes = 0L;
		gcCollectionCount = 0;
		maxFrameTimeNearGc = 0.0;
	}

	private ApplicationDiagnostics GetDiagnostics()
	{
		NetworkManager singleton = NetworkManager.Singleton;
		return new ApplicationDiagnostics
		{
			Uptime = Time.realtimeSinceStartup,
			WindowTime = windowTime,
			FrameCount = frameTimeHistogram.Count,
			AverageFrameTime = frameTimeHistogram.Average,
			P95FrameTime = frameTimeHistogram.GetPercentile(0.95),
			P99FrameTime = frameTimeHistogram.GetPercentile(0.99),
			MaxFrameTime = frameTimeHistogram.Max,
			AverageFrameWorkTime = frameWorkTimeHistogram.Average,
			P95FrameWorkTime = frameWorkTimeHistogram.GetPercentile(0.95),
			P99FrameWorkTime = frameWorkTimeHistogram.GetPercentile(0.99),
			MaxFrameWorkTime = frameWorkTimeHistogram.Max,
			MinFrameLateness = frameLatenessHistogram.Min,
			AverageFrameLateness = frameLatenessHistogram.Average,
			P95FrameLateness = frameLatenessHistogram.GetPercentile(0.95),
			P99FrameLateness = frameLatenessHistogram.GetPercentile(0.99),
			MaxFrameLateness = frameLatenessHistogram.Max,
			OverBudgetFrameCount = overBudgetFrameCount,
			CatchUpFrameCount = catchUpFrameCount,
			HeapGrowthBytesPerSecond = (float)heapGrowthBytes / windowTime,
			GcCollectionCount = gcCollectionCount,
			MaxFrameTimeNearGc = maxFrameTimeNearGc,
			GcUsedBytes = memoryCounters.GcUsedBytes,
			GcReservedBytes = memoryCounters.GcReservedBytes,
			TotalUsedBytes = memoryCounters.TotalUsedBytes,
			SystemUsedBytes = memoryCounters.SystemUsedBytes,
			ListenerCount = EventManager.ListenerCount,
			NetworkObjectCount = (((bool)singleton && singleton.SpawnManager != null) ? singleton.SpawnManager.SpawnedObjectsList.Count : 0),
			PlayerCount = PlayerRegistry.GetPlayers().Count
		};
	}

	private void OnAfterSimulate(float deltaTime)
	{
		physicsStepsThisFrame++;
	}
}
