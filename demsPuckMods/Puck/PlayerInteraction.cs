using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x020002B3 RID: 691
public class PlayerInteraction : NetworkBehaviour
{
	// Token: 0x06001668 RID: 5736 RVA: 0x000368DB File Offset: 0x00034ADB
	private void Awake()
	{
		this.player = base.GetComponent<Player>();
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x000368E9 File Offset: 0x00034AE9
	public override void OnNetworkSpawn()
	{
		if (base.IsLocalPlayer)
		{
			InputManager.UseAction.performed += this.OnUseActionPerformed;
		}
		base.OnNetworkSpawn();
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x00036910 File Offset: 0x00034B10
	public override void OnNetworkDespawn()
	{
		InputManager.UseAction.performed -= this.OnUseActionPerformed;
		if (base.IsLocalPlayer)
		{
			GlobalStateManager.InteractionTarget = default(InteractionTarget);
		}
		base.OnNetworkDespawn();
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x0003694F File Offset: 0x00034B4F
	private void Update()
	{
		if (!base.IsLocalPlayer)
		{
			return;
		}
		GlobalStateManager.InteractionTarget = this.UpdateHold(this.FindTarget());
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x0003696C File Offset: 0x00034B6C
	private InteractionTarget FindTarget()
	{
		if (!this.CanInteract())
		{
			return default(InteractionTarget);
		}
		bool clientValue = this.player.PlayerInput.LookInput.ClientValue;
		CarryableProp carriedBy = CarryableProp.GetCarriedBy(this.player);
		if (carriedBy)
		{
			return new InteractionTarget(clientValue, true, carriedBy.Handle, carriedBy.Handle.Label, null, 0f, true);
		}
		if (!clientValue)
		{
			return default(InteractionTarget);
		}
		Transform transform = this.player.PlayerCamera.transform;
		Interactable interactable;
		if (InteractionUtils.TryGetPointedInteractable(transform.position, transform.forward, out interactable))
		{
			return new InteractionTarget(true, true, interactable, interactable.Label, null, 0f, false);
		}
		HoldInteractable holdInteractable;
		if (InteractionUtils.TryGetPointed<HoldInteractable>(transform.position, transform.forward, out holdInteractable) && holdInteractable.CanHold(this.player))
		{
			return new InteractionTarget(true, true, null, string.Empty, holdInteractable, 0f, false);
		}
		return new InteractionTarget(true, InteractionUtils.IsAnyInReach(transform.position), null, string.Empty, null, 0f, false);
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x00036A78 File Offset: 0x00034C78
	private InteractionTarget UpdateHold(InteractionTarget target)
	{
		InputAction useAction = InputManager.UseAction;
		HoldInteractable holdTarget = target.HoldTarget;
		if (useAction.WasPressedThisFrame())
		{
			this.heldTarget = holdTarget;
		}
		if (this.hold.Update(useAction, holdTarget && holdTarget == this.heldTarget, true))
		{
			holdTarget.Complete();
		}
		InteractionTarget result = target;
		result.HoldProgress = this.hold.Progress;
		return result;
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x00036AE3 File Offset: 0x00034CE3
	private bool CanInteract()
	{
		return InputUtils.IsGameplayInputAllowed() && this.player.IsCharacterSpawned && this.player.PlayerCamera.IsEnabled;
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x00036B0C File Offset: 0x00034D0C
	private void OnUseActionPerformed(InputAction.CallbackContext context)
	{
		InteractionTarget interactionTarget = GlobalStateManager.InteractionTarget;
		if (interactionTarget.HasInteractable)
		{
			interactionTarget.Interactable.Client_Use();
		}
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x00036B54 File Offset: 0x00034D54
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x00036B6A File Offset: 0x00034D6A
	protected internal override string __getTypeName()
	{
		return "PlayerInteraction";
	}

	// Token: 0x04000853 RID: 2131
	private readonly InputHold hold = new InputHold(1.25f, 0.25f);

	// Token: 0x04000854 RID: 2132
	private Player player;

	// Token: 0x04000855 RID: 2133
	private HoldInteractable heldTarget;
}
