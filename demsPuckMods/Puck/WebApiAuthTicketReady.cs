using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C2 RID: 1218
public readonly struct WebApiAuthTicketReady : IEquatable<WebApiAuthTicketReady>
{
	// Token: 0x06002C6C RID: 11372 RVA: 0x000740D2 File Offset: 0x000722D2
	public WebApiAuthTicketReady(string Ticket)
	{
		this.Ticket = Ticket;
	}

	// Token: 0x170006CA RID: 1738
	// (get) Token: 0x06002C6D RID: 11373 RVA: 0x000740DB File Offset: 0x000722DB
	// (set) Token: 0x06002C6E RID: 11374 RVA: 0x000740D2 File Offset: 0x000722D2
	public string Ticket { get; set; }

	// Token: 0x06002C6F RID: 11375 RVA: 0x000740E4 File Offset: 0x000722E4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("WebApiAuthTicketReady");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002C70 RID: 11376 RVA: 0x00074130 File Offset: 0x00072330
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Ticket = ");
		builder.Append(this.Ticket);
		return true;
	}

	// Token: 0x06002C71 RID: 11377 RVA: 0x0007414C File Offset: 0x0007234C
	[CompilerGenerated]
	public static bool operator !=(WebApiAuthTicketReady left, WebApiAuthTicketReady right)
	{
		return !(left == right);
	}

	// Token: 0x06002C72 RID: 11378 RVA: 0x00074158 File Offset: 0x00072358
	[CompilerGenerated]
	public static bool operator ==(WebApiAuthTicketReady left, WebApiAuthTicketReady right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002C73 RID: 11379 RVA: 0x00074162 File Offset: 0x00072362
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Ticket>k__BackingField);
	}

	// Token: 0x06002C74 RID: 11380 RVA: 0x00074174 File Offset: 0x00072374
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is WebApiAuthTicketReady && this.Equals((WebApiAuthTicketReady)obj);
	}

	// Token: 0x06002C75 RID: 11381 RVA: 0x0007418C File Offset: 0x0007238C
	[CompilerGenerated]
	public bool Equals(WebApiAuthTicketReady other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Ticket>k__BackingField, other.<Ticket>k__BackingField);
	}

	// Token: 0x06002C76 RID: 11382 RVA: 0x000741A4 File Offset: 0x000723A4
	[CompilerGenerated]
	public void Deconstruct(out string Ticket)
	{
		Ticket = this.Ticket;
	}
}
