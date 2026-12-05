using System;
using System.Linq;
using System.Text.Json.Serialization;

// Token: 0x02000039 RID: 57
public class Item
{
	// Token: 0x17000046 RID: 70
	// (get) Token: 0x06000191 RID: 401 RVA: 0x0000581C File Offset: 0x00003A1C
	// (set) Token: 0x06000192 RID: 402 RVA: 0x00005824 File Offset: 0x00003A24
	public int id { get; set; }

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x06000193 RID: 403 RVA: 0x0000582D File Offset: 0x00003A2D
	// (set) Token: 0x06000194 RID: 404 RVA: 0x00005835 File Offset: 0x00003A35
	public string name { get; set; }

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x06000195 RID: 405 RVA: 0x0000583E File Offset: 0x00003A3E
	// (set) Token: 0x06000196 RID: 406 RVA: 0x00005846 File Offset: 0x00003A46
	public string description { get; set; }

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x06000197 RID: 407 RVA: 0x0000584F File Offset: 0x00003A4F
	// (set) Token: 0x06000198 RID: 408 RVA: 0x00005857 File Offset: 0x00003A57
	public string[] categories { get; set; } = new string[0];

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x06000199 RID: 409 RVA: 0x00005860 File Offset: 0x00003A60
	// (set) Token: 0x0600019A RID: 410 RVA: 0x00005868 File Offset: 0x00003A68
	public int price { get; set; }

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x0600019B RID: 411 RVA: 0x00005871 File Offset: 0x00003A71
	// (set) Token: 0x0600019C RID: 412 RVA: 0x00005879 File Offset: 0x00003A79
	public string code { get; set; }

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x0600019D RID: 413 RVA: 0x00005882 File Offset: 0x00003A82
	[JsonIgnore]
	public bool IsFlag
	{
		get
		{
			return this.categories.Contains("flag");
		}
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x0600019E RID: 414 RVA: 0x00005894 File Offset: 0x00003A94
	[JsonIgnore]
	public bool IsHeadgear
	{
		get
		{
			return this.categories.Contains("headgear");
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x0600019F RID: 415 RVA: 0x000058A6 File Offset: 0x00003AA6
	[JsonIgnore]
	public bool IsMustache
	{
		get
		{
			return this.categories.Contains("mustache");
		}
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060001A0 RID: 416 RVA: 0x000058B8 File Offset: 0x00003AB8
	[JsonIgnore]
	public bool IsBeard
	{
		get
		{
			return this.categories.Contains("beard");
		}
	}

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060001A1 RID: 417 RVA: 0x000058CA File Offset: 0x00003ACA
	[JsonIgnore]
	public bool IsJersey
	{
		get
		{
			return this.categories.Contains("jersey");
		}
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060001A2 RID: 418 RVA: 0x000058DC File Offset: 0x00003ADC
	[JsonIgnore]
	public bool IsStickSkin
	{
		get
		{
			return this.categories.Contains("stickSkin");
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060001A3 RID: 419 RVA: 0x000058EE File Offset: 0x00003AEE
	[JsonIgnore]
	public bool IsStickShaftTape
	{
		get
		{
			return this.categories.Contains("stickShaftTape");
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060001A4 RID: 420 RVA: 0x00005900 File Offset: 0x00003B00
	[JsonIgnore]
	public bool IsStickBladeTape
	{
		get
		{
			return this.categories.Contains("stickBladeTape");
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060001A5 RID: 421 RVA: 0x00005912 File Offset: 0x00003B12
	[JsonIgnore]
	public bool HasRolePostfix
	{
		get
		{
			return this.categories.Contains("attacker") || this.categories.Contains("goalie");
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060001A6 RID: 422 RVA: 0x00005938 File Offset: 0x00003B38
	[JsonIgnore]
	public bool IsAttackerItem
	{
		get
		{
			return !this.HasRolePostfix || this.categories.Contains("attacker");
		}
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x060001A7 RID: 423 RVA: 0x00005954 File Offset: 0x00003B54
	[JsonIgnore]
	public bool IsGoalieItem
	{
		get
		{
			return !this.HasRolePostfix || this.categories.Contains("goalie");
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x060001A8 RID: 424 RVA: 0x00005970 File Offset: 0x00003B70
	[JsonIgnore]
	public bool IsPurchased
	{
		get
		{
			return GlobalStateManager.PlayerState.PlayerData != null && GlobalStateManager.PlayerState.PlayerData.items.Any((PlayerItem item) => item.itemId == this.id);
		}
	}

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x060001A9 RID: 425 RVA: 0x000059B1 File Offset: 0x00003BB1
	[JsonIgnore]
	public bool IsOwned
	{
		get
		{
			return this.price == 0 || this.IsPurchased;
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x060001AA RID: 426 RVA: 0x000059C3 File Offset: 0x00003BC3
	[JsonIgnore]
	public bool IsUnlisted
	{
		get
		{
			return this.categories.Contains("unlisted");
		}
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x060001AB RID: 427 RVA: 0x000059D5 File Offset: 0x00003BD5
	[JsonIgnore]
	public string EditorDisplayName
	{
		get
		{
			return string.Format("{0} ({1})", this.name, this.id);
		}
	}
}
