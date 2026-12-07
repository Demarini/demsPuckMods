using UnityEngine;

public class CrowdPosition : MonoBehaviour
{
	private void Start()
	{
		EventManager.Trigger(new CrowdPositionSpawned(this));
	}

	private void OnDestroy()
	{
		EventManager.Trigger(new CrowdPositionDespawned(this));
	}

	private void OnDrawGizmos()
	{
		if (Application.isEditor)
		{
			Gizmos.color = Color.white;
			Gizmos.DrawLine(base.transform.position, base.transform.position + Vector3.up * 0.5f);
		}
	}
}
