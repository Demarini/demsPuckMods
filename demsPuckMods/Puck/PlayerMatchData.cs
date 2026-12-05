using System;
using System.Text.Json.Serialization;

// Token: 0x02000077 RID: 119
public class PlayerMatchData
{
	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x060003CF RID: 975 RVA: 0x0000BDAA File Offset: 0x00009FAA
	// (set) Token: 0x060003D0 RID: 976 RVA: 0x0000BDB2 File Offset: 0x00009FB2
	public string id { get; set; }

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x060003D1 RID: 977 RVA: 0x0000BDBB File Offset: 0x00009FBB
	// (set) Token: 0x060003D2 RID: 978 RVA: 0x0000BDC3 File Offset: 0x00009FC3
	public double createdAt { get; set; }

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000BDCC File Offset: 0x00009FCC
	[JsonIgnore]
	public int? JoinTimeoutRemainingSeconds
	{
		get
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(60.0);
			int num = (int)TimeUtils.GetTimeUntil(this.createdAt + timeSpan.TotalMilliseconds).TotalSeconds;
			if (num <= 0)
			{
				return null;
			}
			return new int?(num);
		}
	}
}
