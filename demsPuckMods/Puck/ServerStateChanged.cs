using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000CD RID: 205
public readonly struct ServerStateChanged : IEquatable<ServerStateChanged>
{
	// Token: 0x060006D5 RID: 1749 RVA: 0x0000FD8C File Offset: 0x0000DF8C
	public ServerStateChanged(ServerState OldServerState, ServerState NewServerState)
	{
		this.OldServerState = OldServerState;
		this.NewServerState = NewServerState;
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0000FD9C File Offset: 0x0000DF9C
	// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
	public ServerState OldServerState { get; set; }

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0000FDAD File Offset: 0x0000DFAD
	// (set) Token: 0x060006D9 RID: 1753 RVA: 0x0000FDB5 File Offset: 0x0000DFB5
	public ServerState NewServerState { get; set; }

	// Token: 0x060006DA RID: 1754 RVA: 0x0000FDC0 File Offset: 0x0000DFC0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x0000FE0C File Offset: 0x0000E00C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldServerState = ");
		builder.Append(this.OldServerState.ToString());
		builder.Append(", NewServerState = ");
		builder.Append(this.NewServerState.ToString());
		return true;
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x0000FE68 File Offset: 0x0000E068
	[CompilerGenerated]
	public static bool operator !=(ServerStateChanged left, ServerStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x0000FE74 File Offset: 0x0000E074
	[CompilerGenerated]
	public static bool operator ==(ServerStateChanged left, ServerStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x0000FE7E File Offset: 0x0000E07E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerState>.Default.GetHashCode(this.<OldServerState>k__BackingField) * -1521134295 + EqualityComparer<ServerState>.Default.GetHashCode(this.<NewServerState>k__BackingField);
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x0000FEA7 File Offset: 0x0000E0A7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerStateChanged && this.Equals((ServerStateChanged)obj);
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x0000FEBF File Offset: 0x0000E0BF
	[CompilerGenerated]
	public bool Equals(ServerStateChanged other)
	{
		return EqualityComparer<ServerState>.Default.Equals(this.<OldServerState>k__BackingField, other.<OldServerState>k__BackingField) && EqualityComparer<ServerState>.Default.Equals(this.<NewServerState>k__BackingField, other.<NewServerState>k__BackingField);
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0000FEF1 File Offset: 0x0000E0F1
	[CompilerGenerated]
	public void Deconstruct(out ServerState OldServerState, out ServerState NewServerState)
	{
		OldServerState = this.OldServerState;
		NewServerState = this.NewServerState;
	}
}
