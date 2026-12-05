using UnityEngine;
using UnityEngine.UIElements;

public class UITooltip : UIView
{
	private VisualElement tooltip;

	private Label summaryLabel;

	private VisualElement optionsContainer;

	private Label noteLabel;

	private IndexedElementList<Label> optionRows;

	private TooltipShowRequested shown;

	protected override bool ShouldBeVisible => shown.Target != null;

	protected override void Initialize()
	{
		tooltip = base.View.Q("Tooltip");
		tooltip.RegisterCallback<GeometryChangedEvent>(OnTooltipGeometryChanged);
		summaryLabel = base.View.Q<Label>("SummaryLabel");
		noteLabel = base.View.Q<Label>("NoteLabel");
		optionsContainer = base.View.Q("Options");
		optionsContainer.Clear();
		optionRows = new IndexedElementList<Label>(optionsContainer, (int index) => new Label
		{
			pickingMode = PickingMode.Ignore
		}, (Label row) => row, delegate(int index, Label row)
		{
			row.text = FormatOption(shown.Options[index]);
		});
	}

	protected override void Render()
	{
		summaryLabel.text = shown.Summary;
		UIUtils.SetShown(summaryLabel, !string.IsNullOrEmpty(shown.Summary));
		optionRows.Reconcile(shown.Options.Count);
		UIUtils.SetShown(optionsContainer, shown.Options.Count > 0);
		noteLabel.text = shown.Note;
		UIUtils.SetShown(noteLabel, !string.IsNullOrEmpty(shown.Note));
		FollowTarget();
	}

	private void LateUpdate()
	{
		FollowTarget();
	}

	private void FollowTarget()
	{
		if (!base.IsVisible || shown.Target == null)
		{
			return;
		}
		Rect rect = base.View.WorldToLocal(shown.Target.worldBound);
		Vector2 size = tooltip.layout.size;
		if (!float.IsNaN(size.x) && !float.IsNaN(size.y))
		{
			float num = Mathf.Clamp(rect.center.x - size.x / 2f, 0f, Mathf.Max(0f, base.View.layout.width - size.x));
			float num2 = rect.yMax;
			if (num2 + size.y > base.View.layout.height)
			{
				num2 = rect.yMin - size.y;
			}
			tooltip.style.left = num;
			tooltip.style.top = num2;
		}
	}

	private static string FormatOption(TooltipOption option)
	{
		return "<b>" + option.Value + ":</b> " + option.Text;
	}

	private void OnTooltipGeometryChanged(GeometryChangedEvent geometryChangedEvent)
	{
		FollowTarget();
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<TooltipShowRequested>(OnTooltipShowRequested);
		Subscribe<TooltipHideRequested>(OnTooltipHideRequested);
		Subscribe<ViewHidden>(OnViewHidden);
	}

	private void OnTooltipShowRequested(TooltipShowRequested message)
	{
		shown = message;
		MarkDirty();
	}

	private void OnTooltipHideRequested(TooltipHideRequested message)
	{
		if (message.Target == shown.Target)
		{
			shown = default(TooltipShowRequested);
		}
	}

	private void OnViewHidden(ViewHidden message)
	{
		if (shown.Target != null && UIUtils.IsWithin(shown.Target, message.View.View))
		{
			shown = default(TooltipShowRequested);
		}
	}
}
