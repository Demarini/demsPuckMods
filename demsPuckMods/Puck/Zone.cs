using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Zone : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	private string zoneId;

	private readonly Dictionary<PlayerBody, HashSet<Collider>> occupants = new Dictionary<PlayerBody, HashSet<Collider>>();

	public string ZoneId => zoneId;

	public Vector3 Origin => base.transform.position;

	public IEnumerable<PlayerBody> Occupants => occupants.Keys;

	private void OnTriggerEnter(Collider other)
	{
		TryAddOccupant(other);
	}

	private void OnTriggerStay(Collider other)
	{
		TryAddOccupant(other);
	}

	private void TryAddOccupant(Collider other)
	{
		PlayerBody componentInParent = other.GetComponentInParent<PlayerBody>();
		if (!(componentInParent == null))
		{
			if (!occupants.TryGetValue(componentInParent, out var value))
			{
				value = new HashSet<Collider>();
				occupants[componentInParent] = value;
			}
			bool num = value.Count == 0;
			value.Add(other);
			if (num)
			{
				EventManager.Trigger(new PlayerEnterZone(this, componentInParent));
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		PlayerBody componentInParent = other.GetComponentInParent<PlayerBody>();
		if (!(componentInParent == null) && occupants.TryGetValue(componentInParent, out var value))
		{
			value.Remove(other);
			if (value.Count == 0)
			{
				occupants.Remove(componentInParent);
				EventManager.Trigger(new PlayerExitZone(this, componentInParent));
			}
		}
	}

	private void ClearOccupant(PlayerBody playerBody)
	{
		occupants.Remove(playerBody);
	}

	private void OnDisable()
	{
		occupants.Clear();
	}

	private void Awake()
	{
		eventListener.Subscribe<PlayerBodyDespawned>(OnPlayerBodyDespawned);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		ClearOccupant(message.PlayerBody);
	}
}
