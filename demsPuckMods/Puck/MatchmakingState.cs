using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200017E RID: 382
public readonly struct MatchmakingState : IEquatable<MatchmakingState>
{
	// Token: 0x06000B41 RID: 2881 RVA: 0x0001742B File Offset: 0x0001562B
	public MatchmakingState(MatchmakingPhase Phase, MatchmakingStartBlock StartBlock = MatchmakingStartBlock.None, string QueueStatus = null, int Seconds = 0, bool IsReconnect = false)
	{
		this.Phase = Phase;
		this.StartBlock = StartBlock;
		this.QueueStatus = QueueStatus;
		this.Seconds = Seconds;
		this.IsReconnect = IsReconnect;
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00017452 File Offset: 0x00015652
	// (set) Token: 0x06000B43 RID: 2883 RVA: 0x0001745A File Offset: 0x0001565A
	public MatchmakingPhase Phase { get; set; }

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00017463 File Offset: 0x00015663
	// (set) Token: 0x06000B45 RID: 2885 RVA: 0x0001746B File Offset: 0x0001566B
	public MatchmakingStartBlock StartBlock { get; set; }

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00017474 File Offset: 0x00015674
	// (set) Token: 0x06000B47 RID: 2887 RVA: 0x0001747C File Offset: 0x0001567C
	public string QueueStatus { get; set; }

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00017485 File Offset: 0x00015685
	// (set) Token: 0x06000B49 RID: 2889 RVA: 0x0001748D File Offset: 0x0001568D
	public int Seconds { get; set; }

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00017496 File Offset: 0x00015696
	// (set) Token: 0x06000B4B RID: 2891 RVA: 0x0001749E File Offset: 0x0001569E
	public bool IsReconnect { get; set; }

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000B4C RID: 2892 RVA: 0x000174A7 File Offset: 0x000156A7
	public bool CanStart
	{
		get
		{
			return this.Phase == MatchmakingPhase.Idle && this.StartBlock == MatchmakingStartBlock.None;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000B4D RID: 2893 RVA: 0x000174BC File Offset: 0x000156BC
	public bool IsJoinWindowClosing
	{
		get
		{
			return this.Phase == MatchmakingPhase.AwaitingJoin && this.Seconds <= 10;
		}
	}

	// Token: 0x06000B4E RID: 2894 RVA: 0x000174D8 File Offset: 0x000156D8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchmakingState");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000B4F RID: 2895 RVA: 0x00017524 File Offset: 0x00015724
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Phase = ");
		builder.Append(this.Phase.ToString());
		builder.Append(", StartBlock = ");
		builder.Append(this.StartBlock.ToString());
		builder.Append(", QueueStatus = ");
		builder.Append(this.QueueStatus);
		builder.Append(", Seconds = ");
		builder.Append(this.Seconds.ToString());
		builder.Append(", IsReconnect = ");
		builder.Append(this.IsReconnect.ToString());
		builder.Append(", CanStart = ");
		builder.Append(this.CanStart.ToString());
		builder.Append(", IsJoinWindowClosing = ");
		builder.Append(this.IsJoinWindowClosing.ToString());
		return true;
	}

	// Token: 0x06000B50 RID: 2896 RVA: 0x00017635 File Offset: 0x00015835
	[CompilerGenerated]
	public static bool operator !=(MatchmakingState left, MatchmakingState right)
	{
		return !(left == right);
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x00017641 File Offset: 0x00015841
	[CompilerGenerated]
	public static bool operator ==(MatchmakingState left, MatchmakingState right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000B52 RID: 2898 RVA: 0x0001764C File Offset: 0x0001584C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<MatchmakingPhase>.Default.GetHashCode(this.<Phase>k__BackingField) * -1521134295 + EqualityComparer<MatchmakingStartBlock>.Default.GetHashCode(this.<StartBlock>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<QueueStatus>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Seconds>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsReconnect>k__BackingField);
	}

	// Token: 0x06000B53 RID: 2899 RVA: 0x000176C5 File Offset: 0x000158C5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchmakingState && this.Equals((MatchmakingState)obj);
	}

	// Token: 0x06000B54 RID: 2900 RVA: 0x000176E0 File Offset: 0x000158E0
	[CompilerGenerated]
	public bool Equals(MatchmakingState other)
	{
		return EqualityComparer<MatchmakingPhase>.Default.Equals(this.<Phase>k__BackingField, other.<Phase>k__BackingField) && EqualityComparer<MatchmakingStartBlock>.Default.Equals(this.<StartBlock>k__BackingField, other.<StartBlock>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<QueueStatus>k__BackingField, other.<QueueStatus>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Seconds>k__BackingField, other.<Seconds>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsReconnect>k__BackingField, other.<IsReconnect>k__BackingField);
	}

	// Token: 0x06000B55 RID: 2901 RVA: 0x00017765 File Offset: 0x00015965
	[CompilerGenerated]
	public void Deconstruct(out MatchmakingPhase Phase, out MatchmakingStartBlock StartBlock, out string QueueStatus, out int Seconds, out bool IsReconnect)
	{
		Phase = this.Phase;
		StartBlock = this.StartBlock;
		QueueStatus = this.QueueStatus;
		Seconds = this.Seconds;
		IsReconnect = this.IsReconnect;
	}
}
