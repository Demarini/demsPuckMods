using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIPropWheel : UIView
{
	private readonly record struct Slot(VisualElement Root, ModelPreview Preview, Label Name, Label Count);

	private const string SpawnedClass = "spawned";

	private readonly InputHold useHold = new InputHold(0.5f);

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset slotAsset;

	private RadialMenu menu;

	private KeyedElementList<Prop, Slot> slots;

	private bool isOpen;

	private Vector2 shownPointerPosition;

	private bool hasPointerMoved;

	private int clearedIndex = -1;

	public RadialMenu Menu => menu;

	public override bool BlocksGameInput => base.IsVisible;

	public override bool ClaimsClick => base.IsVisible;

	protected override bool ShouldBeVisible => isOpen;

	protected override void Initialize()
	{
		menu = base.View.Q<RadialMenu>("PropWheelMenu");
		menu.Clear();
		slots = new KeyedElementList<Prop, Slot>(menu.contentContainer, CreateSlot, (Slot slot) => slot.Root, UpdateSlot);
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PropSpawned>(OnPropSpawned);
		Subscribe<PropDespawned>(OnPropDespawned);
	}

	protected override void Render()
	{
		slots.Reconcile(PropCatalog.PlayerSpawnablePrefabs);
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		shownPointerPosition = InputManager.PointAction.ReadValue<Vector2>();
		hasPointerMoved = false;
	}

	protected override void HandleHidden()
	{
		base.HandleHidden();
		menu.HoveredIndex = -1;
		clearedIndex = -1;
	}

	protected internal override bool HandleCancel()
	{
		if (!isOpen)
		{
			return false;
		}
		isOpen = false;
		return true;
	}

	private void Update()
	{
		if (base.IsInitialized)
		{
			if (isOpen)
			{
				UpdateOpen();
			}
			else
			{
				isOpen = useHold.Update(InputManager.UseAction, CanOpen(), !GlobalStateManager.InteractionTarget.HasTarget);
			}
		}
	}

	private void UpdateOpen()
	{
		if (!CanStayOpen())
		{
			isOpen = false;
			return;
		}
		if (base.IsVisible)
		{
			UpdateHoveredIndex();
		}
		Prop prop = GetHoveredProp();
		if ((bool)prop && InputManager.RightClickAction.WasPressedThisFrame())
		{
			EventManager.Trigger(new OwnPropKindDespawnRequested(prop.Type));
			clearedIndex = menu.HoveredIndex;
			menu.HoveredIndex = -1;
			prop = null;
		}
		bool flag = (bool)prop && InputManager.ClickAction.WasPressedThisFrame();
		if (!InputManager.UseAction.IsPressed() || flag)
		{
			isOpen = false;
			if ((bool)prop)
			{
				EventManager.Trigger(new OwnPropSpawnRequested(prop.Type));
			}
		}
	}

	private void UpdateHoveredIndex()
	{
		hasPointerMoved |= InputManager.PointAction.ReadValue<Vector2>() != shownPointerPosition;
		int num = (hasPointerMoved ? menu.GetSliceAt(UIUtils.GetPointerPanelPosition(base.View.panel)) : (-1));
		if (num != clearedIndex)
		{
			clearedIndex = -1;
		}
		menu.HoveredIndex = ((num == clearedIndex) ? (-1) : num);
	}

	private Prop GetHoveredProp()
	{
		int hoveredIndex = menu.HoveredIndex;
		IReadOnlyList<Prop> playerSpawnablePrefabs = PropCatalog.PlayerSpawnablePrefabs;
		if (hoveredIndex < 0 || hoveredIndex >= playerSpawnablePrefabs.Count)
		{
			return null;
		}
		return playerSpawnablePrefabs[hoveredIndex];
	}

	private static bool CanOpen()
	{
		if (InputUtils.IsGameplayInputAllowed())
		{
			return CanStayOpen();
		}
		return false;
	}

	private static bool CanStayOpen()
	{
		if (GlobalStateManager.UIPhase == UIPhase.Playing && GlobalStateManager.UINavigation.Screen == UIScreen.None && UIView.LocalPlayerPhase == PlayerPhase.Play && PlayerPropUtils.CanSpawn(PlayerRegistry.LocalPlayer))
		{
			return PropCatalog.PlayerSpawnablePrefabs.Count > 0;
		}
		return false;
	}

	private Slot CreateSlot(Prop prop)
	{
		TemplateContainer templateContainer = slotAsset.Instantiate();
		return new Slot(templateContainer, templateContainer.Q<ModelPreview>("Preview"), templateContainer.Q<Label>("Name"), templateContainer.Q<Label>("Count"))
		{
			Preview = 
			{
				Prefab = prop.gameObject
			}
		};
	}

	private static void UpdateSlot(Prop prop, Slot slot)
	{
		int count = PropRegistry.GetPropsSpawnedBy(PlayerRegistry.LocalPlayer, prop.Type).Count;
		slot.Name.text = prop.DisplayName;
		slot.Count.text = $"{count}/{prop.PlayerSpawnLimit}";
		slot.Root.EnableInClassList("spawned", count > 0);
	}

	private void OnPropSpawned(PropSpawned message)
	{
		MarkDirty();
	}

	private void OnPropDespawned(PropDespawned message)
	{
		MarkDirty();
	}
}
