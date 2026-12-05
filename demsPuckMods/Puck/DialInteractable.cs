using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x020002A8 RID: 680
public class DialInteractable : Interactable
{
	// Token: 0x060015FF RID: 5631 RVA: 0x00035813 File Offset: 0x00033A13
	protected override void Awake()
	{
		base.Awake();
		this.restRotation = this.knob.localRotation;
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x0003582C File Offset: 0x00033A2C
	public void Show(DialNotches notches, int notch)
	{
		this.Turn(notch, notches.Count);
		base.SetLabel(notches.GetLabel(notch));
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x00035848 File Offset: 0x00033A48
	private void Turn(int notch, int notchCount)
	{
		float t = (notchCount > 1) ? ((float)notch / (float)(notchCount - 1)) : 0f;
		float endValue = Mathf.Lerp(this.sweepAngle / 2f, -this.sweepAngle / 2f, t);
		Tween tween = this.turnMovement;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.turnMovement = DOTween.To(() => this.angle, new DOSetter<float>(this.SetAngle), endValue, this.turnSeconds).SetEase(this.turnEase).SetLink(base.gameObject);
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x000358DA File Offset: 0x00033ADA
	private void SetAngle(float newAngle)
	{
		this.angle = newAngle;
		this.knob.localRotation = this.restRotation * Quaternion.Euler(0f, 0f, this.angle);
	}

	// Token: 0x04000821 RID: 2081
	[Header("Dial")]
	[SerializeField]
	private Transform knob;

	// Token: 0x04000822 RID: 2082
	[SerializeField]
	private float sweepAngle = 270f;

	// Token: 0x04000823 RID: 2083
	[SerializeField]
	private float turnSeconds = 0.15f;

	// Token: 0x04000824 RID: 2084
	[SerializeField]
	private Ease turnEase = Ease.OutBack;

	// Token: 0x04000825 RID: 2085
	private Quaternion restRotation;

	// Token: 0x04000826 RID: 2086
	private float angle;

	// Token: 0x04000827 RID: 2087
	private Tween turnMovement;
}
