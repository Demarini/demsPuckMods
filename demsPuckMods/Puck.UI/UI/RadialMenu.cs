using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class RadialMenu : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private float DeadZone;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags DeadZone_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[1]
			{
				new UxmlAttributeNames("DeadZone", "dead-zone", null)
			});
		}

		public override object CreateInstance()
		{
			return new RadialMenu();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			RadialMenu radialMenu = (RadialMenu)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(DeadZone_UxmlAttributeFlags))
			{
				radialMenu.DeadZone = DeadZone;
			}
		}
	}

	private const string SlotClass = "slot";

	private const string HoveredClass = "hovered";

	private const float FullTurn = 360f;

	private const float ClockToPainterDegrees = -90f;

	[NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<Color> FillColorProperty = new CustomStyleProperty<Color>("--radial-menu-fill-color");

	[NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<Color> HoveredColorProperty = new CustomStyleProperty<Color>("--radial-menu-hovered-color");

	[NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<float> GapProperty = new CustomStyleProperty<float>("--radial-menu-gap");

	private readonly VisualElement wedges = new VisualElement
	{
		name = "Wedges",
		pickingMode = PickingMode.Ignore
	};

	private readonly VisualElement slots = new VisualElement
	{
		name = "Slots",
		pickingMode = PickingMode.Ignore
	};

	private int hoveredIndex = -1;

	private float deadZone = 0.25f;

	private Color fillColor = Color.gray;

	private Color hoveredColor = Color.white;

	private float gap;

	public override VisualElement contentContainer => slots;

	public int Count => slots.childCount;

	[UxmlAttribute]
	public float DeadZone
	{
		get
		{
			return deadZone;
		}
		set
		{
			float b = Mathf.Clamp01(value);
			if (!Mathf.Approximately(deadZone, b))
			{
				deadZone = b;
				Arrange();
			}
		}
	}

	public int HoveredIndex
	{
		get
		{
			return hoveredIndex;
		}
		set
		{
			if (hoveredIndex != value)
			{
				hoveredIndex = value;
				PaintHovered();
			}
		}
	}

	public RadialMenu()
	{
		AddToClassList("radialMenu");
		base.pickingMode = PickingMode.Ignore;
		this.AddManipulator(new EffectLayers(new VisualElement
		{
			name = "Blur",
			pickingMode = PickingMode.Ignore
		}));
		base.hierarchy.Add(wedges);
		base.hierarchy.Add(slots);
		wedges.generateVisualContent = Draw;
		RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
		RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		slots.RegisterCallback<ChildAddedEvent>(OnSlotAdded);
		slots.RegisterCallback<ChildRemovedEvent>(OnSlotRemoved);
	}

	public int GetSliceAt(Vector2 panelPosition)
	{
		int count = Count;
		Vector2 vector = this.WorldToLocal(panelPosition) - GetCenter();
		float radius = GetRadius();
		if (count == 0 || radius <= 0f || vector.magnitude < deadZone * radius)
		{
			return -1;
		}
		return Mathf.Min(Mathf.FloorToInt(Mathf.Repeat(Mathf.Atan2(vector.x, 0f - vector.y) * 57.29578f, 360f) / (360f / (float)count)), count - 1);
	}

	private Vector2 GetCenter()
	{
		return new Vector2(base.layout.width * 0.5f, base.layout.height * 0.5f);
	}

	private float GetRadius()
	{
		return Mathf.Min(base.layout.width, base.layout.height) * 0.5f;
	}

	private void Arrange()
	{
		int count = Count;
		Vector2 center = GetCenter();
		float num = GetRadius() * (deadZone + 1f) * 0.5f;
		for (int i = 0; i < count; i++)
		{
			Vector2 vector = center + GetDirection(((float)i + 0.5f) * 360f / (float)count) * num;
			slots[i].AddToClassList("slot");
			slots[i].style.left = vector.x;
			slots[i].style.top = vector.y;
		}
		PaintHovered();
	}

	private static Vector2 GetDirection(float clockDegrees)
	{
		float f = clockDegrees * (MathF.PI / 180f);
		return new Vector2(Mathf.Sin(f), 0f - Mathf.Cos(f));
	}

	private void PaintHovered()
	{
		for (int i = 0; i < slots.childCount; i++)
		{
			slots[i].EnableInClassList("hovered", i == hoveredIndex);
		}
		wedges.MarkDirtyRepaint();
	}

	private void Draw(MeshGenerationContext context)
	{
		float radius = GetRadius();
		float num = radius * deadZone - gap * 0.5f;
		float num2 = num + gap;
		if (!(radius <= num2))
		{
			Painter2D painter2D = context.painter2D;
			Vector2 center = GetCenter();
			int count = Count;
			if (num > 0f)
			{
				UIUtils.FillCircle(painter2D, center, num, fillColor);
			}
			for (int i = 0; i < count; i++)
			{
				DrawSlice(painter2D, center, radius, num2, i, count, (i == hoveredIndex) ? hoveredColor : fillColor);
			}
		}
	}

	private void DrawSlice(Painter2D painter, Vector2 center, float radius, float innerRadius, int index, int count, Color color)
	{
		painter.fillColor = color;
		painter.BeginPath();
		if (count == 1)
		{
			painter.Arc(center, radius, ToAngle(0f), ToAngle(360f));
			painter.Arc(center, innerRadius, ToAngle(360f), ToAngle(0f), ArcDirection.CounterClockwise);
		}
		else
		{
			float num = (float)index * 360f / (float)count;
			float num2 = (float)(index + 1) * 360f / (float)count;
			float gapInset = GetGapInset(radius);
			float gapInset2 = GetGapInset(innerRadius);
			painter.Arc(center, radius, ToAngle(num + gapInset), ToAngle(num2 - gapInset));
			painter.Arc(center, innerRadius, ToAngle(num2 - gapInset2), ToAngle(num + gapInset2), ArcDirection.CounterClockwise);
		}
		painter.ClosePath();
		painter.Fill();
	}

	private float GetGapInset(float radius)
	{
		return Mathf.Asin(Mathf.Clamp01(gap * 0.5f / radius)) * 57.29578f;
	}

	private static Angle ToAngle(float clockDegrees)
	{
		return new Angle(clockDegrees + -90f, AngleUnit.Degree);
	}

	private void OnGeometryChanged(GeometryChangedEvent e)
	{
		Arrange();
	}

	private void OnSlotAdded(ChildAddedEvent e)
	{
		Arrange();
	}

	private void OnSlotRemoved(ChildRemovedEvent e)
	{
		Arrange();
	}

	private void OnCustomStyleResolved(CustomStyleResolvedEvent e)
	{
		ICustomStyle obj = e.customStyle;
		if (obj.TryGetValue(FillColorProperty, out var value))
		{
			fillColor = value;
		}
		if (obj.TryGetValue(HoveredColorProperty, out var value2))
		{
			hoveredColor = value2;
		}
		if (obj.TryGetValue(GapProperty, out var value3))
		{
			gap = value3;
		}
		wedges.MarkDirtyRepaint();
	}
}
