using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002B0 RID: 688
public readonly struct InteractionTarget : IEquatable<InteractionTarget>
{
	// Token: 0x0600163E RID: 5694 RVA: 0x000360CF File Offset: 0x000342CF
	public InteractionTarget(bool IsPointing, bool IsInReach, Interactable Interactable, string Label, HoldInteractable HoldTarget = null, float HoldProgress = 0f, bool IsCarrying = false)
	{
		this.IsPointing = IsPointing;
		this.IsInReach = IsInReach;
		this.Interactable = Interactable;
		this.Label = Label;
		this.HoldTarget = HoldTarget;
		this.HoldProgress = HoldProgress;
		this.IsCarrying = IsCarrying;
	}

	// Token: 0x1700038C RID: 908
	// (get) Token: 0x0600163F RID: 5695 RVA: 0x00036106 File Offset: 0x00034306
	// (set) Token: 0x06001640 RID: 5696 RVA: 0x0003610E File Offset: 0x0003430E
	public bool IsPointing { get; set; }

	// Token: 0x1700038D RID: 909
	// (get) Token: 0x06001641 RID: 5697 RVA: 0x00036117 File Offset: 0x00034317
	// (set) Token: 0x06001642 RID: 5698 RVA: 0x0003611F File Offset: 0x0003431F
	public bool IsInReach { get; set; }

	// Token: 0x1700038E RID: 910
	// (get) Token: 0x06001643 RID: 5699 RVA: 0x00036128 File Offset: 0x00034328
	// (set) Token: 0x06001644 RID: 5700 RVA: 0x00036130 File Offset: 0x00034330
	public Interactable Interactable { get; set; }

	// Token: 0x1700038F RID: 911
	// (get) Token: 0x06001645 RID: 5701 RVA: 0x00036139 File Offset: 0x00034339
	// (set) Token: 0x06001646 RID: 5702 RVA: 0x00036141 File Offset: 0x00034341
	public string Label { get; set; }

	// Token: 0x17000390 RID: 912
	// (get) Token: 0x06001647 RID: 5703 RVA: 0x0003614A File Offset: 0x0003434A
	// (set) Token: 0x06001648 RID: 5704 RVA: 0x00036152 File Offset: 0x00034352
	public HoldInteractable HoldTarget { get; set; }

	// Token: 0x17000391 RID: 913
	// (get) Token: 0x06001649 RID: 5705 RVA: 0x0003615B File Offset: 0x0003435B
	// (set) Token: 0x0600164A RID: 5706 RVA: 0x00036163 File Offset: 0x00034363
	public float HoldProgress { get; set; }

	// Token: 0x17000392 RID: 914
	// (get) Token: 0x0600164B RID: 5707 RVA: 0x0003616C File Offset: 0x0003436C
	// (set) Token: 0x0600164C RID: 5708 RVA: 0x00036174 File Offset: 0x00034374
	public bool IsCarrying { get; set; }

	// Token: 0x17000393 RID: 915
	// (get) Token: 0x0600164D RID: 5709 RVA: 0x0003617D File Offset: 0x0003437D
	public bool HasInteractable
	{
		get
		{
			return this.Interactable;
		}
	}

	// Token: 0x17000394 RID: 916
	// (get) Token: 0x0600164E RID: 5710 RVA: 0x0003618A File Offset: 0x0003438A
	public bool HasHoldTarget
	{
		get
		{
			return this.HoldTarget;
		}
	}

	// Token: 0x17000395 RID: 917
	// (get) Token: 0x0600164F RID: 5711 RVA: 0x00036197 File Offset: 0x00034397
	public bool HasTarget
	{
		get
		{
			return this.HasInteractable || this.HasHoldTarget;
		}
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x000361AC File Offset: 0x000343AC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("InteractionTarget");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x000361F8 File Offset: 0x000343F8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("IsPointing = ");
		builder.Append(this.IsPointing.ToString());
		builder.Append(", IsInReach = ");
		builder.Append(this.IsInReach.ToString());
		builder.Append(", Interactable = ");
		builder.Append(this.Interactable);
		builder.Append(", Label = ");
		builder.Append(this.Label);
		builder.Append(", HoldTarget = ");
		builder.Append(this.HoldTarget);
		builder.Append(", HoldProgress = ");
		builder.Append(this.HoldProgress.ToString());
		builder.Append(", IsCarrying = ");
		builder.Append(this.IsCarrying.ToString());
		builder.Append(", HasInteractable = ");
		builder.Append(this.HasInteractable.ToString());
		builder.Append(", HasHoldTarget = ");
		builder.Append(this.HasHoldTarget.ToString());
		builder.Append(", HasTarget = ");
		builder.Append(this.HasTarget.ToString());
		return true;
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x00036362 File Offset: 0x00034562
	[CompilerGenerated]
	public static bool operator !=(InteractionTarget left, InteractionTarget right)
	{
		return !(left == right);
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x0003636E File Offset: 0x0003456E
	[CompilerGenerated]
	public static bool operator ==(InteractionTarget left, InteractionTarget right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x00036378 File Offset: 0x00034578
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<bool>.Default.GetHashCode(this.<IsPointing>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsInReach>k__BackingField)) * -1521134295 + EqualityComparer<Interactable>.Default.GetHashCode(this.<Interactable>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Label>k__BackingField)) * -1521134295 + EqualityComparer<HoldInteractable>.Default.GetHashCode(this.<HoldTarget>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<HoldProgress>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsCarrying>k__BackingField);
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x0003641F File Offset: 0x0003461F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is InteractionTarget && this.Equals((InteractionTarget)obj);
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x00036438 File Offset: 0x00034638
	[CompilerGenerated]
	public bool Equals(InteractionTarget other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<IsPointing>k__BackingField, other.<IsPointing>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsInReach>k__BackingField, other.<IsInReach>k__BackingField) && EqualityComparer<Interactable>.Default.Equals(this.<Interactable>k__BackingField, other.<Interactable>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Label>k__BackingField, other.<Label>k__BackingField) && EqualityComparer<HoldInteractable>.Default.Equals(this.<HoldTarget>k__BackingField, other.<HoldTarget>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<HoldProgress>k__BackingField, other.<HoldProgress>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsCarrying>k__BackingField, other.<IsCarrying>k__BackingField);
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x000364F0 File Offset: 0x000346F0
	[CompilerGenerated]
	public void Deconstruct(out bool IsPointing, out bool IsInReach, out Interactable Interactable, out string Label, out HoldInteractable HoldTarget, out float HoldProgress, out bool IsCarrying)
	{
		IsPointing = this.IsPointing;
		IsInReach = this.IsInReach;
		Interactable = this.Interactable;
		Label = this.Label;
		HoldTarget = this.HoldTarget;
		HoldProgress = this.HoldProgress;
		IsCarrying = this.IsCarrying;
	}
}
