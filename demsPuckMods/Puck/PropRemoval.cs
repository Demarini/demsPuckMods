using UnityEngine;

[RequireComponent(typeof(Prop))]
public class PropRemoval : HoldInteractable
{
	private Prop prop;

	public override string Label => "HOLD {Use} TO REMOVE";

	public override Vector3 Anchor => prop.Top;

	private void Awake()
	{
		prop = GetComponent<Prop>();
		base.Completed += OnCompleted;
	}

	public override bool CanHold(Player player)
	{
		if (base.CanHold(player))
		{
			return PlayerPropUtils.CanDespawn(player, prop);
		}
		return false;
	}

	private void OnCompleted()
	{
		EventManager.Trigger(new OwnPropDespawnRequested(prop));
	}
}
