using System;
using UnityEngine;

public abstract class HoldInteractable : MonoBehaviour
{
	public abstract string Label { get; }

	public virtual Vector3 Anchor => base.transform.position;

	public event Action Completed;

	public virtual bool CanHold(Player player)
	{
		return true;
	}

	public void Complete()
	{
		this.Completed?.Invoke();
	}
}
