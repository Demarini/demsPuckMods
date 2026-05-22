using System;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem.Composites
{
	// Token: 0x0200025A RID: 602
	[DisplayStringFormat("{modifier}+{button}")]
	public class ButtonWithOneOrNoneModifier : InputBindingComposite<float>
	{
		// Token: 0x0600110D RID: 4365 RVA: 0x00049D89 File Offset: 0x00047F89
		public override float ReadValue(ref InputBindingCompositeContext context)
		{
			if (this.ModifierIsPressed(ref context) || this.modifier == 0)
			{
				return context.ReadValue<float>(this.button);
			}
			return 0f;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x00049DB0 File Offset: 0x00047FB0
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

		// Token: 0x0600110F RID: 4367 RVA: 0x00049DF6 File Offset: 0x00047FF6
		public override float EvaluateMagnitude(ref InputBindingCompositeContext context)
		{
			return this.ReadValue(ref context);
		}

		// Token: 0x04000A1E RID: 2590
		[InputControl]
		public int modifier;

		// Token: 0x04000A1F RID: 2591
		[InputControl]
		public int button;

		// Token: 0x04000A20 RID: 2592
		public bool ignoreOrder;
	}
}
