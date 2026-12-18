public struct SynchronizedObjectServerDiagnosticsData
{
	public float[] BandMinDistances;

	public SynchronizedObjectPlayerDiagnosticsData[] Players;

	public string[] Describe()
	{
		DiagnosticsTable diagnosticsTable = new DiagnosticsTable("replication");
		SynchronizedObjectPlayerDiagnosticsData[] players = Players;
		foreach (SynchronizedObjectPlayerDiagnosticsData synchronizedObjectPlayerDiagnosticsData in players)
		{
			synchronizedObjectPlayerDiagnosticsData.AddRow(diagnosticsTable, BandMinDistances);
		}
		return DiagnosticsTable.DescribeReport("Replication", diagnosticsTable);
	}
}
