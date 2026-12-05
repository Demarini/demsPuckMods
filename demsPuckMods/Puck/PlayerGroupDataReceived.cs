using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000E5 RID: 229
public readonly struct PlayerGroupDataReceived : IEquatable<PlayerGroupDataReceived>
{
	// Token: 0x060007BF RID: 1983 RVA: 0x000123AE File Offset: 0x000105AE
	public PlayerGroupDataReceived(PlayerGroupDataMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x060007C0 RID: 1984 RVA: 0x000123B7 File Offset: 0x000105B7
	// (set) Token: 0x060007C1 RID: 1985 RVA: 0x000123AE File Offset: 0x000105AE
	public PlayerGroupDataMessage Message { get; set; }

	// Token: 0x060007C2 RID: 1986 RVA: 0x000123C0 File Offset: 0x000105C0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGroupDataReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x0001240C File Offset: 0x0001060C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x00012428 File Offset: 0x00010628
	[CompilerGenerated]
	public static bool operator !=(PlayerGroupDataReceived left, PlayerGroupDataReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00012434 File Offset: 0x00010634
	[CompilerGenerated]
	public static bool operator ==(PlayerGroupDataReceived left, PlayerGroupDataReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x0001243E File Offset: 0x0001063E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerGroupDataMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00012450 File Offset: 0x00010650
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGroupDataReceived && this.Equals((PlayerGroupDataReceived)obj);
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00012468 File Offset: 0x00010668
	[CompilerGenerated]
	public bool Equals(PlayerGroupDataReceived other)
	{
		return EqualityComparer<PlayerGroupDataMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00012480 File Offset: 0x00010680
	[CompilerGenerated]
	public void Deconstruct(out PlayerGroupDataMessage Message)
	{
		Message = this.Message;
	}
}
