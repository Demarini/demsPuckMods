using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C1 RID: 1217
public readonly struct GetTicketForWebApiResponse : IEquatable<GetTicketForWebApiResponse>
{
	// Token: 0x06002C61 RID: 11361 RVA: 0x00073FF6 File Offset: 0x000721F6
	public GetTicketForWebApiResponse(string Ticket)
	{
		this.Ticket = Ticket;
	}

	// Token: 0x170006C9 RID: 1737
	// (get) Token: 0x06002C62 RID: 11362 RVA: 0x00073FFF File Offset: 0x000721FF
	// (set) Token: 0x06002C63 RID: 11363 RVA: 0x00073FF6 File Offset: 0x000721F6
	public string Ticket { get; set; }

	// Token: 0x06002C64 RID: 11364 RVA: 0x00074008 File Offset: 0x00072208
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GetTicketForWebApiResponse");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002C65 RID: 11365 RVA: 0x00074054 File Offset: 0x00072254
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Ticket = ");
		builder.Append(this.Ticket);
		return true;
	}

	// Token: 0x06002C66 RID: 11366 RVA: 0x00074070 File Offset: 0x00072270
	[CompilerGenerated]
	public static bool operator !=(GetTicketForWebApiResponse left, GetTicketForWebApiResponse right)
	{
		return !(left == right);
	}

	// Token: 0x06002C67 RID: 11367 RVA: 0x0007407C File Offset: 0x0007227C
	[CompilerGenerated]
	public static bool operator ==(GetTicketForWebApiResponse left, GetTicketForWebApiResponse right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002C68 RID: 11368 RVA: 0x00074086 File Offset: 0x00072286
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Ticket>k__BackingField);
	}

	// Token: 0x06002C69 RID: 11369 RVA: 0x00074098 File Offset: 0x00072298
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GetTicketForWebApiResponse && this.Equals((GetTicketForWebApiResponse)obj);
	}

	// Token: 0x06002C6A RID: 11370 RVA: 0x000740B0 File Offset: 0x000722B0
	[CompilerGenerated]
	public bool Equals(GetTicketForWebApiResponse other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Ticket>k__BackingField, other.<Ticket>k__BackingField);
	}

	// Token: 0x06002C6B RID: 11371 RVA: 0x000740C8 File Offset: 0x000722C8
	[CompilerGenerated]
	public void Deconstruct(out string Ticket)
	{
		Ticket = this.Ticket;
	}
}
