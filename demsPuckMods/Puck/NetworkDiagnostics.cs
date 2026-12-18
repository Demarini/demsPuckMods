public struct NetworkDiagnostics
{
	public float WindowTime;

	public double MaxStallTime;

	public ulong SentWireByteCount;

	public ulong ReceivedWireByteCount;

	public ulong SentPacketCount;

	public ulong ReceivedPacketCount;

	public float SentKilobytesPerSecond => GetKilobytesPerSecond(SentWireByteCount);

	public float ReceivedKilobytesPerSecond => GetKilobytesPerSecond(ReceivedWireByteCount);

	public float SentPacketsPerSecond => GetPerSecond(SentPacketCount);

	public float ReceivedPacketsPerSecond => GetPerSecond(ReceivedPacketCount);

	public string[] Describe()
	{
		DiagnosticsTable diagnosticsTable = new DiagnosticsTable("network").AddRow().Add("sent_kib_s", SentKilobytesPerSecond).Add("sent_pkt_s", SentPacketsPerSecond)
			.Add("recv_kib_s", ReceivedKilobytesPerSecond)
			.Add("recv_pkt_s", ReceivedPacketsPerSecond)
			.Add("max_stall_ms", MaxStallTime * 1000.0);
		return DiagnosticsTable.DescribeReport("Network", diagnosticsTable);
	}

	private float GetKilobytesPerSecond(ulong byteCount)
	{
		return GetPerSecond(byteCount) / 1024f;
	}

	private float GetPerSecond(ulong count)
	{
		if (!(WindowTime > 0f))
		{
			return 0f;
		}
		return (float)count / WindowTime;
	}
}
