using System;
using Unity.Profiling;

public sealed class MemoryCounters : IDisposable
{
	private ProfilerRecorder gcUsedRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Used Memory");

	private ProfilerRecorder gcReservedRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Reserved Memory");

	private ProfilerRecorder totalUsedRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory");

	private ProfilerRecorder systemUsedRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");

	public long GcUsedBytes => Read(gcUsedRecorder);

	public long GcReservedBytes => Read(gcReservedRecorder);

	public long TotalUsedBytes => Read(totalUsedRecorder);

	public long SystemUsedBytes => Read(systemUsedRecorder);

	public void Dispose()
	{
		gcUsedRecorder.Dispose();
		gcReservedRecorder.Dispose();
		totalUsedRecorder.Dispose();
		systemUsedRecorder.Dispose();
	}

	private static long Read(ProfilerRecorder recorder)
	{
		if (!recorder.Valid)
		{
			return 0L;
		}
		return recorder.CurrentValue;
	}
}
