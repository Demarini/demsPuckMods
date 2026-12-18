using UnityEngine.UIElements;

public class ScrollFollower
{
	private ScrollView scrollView;

	private VisualElement target;

	public void Follow(ScrollView scrollView, VisualElement target)
	{
		Stop();
		this.scrollView = scrollView;
		this.target = target;
		scrollView.contentContainer.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		scrollView.contentViewport.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		scrollView.RegisterCallback<WheelEvent>(OnWheel, TrickleDown.TrickleDown);
		scrollView.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
		scrollView.schedule.Execute(ScrollToTarget);
	}

	public void Stop()
	{
		if (scrollView != null)
		{
			scrollView.contentContainer.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
			scrollView.contentViewport.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
			scrollView.UnregisterCallback<WheelEvent>(OnWheel, TrickleDown.TrickleDown);
			scrollView.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
			scrollView = null;
			target = null;
		}
	}

	private void ScrollToTarget()
	{
		scrollView?.ScrollTo(target);
	}

	private void OnGeometryChanged(GeometryChangedEvent geometryChangedEvent)
	{
		ScrollToTarget();
	}

	private void OnWheel(WheelEvent wheelEvent)
	{
		Stop();
	}

	private void OnPointerDown(PointerDownEvent pointerDownEvent)
	{
		Stop();
	}
}
