using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Interactable : MonoBehaviour
{
	[Header("Interactable")]
	[SerializeField]
	private string label;

	private Vector3 localCenter;

	private Player holder;

	public Collider Collider { get; private set; }

	public string Label => label;

	public bool IsAvailable { get; private set; } = true;

	public Vector3 Center => base.transform.TransformPoint(localCenter);

	public event Action<Interactable> UseRequested;

	public event Action<Player> Used;

	protected virtual void Awake()
	{
		Collider = GetComponent<Collider>();
		localCenter = base.transform.InverseTransformPoint(Collider.bounds.center);
	}

	public void SetAvailable(bool isAvailable)
	{
		IsAvailable = isAvailable;
	}

	public void SetHolder(Player player)
	{
		holder = player;
	}

	public bool IsHeldBy(Player player)
	{
		if ((bool)player)
		{
			return holder == player;
		}
		return false;
	}

	public void SetLabel(string newLabel)
	{
		label = newLabel;
	}

	public void Client_Use()
	{
		this.UseRequested?.Invoke(this);
	}

	public void Server_Use(Player player)
	{
		this.Used?.Invoke(player);
	}
}
