using System;
using UnityEngine.InputSystem;

// Token: 0x020002A7 RID: 679
public class ToggleInteraction : IInputInteraction
{
	// Token: 0x060015FC RID: 5628 RVA: 0x000357B4 File Offset: 0x000339B4
	public void Process(ref InputInteractionContext context)
	{
		if (!context.action.IsPressed())
		{
			return;
		}
		InputActionPhase phase = context.phase;
		if (phase != InputActionPhase.Waiting)
		{
			if (phase != InputActionPhase.Started)
			{
				return;
			}
			if (this.isToggled)
			{
				this.isToggled = false;
				context.Canceled();
			}
		}
		else if (!this.isToggled)
		{
			this.isToggled = true;
			context.Started();
			return;
		}
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x0003580A File Offset: 0x00033A0A
	public void Reset()
	{
		this.isToggled = false;
	}

	// Token: 0x04000820 RID: 2080
	private bool isToggled;
}
