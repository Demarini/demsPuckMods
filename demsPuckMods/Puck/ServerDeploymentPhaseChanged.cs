using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000B6 RID: 182
public readonly struct ServerDeploymentPhaseChanged : IEquatable<ServerDeploymentPhaseChanged>
{
	// Token: 0x060005F5 RID: 1525 RVA: 0x0000E6AE File Offset: 0x0000C8AE
	public ServerDeploymentPhaseChanged(ServerDeploymentPhase OldServerDeploymentPhase, ServerDeploymentPhase NewServerDeploymentPhase)
	{
		this.OldServerDeploymentPhase = OldServerDeploymentPhase;
		this.NewServerDeploymentPhase = NewServerDeploymentPhase;
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0000E6BE File Offset: 0x0000C8BE
	// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0000E6C6 File Offset: 0x0000C8C6
	public ServerDeploymentPhase OldServerDeploymentPhase { get; set; }

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0000E6CF File Offset: 0x0000C8CF
	// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0000E6D7 File Offset: 0x0000C8D7
	public ServerDeploymentPhase NewServerDeploymentPhase { get; set; }

	// Token: 0x060005FA RID: 1530 RVA: 0x0000E6E0 File Offset: 0x0000C8E0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerDeploymentPhaseChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x0000E72C File Offset: 0x0000C92C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldServerDeploymentPhase = ");
		builder.Append(this.OldServerDeploymentPhase.ToString());
		builder.Append(", NewServerDeploymentPhase = ");
		builder.Append(this.NewServerDeploymentPhase.ToString());
		return true;
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x0000E788 File Offset: 0x0000C988
	[CompilerGenerated]
	public static bool operator !=(ServerDeploymentPhaseChanged left, ServerDeploymentPhaseChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x0000E794 File Offset: 0x0000C994
	[CompilerGenerated]
	public static bool operator ==(ServerDeploymentPhaseChanged left, ServerDeploymentPhaseChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x0000E79E File Offset: 0x0000C99E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerDeploymentPhase>.Default.GetHashCode(this.<OldServerDeploymentPhase>k__BackingField) * -1521134295 + EqualityComparer<ServerDeploymentPhase>.Default.GetHashCode(this.<NewServerDeploymentPhase>k__BackingField);
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x0000E7C7 File Offset: 0x0000C9C7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerDeploymentPhaseChanged && this.Equals((ServerDeploymentPhaseChanged)obj);
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x0000E7DF File Offset: 0x0000C9DF
	[CompilerGenerated]
	public bool Equals(ServerDeploymentPhaseChanged other)
	{
		return EqualityComparer<ServerDeploymentPhase>.Default.Equals(this.<OldServerDeploymentPhase>k__BackingField, other.<OldServerDeploymentPhase>k__BackingField) && EqualityComparer<ServerDeploymentPhase>.Default.Equals(this.<NewServerDeploymentPhase>k__BackingField, other.<NewServerDeploymentPhase>k__BackingField);
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x0000E811 File Offset: 0x0000CA11
	[CompilerGenerated]
	public void Deconstruct(out ServerDeploymentPhase OldServerDeploymentPhase, out ServerDeploymentPhase NewServerDeploymentPhase)
	{
		OldServerDeploymentPhase = this.OldServerDeploymentPhase;
		NewServerDeploymentPhase = this.NewServerDeploymentPhase;
	}
}
