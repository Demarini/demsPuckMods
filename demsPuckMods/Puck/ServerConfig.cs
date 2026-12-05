using System;
using System.Linq;
using System.Text.Json.Serialization;

// Token: 0x02000420 RID: 1056
public class ServerConfig
{
	// Token: 0x170005A3 RID: 1443
	// (get) Token: 0x06002464 RID: 9316 RVA: 0x00064C19 File Offset: 0x00062E19
	// (set) Token: 0x06002465 RID: 9317 RVA: 0x00064C21 File Offset: 0x00062E21
	public ushort port { get; set; } = 30609;

	// Token: 0x170005A4 RID: 1444
	// (get) Token: 0x06002466 RID: 9318 RVA: 0x00064C2A File Offset: 0x00062E2A
	// (set) Token: 0x06002467 RID: 9319 RVA: 0x00064C32 File Offset: 0x00062E32
	public string name { get; set; } = "MY PUCK SERVER";

	// Token: 0x170005A5 RID: 1445
	// (get) Token: 0x06002468 RID: 9320 RVA: 0x00064C3B File Offset: 0x00062E3B
	// (set) Token: 0x06002469 RID: 9321 RVA: 0x00064C43 File Offset: 0x00062E43
	public int maxPlayers { get; set; } = 12;

	// Token: 0x170005A6 RID: 1446
	// (get) Token: 0x0600246A RID: 9322 RVA: 0x00064C4C File Offset: 0x00062E4C
	// (set) Token: 0x0600246B RID: 9323 RVA: 0x00064C54 File Offset: 0x00062E54
	public string password { get; set; }

	// Token: 0x170005A7 RID: 1447
	// (get) Token: 0x0600246C RID: 9324 RVA: 0x00064C5D File Offset: 0x00062E5D
	// (set) Token: 0x0600246D RID: 9325 RVA: 0x00064C65 File Offset: 0x00062E65
	public int tickRate { get; set; } = 200;

	// Token: 0x170005A8 RID: 1448
	// (get) Token: 0x0600246E RID: 9326 RVA: 0x00064C6E File Offset: 0x00062E6E
	// (set) Token: 0x0600246F RID: 9327 RVA: 0x00064C76 File Offset: 0x00062E76
	public bool isPublic { get; set; } = true;

	// Token: 0x170005A9 RID: 1449
	// (get) Token: 0x06002470 RID: 9328 RVA: 0x00064C7F File Offset: 0x00062E7F
	// (set) Token: 0x06002471 RID: 9329 RVA: 0x00064C87 File Offset: 0x00062E87
	public bool useVoip { get; set; }

	// Token: 0x170005AA RID: 1450
	// (get) Token: 0x06002472 RID: 9330 RVA: 0x00064C90 File Offset: 0x00062E90
	// (set) Token: 0x06002473 RID: 9331 RVA: 0x00064C98 File Offset: 0x00062E98
	public bool useWhitelist { get; set; }

	// Token: 0x170005AB RID: 1451
	// (get) Token: 0x06002474 RID: 9332 RVA: 0x00064CA1 File Offset: 0x00062EA1
	// (set) Token: 0x06002475 RID: 9333 RVA: 0x00064CA9 File Offset: 0x00062EA9
	public ModConfig[] mods { get; set; } = ServerHostingConstants.DEFAULT_SERVER_MODS;

	// Token: 0x170005AC RID: 1452
	// (get) Token: 0x06002476 RID: 9334 RVA: 0x00064CB2 File Offset: 0x00062EB2
	// (set) Token: 0x06002477 RID: 9335 RVA: 0x00064CBA File Offset: 0x00062EBA
	public string gameMode { get; set; } = "public";

	// Token: 0x170005AD RID: 1453
	// (get) Token: 0x06002478 RID: 9336 RVA: 0x00064CC3 File Offset: 0x00062EC3
	// (set) Token: 0x06002479 RID: 9337 RVA: 0x00064CCB File Offset: 0x00062ECB
	public string level { get; set; } = "default";

	// Token: 0x170005AE RID: 1454
	// (get) Token: 0x0600247A RID: 9338 RVA: 0x00064CD4 File Offset: 0x00062ED4
	// (set) Token: 0x0600247B RID: 9339 RVA: 0x00064CDC File Offset: 0x00062EDC
	public float approvalTimeout { get; set; } = 8f;

	// Token: 0x170005AF RID: 1455
	// (get) Token: 0x0600247C RID: 9340 RVA: 0x00064CE8 File Offset: 0x00062EE8
	[JsonIgnore]
	public string[] EnabledModIds
	{
		get
		{
			return (from mod in this.mods
			where mod.isEnabled
			select mod.id).ToArray<string>();
		}
	}

	// Token: 0x170005B0 RID: 1456
	// (get) Token: 0x0600247D RID: 9341 RVA: 0x00064D48 File Offset: 0x00062F48
	[JsonIgnore]
	public string[] ClientRequiredModIds
	{
		get
		{
			return (from mod in this.mods
			where mod.isClientRequired
			select mod.id).ToArray<string>();
		}
	}
}
