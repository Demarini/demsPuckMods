using System.Collections.Generic;
using UnityEngine;

public class CrowdManager : MonoBehaviourSingleton<CrowdManager>
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	private float crowdDensity = 0.25f;

	[SerializeField]
	private int crowdUpdatesPerFrame = 8;

	[Header("Prefabs")]
	[SerializeField]
	private CrowdMember crowdMemberPrefab;

	private Dictionary<CrowdPosition, CrowdMember> crowdPositionMemberMap = new Dictionary<CrowdPosition, CrowdMember>();

	private List<CrowdMember> crowdMembers = new List<CrowdMember>();

	private Transform currentLookTarget;

	private string currentAnimation = "Seated";

	private int updateBatch;

	private void Update()
	{
		int count = crowdMembers.Count;
		if (count != 0)
		{
			for (int i = 0; i < crowdUpdatesPerFrame; i++)
			{
				int index = (updateBatch + i) % count;
				crowdMembers[index].UpdateAnimation();
			}
			updateBatch = (updateBatch + crowdUpdatesPerFrame) % count;
		}
	}

	private void RegisterCrowdPosition(CrowdPosition position)
	{
		if (!crowdPositionMemberMap.ContainsKey(position) && !(Random.value > crowdDensity))
		{
			CrowdMember crowdMember = Object.Instantiate(crowdMemberPrefab, position.transform.position, position.transform.rotation, base.transform);
			crowdPositionMemberMap[position] = crowdMember;
			crowdMembers.Add(crowdMember);
			crowdMember.RandomizeAppearance();
			crowdMember.PlayAnimation(currentAnimation);
			crowdMember.LookTarget = currentLookTarget;
		}
	}

	private void UnregisterCrowdPosition(CrowdPosition position)
	{
		if (crowdPositionMemberMap.ContainsKey(position))
		{
			CrowdMember crowdMember = crowdPositionMemberMap[position];
			Object.Destroy(crowdMember.gameObject);
			crowdPositionMemberMap.Remove(position);
			crowdMembers.Remove(crowdMember);
		}
	}

	private void SetCrowdLookTarget(Transform lookTarget)
	{
		currentLookTarget = lookTarget;
		foreach (CrowdMember value in crowdPositionMemberMap.Values)
		{
			value.LookTarget = currentLookTarget;
		}
	}

	private void SetCrowdAnimation(string animationName)
	{
		currentAnimation = animationName;
		foreach (CrowdMember value in crowdPositionMemberMap.Values)
		{
			value.PlayAnimation(currentAnimation);
		}
	}

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<CrowdPositionSpawned>(OnCrowdPositionSpawned);
		eventListener.Subscribe<CrowdPositionDespawned>(OnCrowdPositionDespawned);
		eventListener.Subscribe<PuckSpawned>(OnPuckSpawned);
		eventListener.Subscribe<GameStateChanged>(OnGameStateChanged);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnCrowdPositionSpawned(CrowdPositionSpawned message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			RegisterCrowdPosition(message.CrowdPosition);
		}
	}

	private void OnCrowdPositionDespawned(CrowdPositionDespawned message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			UnregisterCrowdPosition(message.CrowdPosition);
		}
	}

	private void OnPuckSpawned(PuckSpawned message)
	{
		SetCrowdLookTarget(message.Puck.transform);
	}

	private void OnGameStateChanged(GameStateChanged message)
	{
		GameState newGameState = message.NewGameState;
		if (message.OldGameState.Phase != newGameState.Phase)
		{
			GamePhase phase = newGameState.Phase;
			if ((uint)(phase - 5) <= 1u)
			{
				SetCrowdAnimation("Cheering");
			}
			else
			{
				SetCrowdAnimation("Seated");
			}
		}
	}
}
