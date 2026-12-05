using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000248 RID: 584
public readonly struct PhaseExpired : IServerEvent, IEquatable<PhaseExpired>
{
	// Token: 0x06001265 RID: 4709 RVA: 0x0002B5AB File Offset: 0x000297AB
	public PhaseExpired(GamePhase Phase)
	{
		this.Phase = Phase;
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06001266 RID: 4710 RVA: 0x0002B5B4 File Offset: 0x000297B4
	// (set) Token: 0x06001267 RID: 4711 RVA: 0x0002B5AB File Offset: 0x000297AB
	public GamePhase Phase { get; set; }

	// Token: 0x06001268 RID: 4712 RVA: 0x0002B5BC File Offset: 0x000297BC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PhaseExpired");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x0002B608 File Offset: 0x00029808
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Phase = ");
		builder.Append(this.Phase.ToString());
		return true;
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x0002B63D File Offset: 0x0002983D
	[CompilerGenerated]
	public static bool operator !=(PhaseExpired left, PhaseExpired right)
	{
		return !(left == right);
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x0002B649 File Offset: 0x00029849
	[CompilerGenerated]
	public static bool operator ==(PhaseExpired left, PhaseExpired right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x0002B653 File Offset: 0x00029853
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<GamePhase>.Default.GetHashCode(this.<Phase>k__BackingField);
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x0002B665 File Offset: 0x00029865
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PhaseExpired && this.Equals((PhaseExpired)obj);
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x0002B67D File Offset: 0x0002987D
	[CompilerGenerated]
	public bool Equals(PhaseExpired other)
	{
		return EqualityComparer<GamePhase>.Default.Equals(this.<Phase>k__BackingField, other.<Phase>k__BackingField);
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x0002B695 File Offset: 0x00029895
	[CompilerGenerated]
	public void Deconstruct(out GamePhase Phase)
	{
		Phase = this.Phase;
	}
}
