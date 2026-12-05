using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200042D RID: 1069
public readonly struct ServerStarted : IServerEvent, IEquatable<ServerStarted>
{
	// Token: 0x060024E8 RID: 9448 RVA: 0x0006583E File Offset: 0x00063A3E
	public ServerStarted(ServerConfig ServerConfig)
	{
		this.ServerConfig = ServerConfig;
	}

	// Token: 0x170005BE RID: 1470
	// (get) Token: 0x060024E9 RID: 9449 RVA: 0x00065847 File Offset: 0x00063A47
	// (set) Token: 0x060024EA RID: 9450 RVA: 0x0006583E File Offset: 0x00063A3E
	public ServerConfig ServerConfig { get; set; }

	// Token: 0x060024EB RID: 9451 RVA: 0x00065850 File Offset: 0x00063A50
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060024EC RID: 9452 RVA: 0x0006589C File Offset: 0x00063A9C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ServerConfig = ");
		builder.Append(this.ServerConfig);
		return true;
	}

	// Token: 0x060024ED RID: 9453 RVA: 0x000658B8 File Offset: 0x00063AB8
	[CompilerGenerated]
	public static bool operator !=(ServerStarted left, ServerStarted right)
	{
		return !(left == right);
	}

	// Token: 0x060024EE RID: 9454 RVA: 0x000658C4 File Offset: 0x00063AC4
	[CompilerGenerated]
	public static bool operator ==(ServerStarted left, ServerStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x060024EF RID: 9455 RVA: 0x000658CE File Offset: 0x00063ACE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerConfig>.Default.GetHashCode(this.<ServerConfig>k__BackingField);
	}

	// Token: 0x060024F0 RID: 9456 RVA: 0x000658E0 File Offset: 0x00063AE0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerStarted && this.Equals((ServerStarted)obj);
	}

	// Token: 0x060024F1 RID: 9457 RVA: 0x000658F8 File Offset: 0x00063AF8
	[CompilerGenerated]
	public bool Equals(ServerStarted other)
	{
		return EqualityComparer<ServerConfig>.Default.Equals(this.<ServerConfig>k__BackingField, other.<ServerConfig>k__BackingField);
	}

	// Token: 0x060024F2 RID: 9458 RVA: 0x00065910 File Offset: 0x00063B10
	[CompilerGenerated]
	public void Deconstruct(out ServerConfig ServerConfig)
	{
		ServerConfig = this.ServerConfig;
	}
}
