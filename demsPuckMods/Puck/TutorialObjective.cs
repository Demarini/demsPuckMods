using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000534 RID: 1332
public abstract class TutorialObjective
{
	// Token: 0x17000740 RID: 1856
	// (get) Token: 0x06002FC3 RID: 12227 RVA: 0x0007C0A8 File Offset: 0x0007A2A8
	public string Instruction { get; }

	// Token: 0x17000741 RID: 1857
	// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x000154BD File Offset: 0x000136BD
	public virtual bool RequiresContinue
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000742 RID: 1858
	// (get) Token: 0x06002FC5 RID: 12229 RVA: 0x0007C0B0 File Offset: 0x0007A2B0
	// (set) Token: 0x06002FC6 RID: 12230 RVA: 0x0007C0B8 File Offset: 0x0007A2B8
	public bool HasProgressBar { get; set; } = true;

	// Token: 0x17000743 RID: 1859
	// (get) Token: 0x06002FC7 RID: 12231 RVA: 0x0007C0C1 File Offset: 0x0007A2C1
	// (set) Token: 0x06002FC8 RID: 12232 RVA: 0x0007C0C9 File Offset: 0x0007A2C9
	public IReadOnlyList<string> Details { get; set; } = Array.Empty<string>();

	// Token: 0x17000744 RID: 1860
	// (get) Token: 0x06002FC9 RID: 12233 RVA: 0x0007C0D2 File Offset: 0x0007A2D2
	// (set) Token: 0x06002FCA RID: 12234 RVA: 0x0007C0DA File Offset: 0x0007A2DA
	public IReadOnlyList<string> Tips { get; set; } = Array.Empty<string>();

	// Token: 0x17000745 RID: 1861
	// (get) Token: 0x06002FCB RID: 12235 RVA: 0x0007C0E3 File Offset: 0x0007A2E3
	// (set) Token: 0x06002FCC RID: 12236 RVA: 0x0007C0EB File Offset: 0x0007A2EB
	public IReadOnlyList<string> Clips { get; set; } = Array.Empty<string>();

	// Token: 0x17000746 RID: 1862
	// (get) Token: 0x06002FCD RID: 12237 RVA: 0x0007C0F4 File Offset: 0x0007A2F4
	public bool IsPreview
	{
		get
		{
			return this.Clips.Count > 0;
		}
	}

	// Token: 0x17000747 RID: 1863
	// (get) Token: 0x06002FCE RID: 12238 RVA: 0x000154BD File Offset: 0x000136BD
	public virtual int GoalCount
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000748 RID: 1864
	// (get) Token: 0x06002FCF RID: 12239 RVA: 0x000154BD File Offset: 0x000136BD
	public virtual bool ResetsPuck
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000749 RID: 1865
	// (get) Token: 0x06002FD0 RID: 12240 RVA: 0x000154BD File Offset: 0x000136BD
	public virtual bool SoundsGoalHorn
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700074A RID: 1866
	// (get) Token: 0x06002FD1 RID: 12241 RVA: 0x000154BD File Offset: 0x000136BD
	public virtual bool HasPath
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700074B RID: 1867
	// (get) Token: 0x06002FD2 RID: 12242 RVA: 0x0007C104 File Offset: 0x0007A304
	public virtual IReadOnlyList<string> Choices
	{
		get
		{
			return Array.Empty<string>();
		}
	}

	// Token: 0x1700074C RID: 1868
	// (get) Token: 0x06002FD3 RID: 12243 RVA: 0x0007C10B File Offset: 0x0007A30B
	public virtual int ChosenChoice
	{
		get
		{
			return -1;
		}
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x0007C10E File Offset: 0x0007A30E
	protected TutorialObjective(string instruction)
	{
		this.Instruction = instruction;
	}

	// Token: 0x06002FD5 RID: 12245
	public abstract TutorialObjectiveTracker CreateTracker();

	// Token: 0x06002FD6 RID: 12246 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
	}

	// Token: 0x06002FD7 RID: 12247 RVA: 0x0007C145 File Offset: 0x0007A345
	public virtual IReadOnlyList<PropPlacement> GetProps(PlayerPosition start)
	{
		return Array.Empty<PropPlacement>();
	}

	// Token: 0x06002FD8 RID: 12248 RVA: 0x0007C14C File Offset: 0x0007A34C
	public virtual bool TryGetSpawn(PlayerPosition start, out Vector3 position, out Quaternion rotation)
	{
		position = default(Vector3);
		rotation = default(Quaternion);
		return false;
	}

	// Token: 0x06002FD9 RID: 12249 RVA: 0x0007C15D File Offset: 0x0007A35D
	public virtual IReadOnlyList<UIHighlight> GetHighlights(TutorialProgress progress)
	{
		return Array.Empty<UIHighlight>();
	}

	// Token: 0x06002FDA RID: 12250 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void GetStickGhosts(TutorialProgress progress, List<Vector2> aimAngles)
	{
	}

	// Token: 0x06002FDB RID: 12251 RVA: 0x0007C164 File Offset: 0x0007A364
	public virtual bool TryGetSlider(out float lowValue, out float highValue, out float value)
	{
		lowValue = 0f;
		highValue = 0f;
		value = 0f;
		return false;
	}

	// Token: 0x06002FDC RID: 12252 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void HandleAdjust(int direction)
	{
	}
}
