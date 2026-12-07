using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIContextMenu : UIView
{
	private const string TargetClass = "contextMenuTarget";

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset universalButtonAsset;

	private VisualElement menu;

	private UIView owner;

	private VisualElement target;

	private IReadOnlyList<ContextMenuItem> items;

	protected override bool ShouldBeVisible => items != null;

	public override bool BlocksGameInput => base.IsVisible;

	protected internal override bool HandleCancel()
	{
		if (items == null)
		{
			return false;
		}
		Close();
		return true;
	}

	protected override void Initialize()
	{
		((VisualElement)base.View.Query<VisualElement>("Backdrop")).RegisterCallback<PointerDownEvent>(OnBackdropPointerDown);
		menu = base.View.Query<VisualElement>("Menu");
		menu.RegisterCallback<GeometryChangedEvent>(OnMenuGeometryChanged);
		Close();
	}

	private void Open(UIView owner, Vector2 position, IReadOnlyList<ContextMenuItem> items, VisualElement target)
	{
		Close();
		this.owner = owner;
		this.target = target;
		this.items = items;
		target?.AddToClassList("contextMenuTarget");
		for (int i = 0; i < items.Count; i++)
		{
			menu.Add(CreateItemUniversalButton(items[i]));
		}
		menu.style.left = position.x;
		menu.style.top = position.y;
	}

	private void Close()
	{
		target?.RemoveFromClassList("contextMenuTarget");
		owner = null;
		target = null;
		items = null;
		menu.Clear();
	}

	private UniversalButton CreateItemUniversalButton(ContextMenuItem item)
	{
		UniversalButton universalButton = universalButtonAsset.Instantiate().Q<UniversalButton>();
		universalButton.LabelText = item.Label;
		universalButton.clicked += delegate
		{
			OnItemClicked(item);
		};
		return universalButton;
	}

	private void KeepMenuInsideView()
	{
		menu.style.left = Mathf.Min(menu.layout.x, base.View.layout.width - menu.layout.width);
		menu.style.top = Mathf.Min(menu.layout.y, base.View.layout.height - menu.layout.height);
	}

	private void OnItemClicked(ContextMenuItem item)
	{
		Close();
		item.Clicked();
	}

	private void OnBackdropPointerDown(PointerDownEvent pointerDownEvent)
	{
		Close();
	}

	private void OnMenuGeometryChanged(GeometryChangedEvent geometryChangedEvent)
	{
		KeepMenuInsideView();
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<ContextMenuOpenRequested>(OnContextMenuOpenRequested);
		Subscribe<ContextMenuCloseRequested>(OnContextMenuCloseRequested);
		Subscribe<ViewHidden>(OnViewHidden);
	}

	private void OnContextMenuOpenRequested(ContextMenuOpenRequested message)
	{
		Open(message.Owner, message.Position, message.Items, message.Target);
		EventManager.Trigger(new UISoundPlayRequested(UISound.Click));
	}

	private void OnContextMenuCloseRequested(ContextMenuCloseRequested message)
	{
		Close();
	}

	private void OnViewHidden(ViewHidden message)
	{
		if (message.View == owner)
		{
			Close();
		}
	}
}
