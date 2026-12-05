using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C3 RID: 1219
public readonly struct WebApiAuthTicketReplacementScheduled : IEquatable<WebApiAuthTicketReplacementScheduled>
{
	// Token: 0x06002C77 RID: 11383 RVA: 0x000741AE File Offset: 0x000723AE
	public WebApiAuthTicketReplacementScheduled(string RejectionReason, float DelaySeconds)
	{
		this.RejectionReason = RejectionReason;
		this.DelaySeconds = DelaySeconds;
	}

	// Token: 0x170006CB RID: 1739
	// (get) Token: 0x06002C78 RID: 11384 RVA: 0x000741BE File Offset: 0x000723BE
	// (set) Token: 0x06002C79 RID: 11385 RVA: 0x000741C6 File Offset: 0x000723C6
	public string RejectionReason { get; set; }

	// Token: 0x170006CC RID: 1740
	// (get) Token: 0x06002C7A RID: 11386 RVA: 0x000741CF File Offset: 0x000723CF
	// (set) Token: 0x06002C7B RID: 11387 RVA: 0x000741D7 File Offset: 0x000723D7
	public float DelaySeconds { get; set; }

	// Token: 0x06002C7C RID: 11388 RVA: 0x000741E0 File Offset: 0x000723E0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("WebApiAuthTicketReplacementScheduled");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002C7D RID: 11389 RVA: 0x0007422C File Offset: 0x0007242C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("RejectionReason = ");
		builder.Append(this.RejectionReason);
		builder.Append(", DelaySeconds = ");
		builder.Append(this.DelaySeconds.ToString());
		return true;
	}

	// Token: 0x06002C7E RID: 11390 RVA: 0x0007427A File Offset: 0x0007247A
	[CompilerGenerated]
	public static bool operator !=(WebApiAuthTicketReplacementScheduled left, WebApiAuthTicketReplacementScheduled right)
	{
		return !(left == right);
	}

	// Token: 0x06002C7F RID: 11391 RVA: 0x00074286 File Offset: 0x00072486
	[CompilerGenerated]
	public static bool operator ==(WebApiAuthTicketReplacementScheduled left, WebApiAuthTicketReplacementScheduled right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002C80 RID: 11392 RVA: 0x00074290 File Offset: 0x00072490
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<RejectionReason>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<DelaySeconds>k__BackingField);
	}

	// Token: 0x06002C81 RID: 11393 RVA: 0x000742B9 File Offset: 0x000724B9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is WebApiAuthTicketReplacementScheduled && this.Equals((WebApiAuthTicketReplacementScheduled)obj);
	}

	// Token: 0x06002C82 RID: 11394 RVA: 0x000742D1 File Offset: 0x000724D1
	[CompilerGenerated]
	public bool Equals(WebApiAuthTicketReplacementScheduled other)
	{
		return EqualityComparer<string>.Default.Equals(this.<RejectionReason>k__BackingField, other.<RejectionReason>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<DelaySeconds>k__BackingField, other.<DelaySeconds>k__BackingField);
	}

	// Token: 0x06002C83 RID: 11395 RVA: 0x00074303 File Offset: 0x00072503
	[CompilerGenerated]
	public void Deconstruct(out string RejectionReason, out float DelaySeconds)
	{
		RejectionReason = this.RejectionReason;
		DelaySeconds = this.DelaySeconds;
	}
}
