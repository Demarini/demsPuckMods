using System;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem.Composites
{
	// Token: 0x02000541 RID: 1345
	[DisplayStringFormat("{modifier}+{button}")]
	public class ButtonWithOneOrNoneModifier : InputBindingComposite<float>
	{
		// Token: 0x06003078 RID: 12408 RVA: 0x0007E7E1 File Offset: 0x0007C9E1
		public override float ReadValue(ref InputBindingCompositeContext context)
		{
			if (this.ModifierIsPressed(ref context) || this.modifier == 0)
			{
				return context.ReadValue<float>(this.button);
			}
			return 0f;
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x0007E808 File Offset: 0x0007CA08
		private bool ModifierIsPressed(ref InputBindingCompositeContext context)
		{
			bool flag = context.ReadValueAsButton(this.modifier);
			if (flag && !this.ignoreOrder)
			{
				double pressTime = context.GetPressTime(this.button);
				return context.GetPressTime(this.modifier) <= pressTime;
			}
			return flag;
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x0007E84E File Offset: 0x0007CA4E
		public override float EvaluateMagnitude(ref InputBindingCompositeContext context)
		{
			return this.ReadValue(ref context);
		}

		// Token: 0x04001263 RID: 4707
		[InputControl]
		public int modifier;

		// Token: 0x04001264 RID: 4708
		[InputControl]
		public int button;

		// Token: 0x04001265 RID: 4709
		public bool ignoreOrder;
	}
}
