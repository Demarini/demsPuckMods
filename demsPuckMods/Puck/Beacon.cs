using System;

// Token: 0x02000237 RID: 567
public class Beacon
{
	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06001028 RID: 4136 RVA: 0x00047EBE File Offset: 0x000460BE
	// (set) Token: 0x06001029 RID: 4137 RVA: 0x00047EC6 File Offset: 0x000460C6
	public string id { get; set; }

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x0600102A RID: 4138 RVA: 0x00047ECF File Offset: 0x000460CF
	// (set) Token: 0x0600102B RID: 4139 RVA: 0x00047ED7 File Offset: 0x000460D7
	public string host { get; set; }

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x0600102C RID: 4140 RVA: 0x00047EE0 File Offset: 0x000460E0
	// (set) Token: 0x0600102D RID: 4141 RVA: 0x00047EE8 File Offset: 0x000460E8
	public string fqdn { get; set; }

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x0600102E RID: 4142 RVA: 0x00047EF1 File Offset: 0x000460F1
	// (set) Token: 0x0600102F RID: 4143 RVA: 0x00047EF9 File Offset: 0x000460F9
	public ushort udp_port { get; set; }

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06001030 RID: 4144 RVA: 0x00047F02 File Offset: 0x00046102
	// (set) Token: 0x06001031 RID: 4145 RVA: 0x00047F0A File Offset: 0x0004610A
	public ushort tcp_port { get; set; }

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06001032 RID: 4146 RVA: 0x00047F13 File Offset: 0x00046113
	// (set) Token: 0x06001033 RID: 4147 RVA: 0x00047F1B File Offset: 0x0004611B
	public Location location { get; set; }
}
