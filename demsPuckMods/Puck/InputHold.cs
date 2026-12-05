using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x0200029D RID: 669
public class InputHold
{
	// Token: 0x17000371 RID: 881
	// (get) Token: 0x0600158D RID: 5517 RVA: 0x000336AD File Offset: 0x000318AD
	public float HeldSeconds
	{
		get
		{
			return this.heldSeconds.GetValueOrDefault();
		}
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x0600158E RID: 5518 RVA: 0x000336BA File Offset: 0x000318BA
	public float Progress
	{
		get
		{
			return Mathf.InverseLerp(this.fillDelaySeconds, this.seconds, this.HeldSeconds);
		}
	}

	// Token: 0x17000373 RID: 883
	// (get) Token: 0x0600158F RID: 5519 RVA: 0x000336D3 File Offset: 0x000318D3
	public bool IsHolding
	{
		get
		{
			return this.heldSeconds != null;
		}
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x000336E0 File Offset: 0x000318E0
	public InputHold(float seconds, float fillDelaySeconds = 0f)
	{
		this.seconds = seconds;
		this.fillDelaySeconds = fillDelaySeconds;
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x000336F8 File Offset: 0x000318F8
	public bool Update(InputAction action, bool canHold, bool canStart = true)
	{
		if (!canHold)
		{
			this.heldSeconds = null;
		}
		else if (action.WasPressedThisFrame())
		{
			this.heldSeconds = (canStart ? new float?(0f) : null);
		}
		else if (this.heldSeconds != null && action.IsPressed())
		{
			this.heldSeconds += Time.unscaledDeltaTime;
		}
		else
		{
			this.heldSeconds = null;
		}
		if (this.heldSeconds == null || this.heldSeconds.Value < this.seconds)
		{
			return false;
		}
		this.heldSeconds = null;
		return true;
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x000337C8 File Offset: 0x000319C8
	public void Reset()
	{
		this.heldSeconds = null;
	}

	// Token: 0x040007CC RID: 1996
	private readonly float seconds;

	// Token: 0x040007CD RID: 1997
	private readonly float fillDelaySeconds;

	// Token: 0x040007CE RID: 1998
	private float? heldSeconds;
}
