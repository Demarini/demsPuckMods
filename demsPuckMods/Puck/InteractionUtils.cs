using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020002B1 RID: 689
public static class InteractionUtils
{
	// Token: 0x06001658 RID: 5720 RVA: 0x00036530 File Offset: 0x00034730
	public static bool TryGetPointedInteractable(Vector3 origin, Vector3 direction, out Interactable interactable)
	{
		interactable = null;
		int num = Physics.RaycastNonAlloc(origin, direction, InteractionUtils.hits, 3f, InteractionUtils.InteractableLayers, QueryTriggerInteraction.Ignore);
		float num2 = float.PositiveInfinity;
		for (int i = 0; i < num; i++)
		{
			Interactable interactable2;
			if (InteractionUtils.hits[i].distance < num2 && InteractionUtils.hits[i].collider.TryGetComponent<Interactable>(out interactable2) && interactable2.IsAvailable)
			{
				interactable = interactable2;
				num2 = InteractionUtils.hits[i].distance;
			}
		}
		if (!interactable)
		{
			return false;
		}
		if (Physics.Raycast(origin, direction, Mathf.Max(num2 - 0.1f, 0f), InteractionUtils.BlockingLayers, QueryTriggerInteraction.Ignore))
		{
			interactable = null;
		}
		return interactable;
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x000365E8 File Offset: 0x000347E8
	public static bool TryGetPointed<T>(Vector3 origin, Vector3 direction, out T component) where T : Component
	{
		component = default(!!0);
		RaycastHit raycastHit;
		if (Physics.Raycast(origin, direction, out raycastHit, 3f, InteractionUtils.BlockingLayers, QueryTriggerInteraction.Ignore))
		{
			component = raycastHit.collider.GetComponentInParent<T>();
		}
		return component;
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x00036634 File Offset: 0x00034834
	public static bool IsAnyInReach(Vector3 origin)
	{
		int num = Physics.OverlapSphereNonAlloc(origin, 3f, InteractionUtils.overlaps, InteractionUtils.InteractableLayers, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < num; i++)
		{
			Interactable interactable;
			if (InteractionUtils.overlaps[i].TryGetComponent<Interactable>(out interactable) && interactable.IsAvailable)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x00036680 File Offset: 0x00034880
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

	// Token: 0x04000844 RID: 2116
	private const int MaxHits = 16;

	// Token: 0x04000845 RID: 2117
	[NoAutoStaticsCleanup]
	private static readonly RaycastHit[] hits = new RaycastHit[16];

	// Token: 0x04000846 RID: 2118
	[NoAutoStaticsCleanup]
	private static readonly Collider[] overlaps = new Collider[16];

	// Token: 0x04000847 RID: 2119
	private static readonly int InteractableLayers = LayerMask.GetMask(new string[]
	{
		"Interactable"
	});

	// Token: 0x04000848 RID: 2120
	private static readonly int BlockingLayers = ~LayerMask.GetMask(new string[]
	{
		"Interactable",
		"Ignore Raycast",
		"Player",
		"Player Mesh",
		"Stick",
		"Puck Trigger",
		"Zone",
		"Goal Trigger",
		"Goal Player Collider",
		"Goal Net Cloth"
	});
}
