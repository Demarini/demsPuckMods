using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F6 RID: 246
public readonly struct PlayerSetMaxRttResponded : IEquatable<PlayerSetMaxRttResponded>
{
	// Token: 0x0600087F RID: 2175 RVA: 0x0001350C File Offset: 0x0001170C
	public PlayerSetMaxRttResponded(PlayerSetMaxRttRequest Request, PlayerSetMaxRttResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x06000880 RID: 2176 RVA: 0x0001351C File Offset: 0x0001171C
	// (set) Token: 0x06000881 RID: 2177 RVA: 0x00013524 File Offset: 0x00011724
	public PlayerSetMaxRttRequest Request { get; set; }

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06000882 RID: 2178 RVA: 0x0001352D File Offset: 0x0001172D
	// (set) Token: 0x06000883 RID: 2179 RVA: 0x00013535 File Offset: 0x00011735
	public PlayerSetMaxRttResponse Response { get; set; }

	// Token: 0x06000884 RID: 2180 RVA: 0x00013540 File Offset: 0x00011740
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSetMaxRttResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x0001358C File Offset: 0x0001178C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x000135C1 File Offset: 0x000117C1
	[CompilerGenerated]
	public static bool operator !=(PlayerSetMaxRttResponded left, PlayerSetMaxRttResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x000135CD File Offset: 0x000117CD
	[CompilerGenerated]
	public static bool operator ==(PlayerSetMaxRttResponded left, PlayerSetMaxRttResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x000135D7 File Offset: 0x000117D7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerSetMaxRttRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerSetMaxRttResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x00013600 File Offset: 0x00011800
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerSetMaxRttResponded && this.Equals((PlayerSetMaxRttResponded)obj);
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x00013618 File Offset: 0x00011818
	[CompilerGenerated]
	public bool Equals(PlayerSetMaxRttResponded other)
	{
		return EqualityComparer<PlayerSetMaxRttRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerSetMaxRttResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0001364A File Offset: 0x0001184A
	[CompilerGenerated]
	public void Deconstruct(out PlayerSetMaxRttRequest Request, out PlayerSetMaxRttResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
