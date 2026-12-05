using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x020002B4 RID: 692
public class ToggleInteractable : Interactable
{
	// Token: 0x06001674 RID: 5748 RVA: 0x00036B74 File Offset: 0x00034D74
	protected override void Awake()
	{
		base.Awake();
		if (!this.pressable)
		{
			return;
		}
		this.releasedPosition = this.pressable.localPosition;
		this.pressedPosition = this.releasedPosition + this.pressable.parent.InverseTransformVector(-base.transform.forward * this.pressDepth);
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x00036BE4 File Offset: 0x00034DE4
	public void SetOn(bool isOn)
	{
		if (this.indicator)
		{
			this.indicator.sharedMaterial = (isOn ? this.onMaterial : this.offMaterial);
		}
		if (this.pressable)
		{
			Tween tween = this.pressMovement;
			if (tween != null)
			{
				tween.Kill(false);
			}
			this.pressMovement = (isOn ? this.pressable.DOLocalMove(this.pressedPosition, this.pressSeconds, false).SetEase(this.pressEase) : this.pressable.DOLocalMove(this.releasedPosition, this.releaseSeconds, false).SetEase(this.releaseEase));
			this.pressMovement.SetLink(base.gameObject);
		}
		base.SetLabel(isOn ? this.labelWhenOn : this.labelWhenOff);
	}

	// Token: 0x04000856 RID: 2134
	[Header("Toggle")]
	[SerializeField]
	private Renderer indicator;

	// Token: 0x04000857 RID: 2135
	[SerializeField]
	private Material onMaterial;

	// Token: 0x04000858 RID: 2136
	[SerializeField]
	private Material offMaterial;

	// Token: 0x04000859 RID: 2137
	[SerializeField]
	private Transform pressable;

	// Token: 0x0400085A RID: 2138
	[SerializeField]
	private float pressDepth = 0.008f;

	// Token: 0x0400085B RID: 2139
	[SerializeField]
	private float pressSeconds = 0.08f;

	// Token: 0x0400085C RID: 2140
	[SerializeField]
	private Ease pressEase = Ease.OutQuad;

	// Token: 0x0400085D RID: 2141
	[SerializeField]
	private float releaseSeconds = 0.12f;

	// Token: 0x0400085E RID: 2142
	[SerializeField]
	private Ease releaseEase = Ease.OutBack;

	// Token: 0x0400085F RID: 2143
	[SerializeField]
	private string labelWhenOn = "OFF";

	// Token: 0x04000860 RID: 2144
	[SerializeField]
	private string labelWhenOff = "ON";

	// Token: 0x04000861 RID: 2145
	private Vector3 releasedPosition;

	// Token: 0x04000862 RID: 2146
	private Vector3 pressedPosition;

	// Token: 0x04000863 RID: 2147
	private Tween pressMovement;
}
