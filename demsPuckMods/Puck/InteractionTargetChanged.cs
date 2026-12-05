using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002AF RID: 687
public readonly struct InteractionTargetChanged : IEquatable<InteractionTargetChanged>
{
	// Token: 0x06001631 RID: 5681 RVA: 0x00035F4F File Offset: 0x0003414F
	public InteractionTargetChanged(InteractionTarget OldInteractionTarget, InteractionTarget NewInteractionTarget)
	{
		this.OldInteractionTarget = OldInteractionTarget;
		this.NewInteractionTarget = NewInteractionTarget;
	}

	// Token: 0x1700038A RID: 906
	// (get) Token: 0x06001632 RID: 5682 RVA: 0x00035F5F File Offset: 0x0003415F
	// (set) Token: 0x06001633 RID: 5683 RVA: 0x00035F67 File Offset: 0x00034167
	public InteractionTarget OldInteractionTarget { get; set; }

	// Token: 0x1700038B RID: 907
	// (get) Token: 0x06001634 RID: 5684 RVA: 0x00035F70 File Offset: 0x00034170
	// (set) Token: 0x06001635 RID: 5685 RVA: 0x00035F78 File Offset: 0x00034178
	public InteractionTarget NewInteractionTarget { get; set; }

	// Token: 0x06001636 RID: 5686 RVA: 0x00035F84 File Offset: 0x00034184
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("InteractionTargetChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x00035FD0 File Offset: 0x000341D0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldInteractionTarget = ");
		builder.Append(this.OldInteractionTarget.ToString());
		builder.Append(", NewInteractionTarget = ");
		builder.Append(this.NewInteractionTarget.ToString());
		return true;
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x0003602C File Offset: 0x0003422C
	[CompilerGenerated]
	public static bool operator !=(InteractionTargetChanged left, InteractionTargetChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x00036038 File Offset: 0x00034238
	[CompilerGenerated]
	public static bool operator ==(InteractionTargetChanged left, InteractionTargetChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x00036042 File Offset: 0x00034242
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<InteractionTarget>.Default.GetHashCode(this.<OldInteractionTarget>k__BackingField) * -1521134295 + EqualityComparer<InteractionTarget>.Default.GetHashCode(this.<NewInteractionTarget>k__BackingField);
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x0003606B File Offset: 0x0003426B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is InteractionTargetChanged && this.Equals((InteractionTargetChanged)obj);
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x00036083 File Offset: 0x00034283
	[CompilerGenerated]
	public bool Equals(InteractionTargetChanged other)
	{
		return EqualityComparer<InteractionTarget>.Default.Equals(this.<OldInteractionTarget>k__BackingField, other.<OldInteractionTarget>k__BackingField) && EqualityComparer<InteractionTarget>.Default.Equals(this.<NewInteractionTarget>k__BackingField, other.<NewInteractionTarget>k__BackingField);
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x000360B5 File Offset: 0x000342B5
	[CompilerGenerated]
	public void Deconstruct(out InteractionTarget OldInteractionTarget, out InteractionTarget NewInteractionTarget)
	{
		OldInteractionTarget = this.OldInteractionTarget;
		NewInteractionTarget = this.NewInteractionTarget;
	}
}
