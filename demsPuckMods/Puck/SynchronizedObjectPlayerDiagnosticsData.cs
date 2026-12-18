using System.Globalization;

public struct SynchronizedObjectPlayerDiagnosticsData
{
	public ulong ClientId;

	public string Username;

	public int DefaultCount;

	public int CulledCount;

	public int NoOriginCount;

	public int[] BandCounts;

	public void AddRow(DiagnosticsTable table, float[] bandMinDistances)
	{
		table.AddRow().Add("client_id", ClientId).Add("default", DefaultCount);
		for (int i = 0; i < BandCounts.Length; i++)
		{
			table.Add("band_" + bandMinDistances[i].ToString(CultureInfo.InvariantCulture) + "m", BandCounts[i]);
		}
		table.Add("culled", CulledCount).Add("no_origin", NoOriginCount).Add("username", Username);
	}
}
