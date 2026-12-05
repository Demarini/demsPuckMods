using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000350 RID: 848
public readonly struct PlayerBodyIsSlidingChanged : IEveryoneEvent, IEquatable<PlayerBodyIsSlidingChanged>
{
	// Token: 0x06001D03 RID: 7427 RVA: 0x0004A553 File Offset: 0x00048753
	public PlayerBodyIsSlidingChanged(PlayerBody PlayerBody, bool OldIsSliding, bool NewIsSliding)
	{
		this.PlayerBody = PlayerBody;
		this.OldIsSliding = OldIsSliding;
		this.NewIsSliding = NewIsSliding;
	}

	// Token: 0x170004AD RID: 1197
	// (get) Token: 0x06001D04 RID: 7428 RVA: 0x0004A56A File Offset: 0x0004876A
	// (set) Token: 0x06001D05 RID: 7429 RVA: 0x0004A572 File Offset: 0x00048772
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x170004AE RID: 1198
	// (get) Token: 0x06001D06 RID: 7430 RVA: 0x0004A57B File Offset: 0x0004877B
	// (set) Token: 0x06001D07 RID: 7431 RVA: 0x0004A583 File Offset: 0x00048783
	public bool OldIsSliding { get; set; }

	// Token: 0x170004AF RID: 1199
	// (get) Token: 0x06001D08 RID: 7432 RVA: 0x0004A58C File Offset: 0x0004878C
	// (set) Token: 0x06001D09 RID: 7433 RVA: 0x0004A594 File Offset: 0x00048794
	public bool NewIsSliding { get; set; }

	// Token: 0x06001D0A RID: 7434 RVA: 0x0004A5A0 File Offset: 0x000487A0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyIsSlidingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D0B RID: 7435 RVA: 0x0004A5EC File Offset: 0x000487EC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", OldIsSliding = ");
		builder.Append(this.OldIsSliding.ToString());
		builder.Append(", NewIsSliding = ");
		builder.Append(this.NewIsSliding.ToString());
		return true;
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x0004A661 File Offset: 0x00048861
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyIsSlidingChanged left, PlayerBodyIsSlidingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D0D RID: 7437 RVA: 0x0004A66D File Offset: 0x0004886D
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyIsSlidingChanged left, PlayerBodyIsSlidingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D0E RID: 7438 RVA: 0x0004A677 File Offset: 0x00048877
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsSliding>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsSliding>k__BackingField);
	}

	// Token: 0x06001D0F RID: 7439 RVA: 0x0004A6B7 File Offset: 0x000488B7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyIsSlidingChanged && this.Equals((PlayerBodyIsSlidingChanged)obj);
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x0004A6D0 File Offset: 0x000488D0
	[CompilerGenerated]
	public bool Equals(PlayerBodyIsSlidingChanged other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsSliding>k__BackingField, other.<OldIsSliding>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsSliding>k__BackingField, other.<NewIsSliding>k__BackingField);
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x0004A725 File Offset: 0x00048925
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out bool OldIsSliding, out bool NewIsSliding)
	{
		PlayerBody = this.PlayerBody;
		OldIsSliding = this.OldIsSliding;
		NewIsSliding = this.NewIsSliding;
	}
}
