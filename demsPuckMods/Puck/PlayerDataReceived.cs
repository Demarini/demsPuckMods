using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000E3 RID: 227
public readonly struct PlayerDataReceived : IEquatable<PlayerDataReceived>
{
	// Token: 0x060007A9 RID: 1961 RVA: 0x000121F5 File Offset: 0x000103F5
	public PlayerDataReceived(PlayerDataMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x060007AA RID: 1962 RVA: 0x000121FE File Offset: 0x000103FE
	// (set) Token: 0x060007AB RID: 1963 RVA: 0x000121F5 File Offset: 0x000103F5
	public PlayerDataMessage Message { get; set; }

	// Token: 0x060007AC RID: 1964 RVA: 0x00012208 File Offset: 0x00010408
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerDataReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x00012254 File Offset: 0x00010454
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x00012270 File Offset: 0x00010470
	[CompilerGenerated]
	public static bool operator !=(PlayerDataReceived left, PlayerDataReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x0001227C File Offset: 0x0001047C
	[CompilerGenerated]
	public static bool operator ==(PlayerDataReceived left, PlayerDataReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x00012286 File Offset: 0x00010486
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerDataMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x00012298 File Offset: 0x00010498
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerDataReceived && this.Equals((PlayerDataReceived)obj);
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x000122B0 File Offset: 0x000104B0
	[CompilerGenerated]
	public bool Equals(PlayerDataReceived other)
	{
		return EqualityComparer<PlayerDataMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x000122C8 File Offset: 0x000104C8
	[CompilerGenerated]
	public void Deconstruct(out PlayerDataMessage Message)
	{
		Message = this.Message;
	}
}
