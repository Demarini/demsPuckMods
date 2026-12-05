using System;
using UnityEngine.InputSystem;

// Token: 0x02000281 RID: 641
public class DoublePressInteraction : IInputInteraction
{
	// Token: 0x060014C1 RID: 5313 RVA: 0x00031D1C File Offset: 0x0002FF1C
	public void Process(ref InputInteractionContext context)
	{
		if (context.timerHasExpired)
		{
			context.Canceled();
			return;
		}
		InputActionPhase phase = context.phase;
		if (phase != InputActionPhase.Waiting)
		{
			if (phase != InputActionPhase.Started)
			{
				return;
			}
			if (this.released)
			{
				if (context.ReadValue<float>() > this.pressThreshold)
				{
					context.Performed();
					return;
				}
			}
			else if (context.ReadValue<float>() < this.releaseThreshold)
			{
				this.released = true;
			}
		}
		else if (context.ReadValue<float>() > this.pressThreshold)
		{
			context.Started();
			context.SetTimeout(this.maxTapDuration);
			return;
		}
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x00031D9B File Offset: 0x0002FF9B
	public void Reset()
	{
		this.released = false;
	}

	// Token: 0x04000775 RID: 1909
	public float maxTapDuration = 0.2f;

	// Token: 0x04000776 RID: 1910
	public float pressThreshold = 0.5f;

	// Token: 0x04000777 RID: 1911
	public float releaseThreshold = 0.5f;

	// Token: 0x04000778 RID: 1912
	private bool released;
}
