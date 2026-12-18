public struct ApplicationDiagnostics
{
	private const float BytesPerKibibyte = 1024f;

	private const float BytesPerMegabyte = 1048576f;

	public float Uptime;

	public float WindowTime;

	public int FrameCount;

	public double AverageFrameTime;

	public double P95FrameTime;

	public double P99FrameTime;

	public double MaxFrameTime;

	public double AverageFrameWorkTime;

	public double P95FrameWorkTime;

	public double P99FrameWorkTime;

	public double MaxFrameWorkTime;

	public double MinFrameLateness;

	public double AverageFrameLateness;

	public double P95FrameLateness;

	public double P99FrameLateness;

	public double MaxFrameLateness;

	public int OverBudgetFrameCount;

	public int CatchUpFrameCount;

	public float HeapGrowthBytesPerSecond;

	public int GcCollectionCount;

	public double MaxFrameTimeNearGc;

	public long GcUsedBytes;

	public long GcReservedBytes;

	public long TotalUsedBytes;

	public long SystemUsedBytes;

	public int ListenerCount;

	public int NetworkObjectCount;

	public int PlayerCount;

	public float FramesPerSecond
	{
		get
		{
			if (!(WindowTime > 0f))
			{
				return 0f;
			}
			return (float)FrameCount / WindowTime;
		}
	}

	public string[] Describe()
	{
		DiagnosticsTable diagnosticsTable = new DiagnosticsTable("frames").AddRow().Add("uptime_s", Uptime).Add("per_s", FramesPerSecond)
			.Add("avg_ms", GetMilliseconds(AverageFrameTime))
			.Add("p95_ms", GetMilliseconds(P95FrameTime))
			.Add("p99_ms", GetMilliseconds(P99FrameTime))
			.Add("max_ms", GetMilliseconds(MaxFrameTime))
			.Add("catch_up", CatchUpFrameCount);
		DiagnosticsTable diagnosticsTable2 = new DiagnosticsTable("work").AddRow().Add("avg_ms", GetMilliseconds(AverageFrameWorkTime)).Add("p95_ms", GetMilliseconds(P95FrameWorkTime))
			.Add("p99_ms", GetMilliseconds(P99FrameWorkTime))
			.Add("max_ms", GetMilliseconds(MaxFrameWorkTime))
			.Add("over_budget", OverBudgetFrameCount);
		DiagnosticsTable diagnosticsTable3 = new DiagnosticsTable("lateness").AddRow().Add("min_ms", GetMilliseconds(MinFrameLateness)).Add("avg_ms", GetMilliseconds(AverageFrameLateness))
			.Add("p95_ms", GetMilliseconds(P95FrameLateness))
			.Add("p99_ms", GetMilliseconds(P99FrameLateness))
			.Add("max_ms", GetMilliseconds(MaxFrameLateness));
		DiagnosticsTable diagnosticsTable4 = new DiagnosticsTable("memory").AddRow().Add("heap_kib_s", HeapGrowthBytesPerSecond / 1024f).Add("gcs", GcCollectionCount)
			.Add("gc_frame_ms", GetMilliseconds(MaxFrameTimeNearGc))
			.Add("gc_used_mb", GetMegabytes(GcUsedBytes))
			.Add("gc_rsvd_mb", GetMegabytes(GcReservedBytes))
			.Add("total_mb", GetMegabytes(TotalUsedBytes))
			.Add("system_mb", GetMegabytes(SystemUsedBytes));
		DiagnosticsTable diagnosticsTable5 = new DiagnosticsTable("objects").AddRow().Add("listeners", ListenerCount).Add("net_objects", NetworkObjectCount)
			.Add("players", PlayerCount);
		return DiagnosticsTable.DescribeReport("Application", diagnosticsTable, diagnosticsTable2, diagnosticsTable3, diagnosticsTable4, diagnosticsTable5);
	}

	private static float GetMilliseconds(double seconds)
	{
		return (float)(seconds * 1000.0);
	}

	private static float GetMegabytes(long bytes)
	{
		return (float)bytes / 1048576f;
	}
}
