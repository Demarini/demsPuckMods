using System;

// Token: 0x02000084 RID: 132
public class Probe
{
	// Token: 0x170000DB RID: 219
	// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000C0B1 File Offset: 0x0000A2B1
	// (set) Token: 0x0600042B RID: 1067 RVA: 0x0000C0B9 File Offset: 0x0000A2B9
	public string id { get; set; }

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000C0C2 File Offset: 0x0000A2C2
	// (set) Token: 0x0600042D RID: 1069 RVA: 0x0000C0CA File Offset: 0x0000A2CA
	public string providerId { get; set; }

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x0600042E RID: 1070 RVA: 0x0000C0D3 File Offset: 0x0000A2D3
	// (set) Token: 0x0600042F RID: 1071 RVA: 0x0000C0DB File Offset: 0x0000A2DB
	public string host { get; set; }

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000430 RID: 1072 RVA: 0x0000C0E4 File Offset: 0x0000A2E4
	// (set) Token: 0x06000431 RID: 1073 RVA: 0x0000C0EC File Offset: 0x0000A2EC
	public ushort port { get; set; }

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000432 RID: 1074 RVA: 0x0000C0F5 File Offset: 0x0000A2F5
	// (set) Token: 0x06000433 RID: 1075 RVA: 0x0000C0FD File Offset: 0x0000A2FD
	public float latitude { get; set; }

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000434 RID: 1076 RVA: 0x0000C106 File Offset: 0x0000A306
	// (set) Token: 0x06000435 RID: 1077 RVA: 0x0000C10E File Offset: 0x0000A30E
	public float longitude { get; set; }

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000436 RID: 1078 RVA: 0x0000C117 File Offset: 0x0000A317
	// (set) Token: 0x06000437 RID: 1079 RVA: 0x0000C11F File Offset: 0x0000A31F
	public string continent { get; set; }

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x06000438 RID: 1080 RVA: 0x0000C128 File Offset: 0x0000A328
	// (set) Token: 0x06000439 RID: 1081 RVA: 0x0000C130 File Offset: 0x0000A330
	public string country { get; set; }

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x0600043A RID: 1082 RVA: 0x0000C139 File Offset: 0x0000A339
	// (set) Token: 0x0600043B RID: 1083 RVA: 0x0000C141 File Offset: 0x0000A341
	public string city { get; set; }

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x0600043C RID: 1084 RVA: 0x0000C14A File Offset: 0x0000A34A
	// (set) Token: 0x0600043D RID: 1085 RVA: 0x0000C152 File Offset: 0x0000A352
	public int priority { get; set; }

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x0600043E RID: 1086 RVA: 0x0000C15B File Offset: 0x0000A35B
	// (set) Token: 0x0600043F RID: 1087 RVA: 0x0000C163 File Offset: 0x0000A363
	public int? freeCpuUnits { get; set; }

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000C16C File Offset: 0x0000A36C
	// (set) Token: 0x06000441 RID: 1089 RVA: 0x0000C174 File Offset: 0x0000A374
	public int? freeMemoryMb { get; set; }

	// Token: 0x06000442 RID: 1090 RVA: 0x0000C17D File Offset: 0x0000A37D
	public string ToLabel()
	{
		return (ProbeUtils.GetContinentCode(this.continent) + ": " + this.city).ToUpper();
	}

	// Token: 0x06000443 RID: 1091 RVA: 0x0000C1A0 File Offset: 0x0000A3A0
	public override string ToString()
	{
		return string.Format("id: {0}, providerId: {1}, host: {2}, port: {3}, latitude: {4}, longitude: {5}, ", new object[]
		{
			this.id,
			this.providerId,
			this.host,
			this.port,
			this.latitude,
			this.longitude
		}) + string.Format("continent: {0}, country: {1}, city: {2}, priority: {3}, freeCpuUnits: {4}, freeMemoryMb: {5}", new object[]
		{
			this.continent,
			this.country,
			this.city,
			this.priority,
			this.freeCpuUnits,
			this.freeMemoryMb
		});
	}
}
