using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200042E RID: 1070
public readonly struct ServerStopped : IServerEvent, IEquatable<ServerStopped>
{
	// Token: 0x060024F3 RID: 9459 RVA: 0x0006591A File Offset: 0x00063B1A
	public ServerStopped(bool WasHost)
	{
		this.WasHost = WasHost;
	}

	// Token: 0x170005BF RID: 1471
	// (get) Token: 0x060024F4 RID: 9460 RVA: 0x00065923 File Offset: 0x00063B23
	// (set) Token: 0x060024F5 RID: 9461 RVA: 0x0006591A File Offset: 0x00063B1A
	public bool WasHost { get; set; }

	// Token: 0x060024F6 RID: 9462 RVA: 0x0006592C File Offset: 0x00063B2C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerStopped");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060024F7 RID: 9463 RVA: 0x00065978 File Offset: 0x00063B78
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("WasHost = ");
		builder.Append(this.WasHost.ToString());
		return true;
	}

	// Token: 0x060024F8 RID: 9464 RVA: 0x000659AD File Offset: 0x00063BAD
	[CompilerGenerated]
	public static bool operator !=(ServerStopped left, ServerStopped right)
	{
		return !(left == right);
	}

	// Token: 0x060024F9 RID: 9465 RVA: 0x000659B9 File Offset: 0x00063BB9
	[CompilerGenerated]
	public static bool operator ==(ServerStopped left, ServerStopped right)
	{
		return left.Equals(right);
	}

	// Token: 0x060024FA RID: 9466 RVA: 0x000659C3 File Offset: 0x00063BC3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<WasHost>k__BackingField);
	}

	// Token: 0x060024FB RID: 9467 RVA: 0x000659D5 File Offset: 0x00063BD5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerStopped && this.Equals((ServerStopped)obj);
	}

	// Token: 0x060024FC RID: 9468 RVA: 0x000659ED File Offset: 0x00063BED
	[CompilerGenerated]
	public bool Equals(ServerStopped other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<WasHost>k__BackingField, other.<WasHost>k__BackingField);
	}

	// Token: 0x060024FD RID: 9469 RVA: 0x00065A05 File Offset: 0x00063C05
	[CompilerGenerated]
	public void Deconstruct(out bool WasHost)
	{
		WasHost = this.WasHost;
	}
}
