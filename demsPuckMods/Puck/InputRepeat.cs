using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x020002A0 RID: 672
public class InputRepeat
{
	// Token: 0x060015AE RID: 5550 RVA: 0x00034821 File Offset: 0x00032A21
	public InputRepeat(float delaySeconds, float intervalSeconds)
	{
		this.delaySeconds = delaySeconds;
		this.intervalSeconds = intervalSeconds;
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x00034838 File Offset: 0x00032A38
	public int Update(InputAction negative, InputAction positive, bool canRepeat)
	{
		int num = ((positive.IsPressed() > false) - (negative.IsPressed() > false)) ? 1 : 0;
		if (!canRepeat || num == 0)
		{
			this.remainingSeconds = null;
			return 0;
		}
		if (negative.WasPressedThisFrame() || positive.WasPressedThisFrame())
		{
			this.remainingSeconds = new float?(this.delaySeconds);
			return num;
		}
		if (this.remainingSeconds == null)
		{
			return 0;
		}
		this.remainingSeconds -= Time.unscaledDeltaTime;
		if (this.remainingSeconds.Value > 0f)
		{
			return 0;
		}
		this.remainingSeconds += this.intervalSeconds;
		return num;
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x0003491F File Offset: 0x00032B1F
	public void Reset()
	{
		this.remainingSeconds = null;
	}

	// Token: 0x04000805 RID: 2053
	private readonly float delaySeconds;

	// Token: 0x04000806 RID: 2054
	private readonly float intervalSeconds;

	// Token: 0x04000807 RID: 2055
	private float? remainingSeconds;
}
