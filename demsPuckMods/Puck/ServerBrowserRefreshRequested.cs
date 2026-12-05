using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000402 RID: 1026
public readonly struct ServerBrowserRefreshRequested : IEquatable<ServerBrowserRefreshRequested>
{
	// Token: 0x06002397 RID: 9111 RVA: 0x00062764 File Offset: 0x00060964
	public ServerBrowserRefreshRequested(bool IsForced)
	{
		this.IsForced = IsForced;
	}

	// Token: 0x1700058F RID: 1423
	// (get) Token: 0x06002398 RID: 9112 RVA: 0x0006276D File Offset: 0x0006096D
	// (set) Token: 0x06002399 RID: 9113 RVA: 0x00062764 File Offset: 0x00060964
	public bool IsForced { get; set; }

	// Token: 0x0600239A RID: 9114 RVA: 0x00062778 File Offset: 0x00060978
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerBrowserRefreshRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600239B RID: 9115 RVA: 0x000627C4 File Offset: 0x000609C4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("IsForced = ");
		builder.Append(this.IsForced.ToString());
		return true;
	}

	// Token: 0x0600239C RID: 9116 RVA: 0x000627F9 File Offset: 0x000609F9
	[CompilerGenerated]
	public static bool operator !=(ServerBrowserRefreshRequested left, ServerBrowserRefreshRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600239D RID: 9117 RVA: 0x00062805 File Offset: 0x00060A05
	[CompilerGenerated]
	public static bool operator ==(ServerBrowserRefreshRequested left, ServerBrowserRefreshRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600239E RID: 9118 RVA: 0x0006280F File Offset: 0x00060A0F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<IsForced>k__BackingField);
	}

	// Token: 0x0600239F RID: 9119 RVA: 0x00062821 File Offset: 0x00060A21
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerBrowserRefreshRequested && this.Equals((ServerBrowserRefreshRequested)obj);
	}

	// Token: 0x060023A0 RID: 9120 RVA: 0x00062839 File Offset: 0x00060A39
	[CompilerGenerated]
	public bool Equals(ServerBrowserRefreshRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<IsForced>k__BackingField, other.<IsForced>k__BackingField);
	}

	// Token: 0x060023A1 RID: 9121 RVA: 0x00062851 File Offset: 0x00060A51
	[CompilerGenerated]
	public void Deconstruct(out bool IsForced)
	{
		IsForced = this.IsForced;
	}
}
