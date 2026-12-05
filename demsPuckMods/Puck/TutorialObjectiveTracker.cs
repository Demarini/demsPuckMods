using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000535 RID: 1333
public abstract class TutorialObjectiveTracker
{
	// Token: 0x1700074D RID: 1869
	// (get) Token: 0x06002FDD RID: 12253 RVA: 0x0007C17C File Offset: 0x0007A37C
	// (set) Token: 0x06002FDE RID: 12254 RVA: 0x0007C184 File Offset: 0x0007A384
	public float Progress { get; private set; }

	// Token: 0x1700074E RID: 1870
	// (get) Token: 0x06002FDF RID: 12255 RVA: 0x0007C18D File Offset: 0x0007A38D
	// (set) Token: 0x06002FE0 RID: 12256 RVA: 0x0007C195 File Offset: 0x0007A395
	public byte Stage { get; protected set; }

	// Token: 0x1700074F RID: 1871
	// (get) Token: 0x06002FE1 RID: 12257 RVA: 0x0007C19E File Offset: 0x0007A39E
	public bool IsComplete
	{
		get
		{
			return this.Progress >= 1f;
		}
	}

	// Token: 0x17000750 RID: 1872
	// (get) Token: 0x06002FE2 RID: 12258 RVA: 0x0007C1B0 File Offset: 0x0007A3B0
	// (set) Token: 0x06002FE3 RID: 12259 RVA: 0x0007C1B8 File Offset: 0x0007A3B8
	private protected TutorialLessonContext Context { protected get; private set; }

	// Token: 0x17000751 RID: 1873
	// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x0007C1C1 File Offset: 0x0007A3C1
	// (set) Token: 0x06002FE5 RID: 12261 RVA: 0x0007C1C9 File Offset: 0x0007A3C9
	private protected Player Player { protected get; private set; }

	// Token: 0x17000752 RID: 1874
	// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x0007C1D2 File Offset: 0x0007A3D2
	// (set) Token: 0x06002FE7 RID: 12263 RVA: 0x0007C1DA File Offset: 0x0007A3DA
	private protected TutorialObjective Objective { protected get; private set; }

	// Token: 0x17000753 RID: 1875
	// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x0007C1E4 File Offset: 0x0007A3E4
	protected IReadOnlyList<MarkerArea> Zones
	{
		get
		{
			if (this.zones.Count == 0 && this.Player.PlayerPosition != null)
			{
				this.Objective.GetZones(this.Player.PlayerPosition, default(TutorialProgress), this.zones);
			}
			return this.zones;
		}
	}

	// Token: 0x06002FE9 RID: 12265 RVA: 0x0007C23C File Offset: 0x0007A43C
	public virtual void Begin(TutorialLessonContext context, Player player, TutorialObjective objective)
	{
		this.Context = context;
		this.Player = player;
		this.Objective = objective;
	}

	// Token: 0x06002FEA RID: 12266 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void Tick(float deltaTime)
	{
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void HandleUIScreenReceived(UIScreen screen)
	{
	}

	// Token: 0x06002FEC RID: 12268 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void HandlePuckTouched(Puck puck, Player toucher)
	{
	}

	// Token: 0x06002FED RID: 12269 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void HandlePuckEnterGoal(Puck puck)
	{
	}

	// Token: 0x06002FEE RID: 12270 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
	}

	// Token: 0x06002FEF RID: 12271 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void HandlePuckRespawned()
	{
	}

	// Token: 0x06002FF0 RID: 12272 RVA: 0x0007C253 File Offset: 0x0007A453
	protected void RaiseProgress(float progress)
	{
		this.Progress = Mathf.Max(this.Progress, Mathf.Clamp01(progress));
	}

	// Token: 0x06002FF1 RID: 12273 RVA: 0x0007C26C File Offset: 0x0007A46C
	protected void CompleteStage()
	{
		byte stage = this.Stage;
		this.Stage = stage + 1;
		this.RaiseProgress((float)this.Stage / (float)this.Objective.GoalCount);
	}

	// Token: 0x06002FF2 RID: 12274 RVA: 0x0007C2A4 File Offset: 0x0007A4A4
	protected void Complete()
	{
		this.Progress = 1f;
	}

	// Token: 0x04001232 RID: 4658
	private readonly List<MarkerArea> zones = new List<MarkerArea>();
}
