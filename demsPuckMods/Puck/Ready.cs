using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200042C RID: 1068
public readonly struct Ready : IServerEvent, IEquatable<Ready>
{
	// Token: 0x060024DD RID: 9437 RVA: 0x00065763 File Offset: 0x00063963
	public Ready(ServerConfig ServerConfig)
	{
		this.ServerConfig = ServerConfig;
	}

	// Token: 0x170005BD RID: 1469
	// (get) Token: 0x060024DE RID: 9438 RVA: 0x0006576C File Offset: 0x0006396C
	// (set) Token: 0x060024DF RID: 9439 RVA: 0x00065763 File Offset: 0x00063963
	public ServerConfig ServerConfig { get; set; }

	// Token: 0x060024E0 RID: 9440 RVA: 0x00065774 File Offset: 0x00063974
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Ready");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x000657C0 File Offset: 0x000639C0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ServerConfig = ");
		builder.Append(this.ServerConfig);
		return true;
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x000657DC File Offset: 0x000639DC
	[CompilerGenerated]
	public static bool operator !=(Ready left, Ready right)
	{
		return !(left == right);
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x000657E8 File Offset: 0x000639E8
	[CompilerGenerated]
	public static bool operator ==(Ready left, Ready right)
	{
		return left.Equals(right);
	}

	// Token: 0x060024E4 RID: 9444 RVA: 0x000657F2 File Offset: 0x000639F2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerConfig>.Default.GetHashCode(this.<ServerConfig>k__BackingField);
	}

	// Token: 0x060024E5 RID: 9445 RVA: 0x00065804 File Offset: 0x00063A04
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is Ready && this.Equals((Ready)obj);
	}

	// Token: 0x060024E6 RID: 9446 RVA: 0x0006581C File Offset: 0x00063A1C
	[CompilerGenerated]
	public bool Equals(Ready other)
	{
		return EqualityComparer<ServerConfig>.Default.Equals(this.<ServerConfig>k__BackingField, other.<ServerConfig>k__BackingField);
	}

	// Token: 0x060024E7 RID: 9447 RVA: 0x00065834 File Offset: 0x00063A34
	[CompilerGenerated]
	public void Deconstruct(out ServerConfig ServerConfig)
	{
		ServerConfig = this.ServerConfig;
	}
}
