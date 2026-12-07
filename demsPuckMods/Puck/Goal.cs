using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

public class Goal : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	public PlayerTeam Team;

	[Header("References")]
	[SerializeField]
	private Cloth netCloth;

	private Collider mouthCollider;

	public Cloth NetCloth => netCloth;

	public Bounds MouthBounds => mouthCollider.bounds;

	public void Server_ReportPuckEntered(Puck puck)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			EventManager.Trigger(new PuckEnterGoal(puck, Team));
		}
	}

	private void Client_AddNetClothSphereCollider(SphereCollider sphereCollider)
	{
		if (NetworkManager.Singleton.IsClient && (bool)sphereCollider)
		{
			List<ClothSphereColliderPair> list = netCloth.sphereColliders.ToList();
			list.Add(new ClothSphereColliderPair(sphereCollider));
			netCloth.sphereColliders = list.ToArray();
		}
	}

	private void Client_RemoveNetClothSphereCollider(SphereCollider sphereCollider)
	{
		if (NetworkManager.Singleton.IsClient && (bool)sphereCollider)
		{
			List<ClothSphereColliderPair> list = netCloth.sphereColliders.ToList();
			list.RemoveAll((ClothSphereColliderPair pair) => pair.first == sphereCollider);
			netCloth.sphereColliders = list.ToArray();
		}
	}

	private void Awake()
	{
		mouthCollider = GetComponentInChildren<GoalTrigger>().GetComponent<Collider>();
		GoalRegistry.Add(this);
		eventListener.Subscribe<PuckSpawned>(OnPuckSpawned);
		eventListener.Subscribe<PuckDespawned>(OnPuckDespawned);
	}

	private void OnDestroy()
	{
		GoalRegistry.Remove(this);
		eventListener.Dispose();
	}

	private void OnPuckSpawned(PuckSpawned message)
	{
		if (NetworkManager.Singleton.IsClient)
		{
			Client_AddNetClothSphereCollider(message.Puck.NetSphereCollider);
		}
	}

	private void OnPuckDespawned(PuckDespawned message)
	{
		if (NetworkManager.Singleton.IsClient)
		{
			Client_RemoveNetClothSphereCollider(message.Puck.NetSphereCollider);
		}
	}
}
