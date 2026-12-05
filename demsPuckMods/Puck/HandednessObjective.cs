using System;
using System.Collections.Generic;

// Token: 0x02000504 RID: 1284
public class HandednessObjective : SettingsObjective
{
	// Token: 0x06002EB5 RID: 11957 RVA: 0x00079BA8 File Offset: 0x00077DA8
	public HandednessObjective(string instruction, params UIHighlight[] highlights) : base(instruction, highlights)
	{
	}

	// Token: 0x17000714 RID: 1812
	// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x00079BB2 File Offset: 0x00077DB2
	public override IReadOnlyList<string> Choices
	{
		get
		{
			return HandednessObjective.Sides;
		}
	}

	// Token: 0x17000715 RID: 1813
	// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x00079BB9 File Offset: 0x00077DB9
	public override int ChosenChoice
	{
		get
		{
			return (SettingsManager.Handedness != PlayerHandedness.Left) ? 1 : 0;
		}
	}

	// Token: 0x06002EB8 RID: 11960 RVA: 0x00079BC6 File Offset: 0x00077DC6
	public override void HandleAdjust(int direction)
	{
		base.HandleAdjust(direction);
		EventManager.Trigger<SettingsHandednessChangeRequested>(new SettingsHandednessChangeRequested((direction < 0) ? PlayerHandedness.Left : PlayerHandedness.Right));
	}

	// Token: 0x040011CE RID: 4558
	private static readonly string[] Sides = new string[]
	{
		PlayerUtils.GetNameFromHandedness(PlayerHandedness.Left),
		PlayerUtils.GetNameFromHandedness(PlayerHandedness.Right)
	};
}
