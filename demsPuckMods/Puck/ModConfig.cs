using System;

// Token: 0x02000418 RID: 1048
public class ModConfig
{
	// Token: 0x1700059D RID: 1437
	// (get) Token: 0x06002421 RID: 9249 RVA: 0x00064101 File Offset: 0x00062301
	// (set) Token: 0x06002422 RID: 9250 RVA: 0x00064109 File Offset: 0x00062309
	public string id { get; set; }

	// Token: 0x1700059E RID: 1438
	// (get) Token: 0x06002423 RID: 9251 RVA: 0x00064112 File Offset: 0x00062312
	// (set) Token: 0x06002424 RID: 9252 RVA: 0x0006411A File Offset: 0x0006231A
	public bool isEnabled { get; set; }

	// Token: 0x1700059F RID: 1439
	// (get) Token: 0x06002425 RID: 9253 RVA: 0x00064123 File Offset: 0x00062323
	// (set) Token: 0x06002426 RID: 9254 RVA: 0x0006412B File Offset: 0x0006232B
	public bool isClientRequired { get; set; }
}
