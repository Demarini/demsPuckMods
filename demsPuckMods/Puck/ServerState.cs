using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001A1 RID: 417
public readonly struct ServerState : IEquatable<ServerState>
{
	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06000C0C RID: 3084 RVA: 0x00019851 File Offset: 0x00017A51
	// (set) Token: 0x06000C0D RID: 3085 RVA: 0x00019859 File Offset: 0x00017A59
	public AuthenticationPhase AuthenticationPhase { get; set; }

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06000C0E RID: 3086 RVA: 0x00019862 File Offset: 0x00017A62
	// (set) Token: 0x06000C0F RID: 3087 RVA: 0x0001986A File Offset: 0x00017A6A
	public ServerData ServerData { get; set; }

	// Token: 0x06000C10 RID: 3088 RVA: 0x00019874 File Offset: 0x00017A74
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerState");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x000198C0 File Offset: 0x00017AC0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("AuthenticationPhase = ");
		builder.Append(this.AuthenticationPhase.ToString());
		builder.Append(", ServerData = ");
		builder.Append(this.ServerData);
		return true;
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x0001990E File Offset: 0x00017B0E
	[CompilerGenerated]
	public static bool operator !=(ServerState left, ServerState right)
	{
		return !(left == right);
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x0001991A File Offset: 0x00017B1A
	[CompilerGenerated]
	public static bool operator ==(ServerState left, ServerState right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x00019924 File Offset: 0x00017B24
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<AuthenticationPhase>.Default.GetHashCode(this.<AuthenticationPhase>k__BackingField) * -1521134295 + EqualityComparer<ServerData>.Default.GetHashCode(this.<ServerData>k__BackingField);
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x0001994D File Offset: 0x00017B4D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerState && this.Equals((ServerState)obj);
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x00019965 File Offset: 0x00017B65
	[CompilerGenerated]
	public bool Equals(ServerState other)
	{
		return EqualityComparer<AuthenticationPhase>.Default.Equals(this.<AuthenticationPhase>k__BackingField, other.<AuthenticationPhase>k__BackingField) && EqualityComparer<ServerData>.Default.Equals(this.<ServerData>k__BackingField, other.<ServerData>k__BackingField);
	}
}
