using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200009B RID: 155
public readonly struct BackendMessageSent : IEquatable<BackendMessageSent>
{
	// Token: 0x060004E7 RID: 1255 RVA: 0x0000CBFE File Offset: 0x0000ADFE
	public BackendMessageSent(string MessageName)
	{
		this.MessageName = MessageName;
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0000CC07 File Offset: 0x0000AE07
	// (set) Token: 0x060004E9 RID: 1257 RVA: 0x0000CBFE File Offset: 0x0000ADFE
	public string MessageName { get; set; }

	// Token: 0x060004EA RID: 1258 RVA: 0x0000CC10 File Offset: 0x0000AE10
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BackendMessageSent");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x0000CC5C File Offset: 0x0000AE5C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("MessageName = ");
		builder.Append(this.MessageName);
		return true;
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x0000CC78 File Offset: 0x0000AE78
	[CompilerGenerated]
	public static bool operator !=(BackendMessageSent left, BackendMessageSent right)
	{
		return !(left == right);
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x0000CC84 File Offset: 0x0000AE84
	[CompilerGenerated]
	public static bool operator ==(BackendMessageSent left, BackendMessageSent right)
	{
		return left.Equals(right);
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0000CC8E File Offset: 0x0000AE8E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<MessageName>k__BackingField);
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x0000CCA0 File Offset: 0x0000AEA0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BackendMessageSent && this.Equals((BackendMessageSent)obj);
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0000CCB8 File Offset: 0x0000AEB8
	[CompilerGenerated]
	public bool Equals(BackendMessageSent other)
	{
		return EqualityComparer<string>.Default.Equals(this.<MessageName>k__BackingField, other.<MessageName>k__BackingField);
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0000CCD0 File Offset: 0x0000AED0
	[CompilerGenerated]
	public void Deconstruct(out string MessageName)
	{
		MessageName = this.MessageName;
	}
}
