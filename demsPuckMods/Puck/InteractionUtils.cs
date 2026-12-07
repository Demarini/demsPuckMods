using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class InteractionUtils
{
	private const int MaxHits = 16;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly RaycastHit[] hits = new RaycastHit[16];

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Collider[] overlaps = new Collider[16];

	private static readonly int InteractableLayers = LayerMask.GetMask("Interactable");

	private static readonly int BlockingLayers = ~LayerMask.GetMask("Interactable", "Ignore Raycast", "Player", "Player Mesh", "Stick", "Puck Trigger", "Zone", "Goal Trigger", "Goal Player Collider", "Goal Net Cloth");

	public static bool TryGetPointedInteractable(Vector3 origin, Vector3 direction, out Interactable interactable)
	{
		interactable = null;
		int num = Physics.RaycastNonAlloc(origin, direction, hits, 3f, InteractableLayers, QueryTriggerInteraction.Ignore);
		float num2 = float.PositiveInfinity;
		for (int i = 0; i < num; i++)
		{
			if (hits[i].distance < num2 && hits[i].collider.TryGetComponent<Interactable>(out var component) && component.IsAvailable)
			{
				interactable = component;
				num2 = hits[i].distance;
			}
		}
		if (!interactable)
		{
			return false;
		}
		if (Physics.Raycast(origin, direction, Mathf.Max(num2 - 0.1f, 0f), BlockingLayers, QueryTriggerInteraction.Ignore))
		{
			interactable = null;
		}
		return interactable;
	}

	public static bool TryGetPointed<T>(Vector3 origin, Vector3 direction, out T component) where T : Component
	{
		component = null;
		if (Physics.Raycast(origin, direction, out var hitInfo, 3f, BlockingLayers, QueryTriggerInteraction.Ignore))
		{
			component = hitInfo.collider.GetComponentInParent<T>();
		}
		return component;
	}

	public static bool IsAnyInReach(Vector3 origin)
	{
		int num = Physics.OverlapSphereNonAlloc(origin, 3f, overlaps, InteractableLayers, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < num; i++)
		{
			if (overlaps[i].TryGetComponent<Interactable>(out var component) && component.IsAvailable)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsWithinReach(Player player, Interactable interactable)
	{
		if (!player.IsCharacterSpawned)
		{
			return false;
		}
		if (interactable.IsHeldBy(player))
		{
			return true;
		}
		Vector3 position = player.PlayerBody.transform.position;
		return Vector3.Distance(interactable.Collider.ClosestPoint(position), position) <= 4f;
	}
}
