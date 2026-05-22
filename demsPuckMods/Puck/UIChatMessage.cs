using System;
using DG.Tweening;
using UnityEngine.UIElements;

// Token: 0x02000181 RID: 385
public class UIChatMessage
{
	// Token: 0x17000111 RID: 273
	// (get) Token: 0x06000B31 RID: 2865 RVA: 0x00035A13 File Offset: 0x00033C13
	private double expiryTimestamp
	{
		get
		{
			return this.ChatMessage.Timestamp + (double)(this.ExpiryTime * 1000f);
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00035A2E File Offset: 0x00033C2E
	private float expiresInTime
	{
		get
		{
			return (float)(this.expiryTimestamp - Utils.GetTimestamp()) / 1000f;
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00035A43 File Offset: 0x00033C43
	private bool isExpired
	{
		get
		{
			return Utils.GetTimestamp() > this.expiryTimestamp;
		}
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x00035A54 File Offset: 0x00033C54
	public UIChatMessage(ChatMessage chatMessage, VisualElement visualElement, float expiryTime = 5f)
	{
		this.ChatMessage = chatMessage;
		this.VisualElement = visualElement;
		this.ExpiryTime = expiryTime;
		this.label = this.VisualElement.Query(null, null);
		this.Focus();
		this.StartExpiryTween();
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x00035AA0 File Offset: 0x00033CA0
	public void Focus()
	{
		Tween tween = this.blurTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.label.EnableInClassList("blurred", false);
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x00035AC5 File Offset: 0x00033CC5
	public void Blur()
	{
		if (!this.isExpired)
		{
			this.StartExpiryTween();
			return;
		}
		Tween tween = this.blurTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.label.EnableInClassList("blurred", true);
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x00035AF9 File Offset: 0x00033CF9
	public void Dispose()
	{
		Tween tween = this.blurTween;
		if (tween == null)
		{
			return;
		}
		tween.Kill(false);
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x00035B0C File Offset: 0x00033D0C
	private void StartExpiryTween()
	{
		Tween tween = this.blurTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.blurTween = DOVirtual.DelayedCall(this.expiresInTime, delegate
		{
			this.Blur();
		}, true);
	}

	// Token: 0x040006C2 RID: 1730
	public ChatMessage ChatMessage;

	// Token: 0x040006C3 RID: 1731
	public VisualElement VisualElement;

	// Token: 0x040006C4 RID: 1732
	public float ExpiryTime;

	// Token: 0x040006C5 RID: 1733
	private Label label;

	// Token: 0x040006C6 RID: 1734
	private Tween blurTween;
}
