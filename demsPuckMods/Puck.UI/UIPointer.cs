using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIPointer : UIView
{
	private VisualElement dot;

	private Label label;

	private WorldAnchor labelAnchor;

	private WorldAnchor holdAnchor;

	private HoldPrompt holdPrompt;

	protected override bool ShouldBeVisible
	{
		get
		{
			InteractionTarget interactionTarget = GlobalStateManager.InteractionTarget;
			if ((interactionTarget.IsPointing && interactionTarget.IsInReach) || interactionTarget.IsCarrying)
			{
				return true;
			}
			return false;
		}
	}

	protected override void Initialize()
	{
		dot = base.View.Q("PointerDot");
		label = base.View.Q<Label>("PointerLabel");
		labelAnchor = base.View.Q<WorldAnchor>("PointerLabelAnchor");
		holdAnchor = base.View.Q<WorldAnchor>("PointerHoldAnchor");
		holdPrompt = holdAnchor.Q<HoldPrompt>("PointerHoldPrompt");
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<InteractionTargetChanged>(OnInteractionTargetChanged);
	}

	private void LateUpdate()
	{
		if (!base.IsVisible)
		{
			return;
		}
		Camera main = Camera.main;
		if ((bool)main)
		{
			InteractionTarget interactionTarget = GlobalStateManager.InteractionTarget;
			if (interactionTarget.HasInteractable)
			{
				labelAnchor.Follow(main, interactionTarget.Interactable.Center);
			}
			if (interactionTarget.HasHoldTarget)
			{
				holdAnchor.Follow(main, interactionTarget.HoldTarget.Anchor);
			}
		}
	}

	private void OnInteractionTargetChanged(InteractionTargetChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		InteractionTarget interactionTarget = GlobalStateManager.InteractionTarget;
		UIUtils.SetShown(dot, interactionTarget.IsPointing);
		label.text = interactionTarget.Label;
		UIUtils.SetShown(labelAnchor, interactionTarget.HasInteractable && !string.IsNullOrEmpty(interactionTarget.Label));
		if (interactionTarget.HasHoldTarget)
		{
			holdPrompt.Text = interactionTarget.HoldTarget.Label;
		}
		holdPrompt.Progress = interactionTarget.HoldProgress;
		UIUtils.SetShown(holdAnchor, interactionTarget.HasHoldTarget);
	}
}
