public struct ApplicationDiagnostics
{
	private const int ColumnWidth = 20;

	private const float BytesPerMegabyte = 1048576f;

	public float Uptime;

	public float WindowTime;

	public int FrameCount;

	public double AverageFrameTime;

	public double P95FrameTime;

	public double MaxFrameTime;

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

	public static string DescribeHeader()
	{
		return Column("uptime s") + Column("frames/s") + Column("frame time ms") + Column("p95 ms") + Column("max ms") + Column("GCs") + Column("max ms near GC") + Column("GC used MB") + Column("GC reserved MB") + Column("total used MB") + Column("system used MB") + Column("listeners") + Column("network objects") + Column("players");
	}

	public string Describe()
	{
		return Column(Uptime) + Column(FramesPerSecond) + Column(GetMilliseconds(AverageFrameTime)) + Column(GetMilliseconds(P95FrameTime)) + Column(GetMilliseconds(MaxFrameTime)) + Column(GcCollectionCount) + Column(GetMilliseconds(MaxFrameTimeNearGc)) + Column(GetMegabytes(GcUsedBytes)) + Column(GetMegabytes(GcReservedBytes)) + Column(GetMegabytes(TotalUsedBytes)) + Column(GetMegabytes(SystemUsedBytes)) + Column(ListenerCount) + Column(NetworkObjectCount) + Column(PlayerCount);
	}

	private static string Column(string text)
	{
		return text.PadLeft(20);
	}

	private static string Column(float value)
	{
		return Column(value.ToString("F1"));
	}

	private static string Column(int value)
	{
		return Column(value.ToString());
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
