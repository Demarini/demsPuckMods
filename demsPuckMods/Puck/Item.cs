using System;
using System.Linq;
using System.Text.Json.Serialization;

// Token: 0x020000C1 RID: 193
public class Item
{
	// Token: 0x1700008C RID: 140
	// (get) Token: 0x060005EB RID: 1515 RVA: 0x000203A3 File Offset: 0x0001E5A3
	// (set) Token: 0x060005EC RID: 1516 RVA: 0x000203AB File Offset: 0x0001E5AB
	public int id { get; set; }

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x060005ED RID: 1517 RVA: 0x000203B4 File Offset: 0x0001E5B4
	// (set) Token: 0x060005EE RID: 1518 RVA: 0x000203BC File Offset: 0x0001E5BC
	public string name { get; set; }

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x060005EF RID: 1519 RVA: 0x000203C5 File Offset: 0x0001E5C5
	// (set) Token: 0x060005F0 RID: 1520 RVA: 0x000203CD File Offset: 0x0001E5CD
	public string description { get; set; }

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x060005F1 RID: 1521 RVA: 0x000203D6 File Offset: 0x0001E5D6
	// (set) Token: 0x060005F2 RID: 1522 RVA: 0x000203DE File Offset: 0x0001E5DE
	public string[] categories { get; set; } = new string[0];

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x060005F3 RID: 1523 RVA: 0x000203E7 File Offset: 0x0001E5E7
	// (set) Token: 0x060005F4 RID: 1524 RVA: 0x000203EF File Offset: 0x0001E5EF
	public int price { get; set; }

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x060005F5 RID: 1525 RVA: 0x000203F8 File Offset: 0x0001E5F8
	[JsonIgnore]
	public bool IsFlag
	{
		get
		{
			return this.categories.Contains("flag");
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0002040A File Offset: 0x0001E60A
	[JsonIgnore]
	public bool IsHeadgear
	{
		get
		{
			return this.categories.Contains("headgear");
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0002041C File Offset: 0x0001E61C
	[JsonIgnore]
	public bool IsMustache
	{
		get
		{
			return this.categories.Contains("mustache");
		}
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0002042E File Offset: 0x0001E62E
	[JsonIgnore]
	public bool IsBeard
	{
		get
		{
			return this.categories.Contains("beard");
		}
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00020440 File Offset: 0x0001E640
	[JsonIgnore]
	public bool IsJersey
	{
		get
		{
			return this.categories.Contains("jersey");
		}
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060005FA RID: 1530 RVA: 0x00020452 File Offset: 0x0001E652
	[JsonIgnore]
	public bool IsStickSkin
	{
		get
		{
			return this.categories.Contains("stickSkin");
		}
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060005FB RID: 1531 RVA: 0x00020464 File Offset: 0x0001E664
	[JsonIgnore]
	public bool IsStickShaftTape
	{
		get
		{
			return this.categories.Contains("stickShaftTape");
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x060005FC RID: 1532 RVA: 0x00020476 File Offset: 0x0001E676
	[JsonIgnore]
	public bool IsStickBladeTape
	{
		get
		{
			return this.categories.Contains("stickBladeTape");
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x060005FD RID: 1533 RVA: 0x00020488 File Offset: 0x0001E688
	[JsonIgnore]
	public bool HasRolePostfix
	{
		get
		{
			return this.categories.Contains("attacker") || this.categories.Contains("goalie");
		}
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x060005FE RID: 1534 RVA: 0x000204AE File Offset: 0x0001E6AE
	[JsonIgnore]
	public bool IsAttackerItem
	{
		get
		{
			return !this.HasRolePostfix || this.categories.Contains("attacker");
		}
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x060005FF RID: 1535 RVA: 0x000204CA File Offset: 0x0001E6CA
	[JsonIgnore]
	public bool IsGoalieItem
	{
		get
		{
			return !this.HasRolePostfix || this.categories.Contains("goalie");
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x06000600 RID: 1536 RVA: 0x000204E6 File Offset: 0x0001E6E6
	[JsonIgnore]
	public bool IsPurchased
	{
		get
		{
			return BackendManager.PlayerState.PlayerData != null && BackendManager.PlayerState.PlayerData.items.Any((PlayerItem item) => item.itemId == this.id);
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x06000601 RID: 1537 RVA: 0x00020516 File Offset: 0x0001E716
	[JsonIgnore]
	public bool IsOwned
	{
		get
		{
			return this.price == 0 || this.IsPurchased;
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000602 RID: 1538 RVA: 0x00020528 File Offset: 0x0001E728
	[JsonIgnore]
	public bool IsUnlisted
	{
		get
		{
			return this.categories.Contains("unlisted");
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x06000603 RID: 1539 RVA: 0x0002053A File Offset: 0x0001E73A
	[JsonIgnore]
	public string EditorDisplayName
	{
		get
		{
			return string.Format("{0} ({1})", this.name, this.id);
		}
	}
}
