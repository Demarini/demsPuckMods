using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

public class Turntable : PointerManipulator
{
	private const float SpinDegreesPerSecond = -40f;

	private const float SpinResponse = 8f;

	private const float DragResponse = 20f;

	private const float DegreesPerPoint = 0.4f;

	private const float MaxPitch = 89f;

	private const float ZoomPerNotch = 1.15f;

	private const float MinZoom = 0.75f;

	private const float MaxZoom = 2.5f;

	private const float ZoomResponse = 12f;

	private readonly ModelPreview preview;

	private readonly ModelPreviewPose startPose;

	private float spinSpeed;

	private float goalZoom;

	private Vector2 draggedPoints;

	private Vector2 lastPointerPosition;

	private bool isDragging;

	private int pointerId;

	public Turntable(ModelPreview preview)
	{
		this.preview = preview;
		startPose = preview.Pose;
		preview.Framing = ModelPreviewFraming.Turntable;
		base.activators.Add(new ManipulatorActivationFilter
		{
			button = MouseButton.LeftMouse
		});
		preview.AddManipulator(this);
		Reset();
	}

	public void Reset()
	{
		StopDragging();
		preview.Pose = startPose;
		spinSpeed = -40f;
		goalZoom = startPose.Zoom;
	}

	public void Update(float deltaTime)
	{
		if (!(deltaTime <= 0f))
		{
			Vector2 vector = draggedPoints * 0.4f;
			draggedPoints = Vector2.zero;
			if (isDragging)
			{
				spinSpeed = SmoothingUtils.Approach(spinSpeed, vector.x / deltaTime, 20f, deltaTime);
			}
			else
			{
				spinSpeed = SmoothingUtils.Approach(spinSpeed, -40f, 8f, deltaTime);
				vector.x += spinSpeed * deltaTime;
			}
			ModelPreviewPose pose = preview.Pose;
			preview.Pose = new ModelPreviewPose(Mathf.Repeat(pose.Yaw + vector.x, 360f), Mathf.Clamp(pose.Pitch + vector.y, -89f, 89f), SmoothingUtils.Approach(pose.Zoom, goalZoom, 12f, deltaTime));
		}
	}

	protected override void RegisterCallbacksOnTarget()
	{
		base.target.pickingMode = PickingMode.Position;
		base.target.RegisterCallback<PointerDownEvent>(OnPointerDown);
		base.target.RegisterCallback<PointerMoveEvent>(OnPointerMove);
		base.target.RegisterCallback<PointerUpEvent>(OnPointerUp);
		base.target.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
		base.target.RegisterCallback<WheelEvent>(OnWheel);
	}

	protected override void UnregisterCallbacksFromTarget()
	{
		base.target.pickingMode = PickingMode.Ignore;
		base.target.UnregisterCallback<PointerDownEvent>(OnPointerDown);
		base.target.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
		base.target.UnregisterCallback<PointerUpEvent>(OnPointerUp);
		base.target.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
		base.target.UnregisterCallback<WheelEvent>(OnWheel);
	}

	private void StopDragging()
	{
		if (isDragging)
		{
			isDragging = false;
			base.target.ReleasePointer(pointerId);
		}
	}

	private void OnPointerDown(PointerDownEvent e)
	{
		if (CanStartManipulation(e))
		{
			isDragging = true;
			draggedPoints = Vector2.zero;
			lastPointerPosition = e.position;
			pointerId = e.pointerId;
			base.target.CapturePointer(pointerId);
			e.StopPropagation();
		}
	}

	private void OnPointerMove(PointerMoveEvent e)
	{
		if (isDragging)
		{
			Vector2 vector = e.position;
			draggedPoints += vector - lastPointerPosition;
			lastPointerPosition = vector;
		}
	}

	private void OnPointerUp(PointerUpEvent e)
	{
		if (CanStopManipulation(e))
		{
			StopDragging();
		}
	}

	private void OnPointerCaptureOut(PointerCaptureOutEvent e)
	{
		StopDragging();
	}

	private void OnWheel(WheelEvent e)
	{
		float p = 0f - Mathf.Clamp(e.delta.y, -1f, 1f);
		goalZoom = Mathf.Clamp(goalZoom * Mathf.Pow(1.15f, p), 0.75f, 2.5f);
		e.StopPropagation();
	}
}
