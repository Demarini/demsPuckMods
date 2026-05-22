using System;

// Token: 0x02000127 RID: 295
public class ModConfig
{
	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000834 RID: 2100 RVA: 0x00027B83 File Offset: 0x00025D83
	// (set) Token: 0x06000835 RID: 2101 RVA: 0x00027B8B File Offset: 0x00025D8B
	public string id { get; set; }

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000836 RID: 2102 RVA: 0x00027B94 File Offset: 0x00025D94
	// (set) Token: 0x06000837 RID: 2103 RVA: 0x00027B9C File Offset: 0x00025D9C
	public bool isEnabled { get; set; }

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000838 RID: 2104 RVA: 0x00027BA5 File Offset: 0x00025DA5
	// (set) Token: 0x06000839 RID: 2105 RVA: 0x00027BAD File Offset: 0x00025DAD
	public bool isClientRequired { get; set; }
}
