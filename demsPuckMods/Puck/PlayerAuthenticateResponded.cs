using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000EE RID: 238
public readonly struct PlayerAuthenticateResponded : IEquatable<PlayerAuthenticateResponded>
{
	// Token: 0x06000817 RID: 2071 RVA: 0x00012A8E File Offset: 0x00010C8E
	public PlayerAuthenticateResponded(PlayerAuthenticateRequest Request, PlayerAuthenticateResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000818 RID: 2072 RVA: 0x00012A9E File Offset: 0x00010C9E
	// (set) Token: 0x06000819 RID: 2073 RVA: 0x00012AA6 File Offset: 0x00010CA6
	public PlayerAuthenticateRequest Request { get; set; }

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x0600081A RID: 2074 RVA: 0x00012AAF File Offset: 0x00010CAF
	// (set) Token: 0x0600081B RID: 2075 RVA: 0x00012AB7 File Offset: 0x00010CB7
	public PlayerAuthenticateResponse Response { get; set; }

	// Token: 0x0600081C RID: 2076 RVA: 0x00012AC0 File Offset: 0x00010CC0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerAuthenticateResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x00012B0C File Offset: 0x00010D0C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x00012B41 File Offset: 0x00010D41
	[CompilerGenerated]
	public static bool operator !=(PlayerAuthenticateResponded left, PlayerAuthenticateResponded right)
	{
		return !(left == right);
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x00012B4D File Offset: 0x00010D4D
	[CompilerGenerated]
	public static bool operator ==(PlayerAuthenticateResponded left, PlayerAuthenticateResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x00012B57 File Offset: 0x00010D57
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerAuthenticateRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerAuthenticateResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x00012B80 File Offset: 0x00010D80
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerAuthenticateResponded && this.Equals((PlayerAuthenticateResponded)obj);
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x00012B98 File Offset: 0x00010D98
	[CompilerGenerated]
	public bool Equals(PlayerAuthenticateResponded other)
	{
		return EqualityComparer<PlayerAuthenticateRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerAuthenticateResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x00012BCA File Offset: 0x00010DCA
	[CompilerGenerated]
	public void Deconstruct(out PlayerAuthenticateRequest Request, out PlayerAuthenticateResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
