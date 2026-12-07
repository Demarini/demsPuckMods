using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : NetworkBehaviour
{
	private readonly InputHold hold = new InputHold(1.25f, 0.25f);

	private Player player;

	private HoldInteractable heldTarget;

	private void Awake()
	{
		player = GetComponent<Player>();
	}

	public override void OnNetworkSpawn()
	{
		if (base.IsLocalPlayer)
		{
			InputManager.UseAction.performed += OnUseActionPerformed;
		}
		base.OnNetworkSpawn();
	}

	public override void OnNetworkDespawn()
	{
		InputManager.UseAction.performed -= OnUseActionPerformed;
		if (base.IsLocalPlayer)
		{
			GlobalStateManager.InteractionTarget = default(InteractionTarget);
		}
		base.OnNetworkDespawn();
	}

	private void Update()
	{
		if (base.IsLocalPlayer)
		{
			GlobalStateManager.InteractionTarget = UpdateHold(FindTarget());
		}
	}

	private InteractionTarget FindTarget()
	{
		if (!CanInteract())
		{
			return default(InteractionTarget);
		}
		bool clientValue = player.PlayerInput.LookInput.ClientValue;
		CarryableProp carriedBy = CarryableProp.GetCarriedBy(player);
		if ((bool)carriedBy)
		{
			return new InteractionTarget(clientValue, IsInReach: true, carriedBy.Handle, carriedBy.Handle.Label, null, 0f, IsCarrying: true);
		}
		if (!clientValue)
		{
			return default(InteractionTarget);
		}
		Transform transform = player.PlayerCamera.transform;
		if (InteractionUtils.TryGetPointedInteractable(transform.position, transform.forward, out var interactable))
		{
			return new InteractionTarget(IsPointing: true, IsInReach: true, interactable, interactable.Label);
		}
		if (InteractionUtils.TryGetPointed<HoldInteractable>(transform.position, transform.forward, out var component) && component.CanHold(player))
		{
			return new InteractionTarget(IsPointing: true, IsInReach: true, null, string.Empty, component);
		}
		return new InteractionTarget(IsPointing: true, InteractionUtils.IsAnyInReach(transform.position), null, string.Empty);
	}

	private InteractionTarget UpdateHold(InteractionTarget target)
	{
		InputAction useAction = InputManager.UseAction;
		HoldInteractable holdTarget = target.HoldTarget;
		if (useAction.WasPressedThisFrame())
		{
			heldTarget = holdTarget;
		}
		if (hold.Update(useAction, (bool)holdTarget && holdTarget == heldTarget))
		{
			holdTarget.Complete();
		}
		return target with
		{
			HoldProgress = hold.Progress
		};
	}

	private bool CanInteract()
	{
		if (InputUtils.IsGameplayInputAllowed() && player.IsCharacterSpawned)
		{
			return player.PlayerCamera.IsEnabled;
		}
		return false;
	}

	private void OnUseActionPerformed(InputAction.CallbackContext context)
	{
		InteractionTarget interactionTarget = GlobalStateManager.InteractionTarget;
		if (interactionTarget.HasInteractable)
		{
			interactionTarget.Interactable.Client_Use();
		}
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "PlayerInteraction";
	}
}
