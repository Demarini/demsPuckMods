using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000047 RID: 71
public class CrowdManager : MonoBehaviourSingleton<CrowdManager>
{
	// Token: 0x060001EE RID: 494 RVA: 0x00006094 File Offset: 0x00004294
	private void Update()
	{
		int count = this.crowdMembers.Count;
		if (count == 0)
		{
			return;
		}
		for (int i = 0; i < this.crowdUpdatesPerFrame; i++)
		{
			int index = (this.updateBatch + i) % count;
			this.crowdMembers[index].UpdateAnimation();
		}
		this.updateBatch = (this.updateBatch + this.crowdUpdatesPerFrame) % count;
	}

	// Token: 0x060001EF RID: 495 RVA: 0x000060F4 File Offset: 0x000042F4
	private void RegisterCrowdPosition(CrowdPosition position)
	{
		if (this.crowdPositionMemberMap.ContainsKey(position))
		{
			return;
		}
		if (Random.value > this.crowdDensity)
		{
			return;
		}
		CrowdMember crowdMember = Object.Instantiate<CrowdMember>(this.crowdMemberPrefab, position.transform.position, position.transform.rotation, base.transform);
		this.crowdPositionMemberMap[position] = crowdMember;
		this.crowdMembers.Add(crowdMember);
		crowdMember.RandomizeAppearance();
		crowdMember.PlayAnimation(this.currentAnimation);
		crowdMember.LookTarget = this.currentLookTarget;
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00006180 File Offset: 0x00004380
	private void UnregisterCrowdPosition(CrowdPosition position)
	{
		if (!this.crowdPositionMemberMap.ContainsKey(position))
		{
			return;
		}
		CrowdMember crowdMember = this.crowdPositionMemberMap[position];
		Object.Destroy(crowdMember.gameObject);
		this.crowdPositionMemberMap.Remove(position);
		this.crowdMembers.Remove(crowdMember);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x000061D0 File Offset: 0x000043D0
	private void SetCrowdLookTarget(Transform lookTarget)
	{
		this.currentLookTarget = lookTarget;
		foreach (CrowdMember crowdMember in this.crowdPositionMemberMap.Values)
		{
			crowdMember.LookTarget = this.currentLookTarget;
		}
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00006234 File Offset: 0x00004434
	private void SetCrowdAnimation(string animationName)
	{
		this.currentAnimation = animationName;
		foreach (CrowdMember crowdMember in this.crowdPositionMemberMap.Values)
		{
			crowdMember.PlayAnimation(this.currentAnimation);
		}
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00006298 File Offset: 0x00004498
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<CrowdPositionSpawned>(new Action<CrowdPositionSpawned>(this.OnCrowdPositionSpawned));
		this.eventListener.Subscribe<CrowdPositionDespawned>(new Action<CrowdPositionDespawned>(this.OnCrowdPositionDespawned));
		this.eventListener.Subscribe<PuckSpawned>(new Action<PuckSpawned>(this.OnPuckSpawned));
		this.eventListener.Subscribe<GameStateChanged>(new Action<GameStateChanged>(this.OnGameStateChanged));
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00006307 File Offset: 0x00004507
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00006314 File Offset: 0x00004514
	private void OnCrowdPositionSpawned(CrowdPositionSpawned message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		this.RegisterCrowdPosition(message.CrowdPosition);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000632B File Offset: 0x0000452B
	private void OnCrowdPositionDespawned(CrowdPositionDespawned message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		this.UnregisterCrowdPosition(message.CrowdPosition);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00006342 File Offset: 0x00004542
	private void OnPuckSpawned(PuckSpawned message)
	{
		this.SetCrowdLookTarget(message.Puck.transform);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00006358 File Offset: 0x00004558
	private void OnGameStateChanged(GameStateChanged message)
	{
		GameState newGameState = message.NewGameState;
		if (message.OldGameState.Phase == newGameState.Phase)
		{
			return;
		}
		GamePhase phase = newGameState.Phase;
		if (phase - GamePhase.BlueScore <= 1)
		{
			this.SetCrowdAnimation("Cheering");
			return;
		}
		this.SetCrowdAnimation("Seated");
	}

	// Token: 0x040000FC RID: 252
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040000FD RID: 253
	[Header("Settings")]
	[SerializeField]
	private float crowdDensity = 0.25f;

	// Token: 0x040000FE RID: 254
	[SerializeField]
	private int crowdUpdatesPerFrame = 8;

	// Token: 0x040000FF RID: 255
	[Header("Prefabs")]
	[SerializeField]
	private CrowdMember crowdMemberPrefab;

	// Token: 0x04000100 RID: 256
	private Dictionary<CrowdPosition, CrowdMember> crowdPositionMemberMap = new Dictionary<CrowdPosition, CrowdMember>();

	// Token: 0x04000101 RID: 257
	private List<CrowdMember> crowdMembers = new List<CrowdMember>();

	// Token: 0x04000102 RID: 258
	private Transform currentLookTarget;

	// Token: 0x04000103 RID: 259
	private string currentAnimation = "Seated";

	// Token: 0x04000104 RID: 260
	private int updateBatch;
}
