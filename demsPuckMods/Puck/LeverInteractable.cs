using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x020002B2 RID: 690
public class LeverInteractable : Interactable
{
	// Token: 0x17000396 RID: 918
	// (get) Token: 0x0600165D RID: 5725 RVA: 0x00036770 File Offset: 0x00034970
	public Transform Lever
	{
		get
		{
			return this.lever;
		}
	}

	// Token: 0x17000397 RID: 919
	// (get) Token: 0x0600165E RID: 5726 RVA: 0x00036778 File Offset: 0x00034978
	public LeverMode Mode
	{
		get
		{
			return this.mode;
		}
	}

	// Token: 0x17000398 RID: 920
	// (get) Token: 0x0600165F RID: 5727 RVA: 0x00036780 File Offset: 0x00034980
	// (set) Token: 0x06001660 RID: 5728 RVA: 0x00036788 File Offset: 0x00034988
	public bool IsDown { get; private set; }

	// Token: 0x06001661 RID: 5729 RVA: 0x00036791 File Offset: 0x00034991
	protected override void Awake()
	{
		base.Awake();
		this.upRotation = this.lever.localRotation;
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x000367AA File Offset: 0x000349AA
	public void Pull()
	{
		if (this.mode == LeverMode.Toggle)
		{
			this.SetDown(!this.IsDown);
			return;
		}
		this.Move(DOTween.Sequence().Append(this.MoveDown()).Append(this.MoveUp()));
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x000367E6 File Offset: 0x000349E6
	public void SetDown(bool isDown)
	{
		if (this.IsDown == isDown)
		{
			return;
		}
		this.IsDown = isDown;
		this.Move(DOTween.Sequence().Append(isDown ? this.MoveDown() : this.MoveUp()));
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x0003681A File Offset: 0x00034A1A
	private Tween MoveDown()
	{
		return this.lever.DOLocalRotateQuaternion(this.upRotation * Quaternion.Euler(this.pullAngle, 0f, 0f), this.pullSeconds).SetEase(this.pullEase);
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x00036858 File Offset: 0x00034A58
	private Tween MoveUp()
	{
		return this.lever.DOLocalRotateQuaternion(this.upRotation, this.returnSeconds).SetEase(this.returnEase);
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x0003687C File Offset: 0x00034A7C
	private void Move(Sequence next)
	{
		Sequence sequence = this.movement;
		if (sequence != null)
		{
			sequence.Kill(false);
		}
		this.movement = next.SetLink(base.gameObject);
	}

	// Token: 0x04000849 RID: 2121
	[Header("Lever")]
	[SerializeField]
	private Transform lever;

	// Token: 0x0400084A RID: 2122
	[SerializeField]
	private LeverMode mode;

	// Token: 0x0400084B RID: 2123
	[SerializeField]
	private float pullAngle = 30f;

	// Token: 0x0400084C RID: 2124
	[SerializeField]
	private float pullSeconds = 0.2f;

	// Token: 0x0400084D RID: 2125
	[SerializeField]
	private Ease pullEase = Ease.InBack;

	// Token: 0x0400084E RID: 2126
	[SerializeField]
	private float returnSeconds = 0.3f;

	// Token: 0x0400084F RID: 2127
	[SerializeField]
	private Ease returnEase = Ease.OutBounce;

	// Token: 0x04000850 RID: 2128
	private Quaternion upRotation;

	// Token: 0x04000851 RID: 2129
	private Sequence movement;
}
