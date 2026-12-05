using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000A5 RID: 165
public readonly struct MatchmakingStartFailed : IEquatable<MatchmakingStartFailed>
{
	// Token: 0x06000563 RID: 1379 RVA: 0x0000D864 File Offset: 0x0000BA64
	public MatchmakingStartFailed(string Error)
	{
		this.Error = Error;
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000564 RID: 1380 RVA: 0x0000D86D File Offset: 0x0000BA6D
	// (set) Token: 0x06000565 RID: 1381 RVA: 0x0000D864 File Offset: 0x0000BA64
	public string Error { get; set; }

	// Token: 0x06000566 RID: 1382 RVA: 0x0000D878 File Offset: 0x0000BA78
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchmakingStartFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x0000D8C4 File Offset: 0x0000BAC4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x0000D8E0 File Offset: 0x0000BAE0
	[CompilerGenerated]
	public static bool operator !=(MatchmakingStartFailed left, MatchmakingStartFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x0000D8EC File Offset: 0x0000BAEC
	[CompilerGenerated]
	public static bool operator ==(MatchmakingStartFailed left, MatchmakingStartFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x0000D8F6 File Offset: 0x0000BAF6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x0000D908 File Offset: 0x0000BB08
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchmakingStartFailed && this.Equals((MatchmakingStartFailed)obj);
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x0000D920 File Offset: 0x0000BB20
	[CompilerGenerated]
	public bool Equals(MatchmakingStartFailed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x0000D938 File Offset: 0x0000BB38
	[CompilerGenerated]
	public void Deconstruct(out string Error)
	{
		Error = this.Error;
	}
}
