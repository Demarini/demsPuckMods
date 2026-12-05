using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004E5 RID: 1253
public readonly struct WorkshopItemsSubscribeRequested : IEquatable<WorkshopItemsSubscribeRequested>
{
	// Token: 0x06002D9D RID: 11677 RVA: 0x00075DE3 File Offset: 0x00073FE3
	public WorkshopItemsSubscribeRequested(string[] ModIds)
	{
		this.ModIds = ModIds;
	}

	// Token: 0x170006F2 RID: 1778
	// (get) Token: 0x06002D9E RID: 11678 RVA: 0x00075DEC File Offset: 0x00073FEC
	// (set) Token: 0x06002D9F RID: 11679 RVA: 0x00075DE3 File Offset: 0x00073FE3
	public string[] ModIds { get; set; }

	// Token: 0x06002DA0 RID: 11680 RVA: 0x00075DF4 File Offset: 0x00073FF4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("WorkshopItemsSubscribeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002DA1 RID: 11681 RVA: 0x00075E40 File Offset: 0x00074040
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ModIds = ");
		builder.Append(this.ModIds);
		return true;
	}

	// Token: 0x06002DA2 RID: 11682 RVA: 0x00075E5C File Offset: 0x0007405C
	[CompilerGenerated]
	public static bool operator !=(WorkshopItemsSubscribeRequested left, WorkshopItemsSubscribeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002DA3 RID: 11683 RVA: 0x00075E68 File Offset: 0x00074068
	[CompilerGenerated]
	public static bool operator ==(WorkshopItemsSubscribeRequested left, WorkshopItemsSubscribeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002DA4 RID: 11684 RVA: 0x00075E72 File Offset: 0x00074072
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string[]>.Default.GetHashCode(this.<ModIds>k__BackingField);
	}

	// Token: 0x06002DA5 RID: 11685 RVA: 0x00075E84 File Offset: 0x00074084
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is WorkshopItemsSubscribeRequested && this.Equals((WorkshopItemsSubscribeRequested)obj);
	}

	// Token: 0x06002DA6 RID: 11686 RVA: 0x00075E9C File Offset: 0x0007409C
	[CompilerGenerated]
	public bool Equals(WorkshopItemsSubscribeRequested other)
	{
		return EqualityComparer<string[]>.Default.Equals(this.<ModIds>k__BackingField, other.<ModIds>k__BackingField);
	}

	// Token: 0x06002DA7 RID: 11687 RVA: 0x00075EB4 File Offset: 0x000740B4
	[CompilerGenerated]
	public void Deconstruct(out string[] ModIds)
	{
		ModIds = this.ModIds;
	}
}
