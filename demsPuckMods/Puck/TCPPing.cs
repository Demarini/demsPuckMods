using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000205 RID: 517
public readonly struct TCPPing<TReply> : IEquatable<TCPPing<!0>>
{
	// Token: 0x06000F6D RID: 3949 RVA: 0x00021E06 File Offset: 0x00020006
	public TCPPing(TReply Reply, int RoundTripMs)
	{
		this.Reply = Reply;
		this.RoundTripMs = RoundTripMs;
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06000F6E RID: 3950 RVA: 0x00021E16 File Offset: 0x00020016
	// (set) Token: 0x06000F6F RID: 3951 RVA: 0x00021E1E File Offset: 0x0002001E
	public TReply Reply { get; set; }

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x06000F70 RID: 3952 RVA: 0x00021E27 File Offset: 0x00020027
	// (set) Token: 0x06000F71 RID: 3953 RVA: 0x00021E2F File Offset: 0x0002002F
	public int RoundTripMs { get; set; }

	// Token: 0x06000F72 RID: 3954 RVA: 0x00021E38 File Offset: 0x00020038
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TCPPing");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000F73 RID: 3955 RVA: 0x00021E84 File Offset: 0x00020084
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Reply = ");
		builder.Append(this.Reply);
		builder.Append(", RoundTripMs = ");
		builder.Append(this.RoundTripMs.ToString());
		return true;
	}

	// Token: 0x06000F74 RID: 3956 RVA: 0x00021ED7 File Offset: 0x000200D7
	[CompilerGenerated]
	public static bool operator !=(TCPPing<TReply> left, TCPPing<TReply> right)
	{
		return !(left == right);
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x00021EE3 File Offset: 0x000200E3
	[CompilerGenerated]
	public static bool operator ==(TCPPing<TReply> left, TCPPing<TReply> right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x00021EED File Offset: 0x000200ED
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<!0>.Default.GetHashCode(this.<Reply>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<RoundTripMs>k__BackingField);
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x00021F16 File Offset: 0x00020116
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TCPPing<!0> && this.Equals((TCPPing<!0>)obj);
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x00021F2E File Offset: 0x0002012E
	[CompilerGenerated]
	public bool Equals(TCPPing<TReply> other)
	{
		return EqualityComparer<!0>.Default.Equals(this.<Reply>k__BackingField, other.<Reply>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<RoundTripMs>k__BackingField, other.<RoundTripMs>k__BackingField);
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x00021F60 File Offset: 0x00020160
	[CompilerGenerated]
	public void Deconstruct(out TReply Reply, out int RoundTripMs)
	{
		Reply = this.Reply;
		RoundTripMs = this.RoundTripMs;
	}
}
