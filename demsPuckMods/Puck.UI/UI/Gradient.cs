using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Gradient : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private GradientDirection Direction;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Direction_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[1]
			{
				new UxmlAttributeNames("Direction", "direction", null)
			});
		}

		public override object CreateInstance()
		{
			return new Gradient();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Gradient gradient = (Gradient)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Direction_UxmlAttributeFlags))
			{
				gradient.Direction = Direction;
			}
		}
	}

	private const int EasingKeyCount = 8;

	private const int RadialSegmentCount = 48;

	private const int RadialVertexCount = 384;

	private const int RadialIndexCount = 2016;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<Color> FromColorProperty = new CustomStyleProperty<Color>("--gradient-from-color");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<Color> ToColorProperty = new CustomStyleProperty<Color>("--gradient-to-color");

	private GradientDirection direction;

	private Color fromColor = Color.clear;

	private Color toColor = Color.clear;

	private UnityEngine.Gradient gradient;

	[UxmlAttribute]
	public GradientDirection Direction
	{
		get
		{
			return direction;
		}
		set
		{
			if (direction != value)
			{
				direction = value;
				MarkDirtyRepaint();
			}
		}
	}

	public Gradient()
	{
		base.pickingMode = PickingMode.Ignore;
		base.generateVisualContent = Draw;
		RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
	}

	private static UnityEngine.Gradient CreateEasedGradient(Color startColor, Color endColor)
	{
		GradientColorKey[] array = new GradientColorKey[8];
		GradientAlphaKey[] array2 = new GradientAlphaKey[8];
		for (int i = 0; i < 8; i++)
		{
			float num = (float)i / 7f;
			Color col = Color.Lerp(startColor, endColor, Mathf.SmoothStep(0f, 1f, num));
			array[i] = new GradientColorKey(col, num);
			array2[i] = new GradientAlphaKey(col.a, num);
		}
		UnityEngine.Gradient obj = new UnityEngine.Gradient();
		obj.SetKeys(array, array2);
		return obj;
	}

	private static Vertex CreateVertex(Vector2 position, Color color)
	{
		return new Vertex
		{
			position = new Vector3(position.x, position.y, Vertex.nearZ),
			tint = color
		};
	}

	private static ushort GetRingVertexIndex(int ring, int segment)
	{
		return (ushort)(ring * 48 + segment % 48);
	}

	private Vector2 GetEnd(Rect rect)
	{
		if (Direction != GradientDirection.Horizontal)
		{
			return new Vector2(rect.xMin, rect.yMax);
		}
		return new Vector2(rect.xMax, rect.yMin);
	}

	private void Draw(MeshGenerationContext context)
	{
		Rect rect = base.paddingRect;
		if (gradient != null && !(rect.width <= 0f) && !(rect.height <= 0f))
		{
			if (Direction == GradientDirection.Radial)
			{
				DrawRadial(context, rect);
			}
			else
			{
				DrawLinear(context, rect);
			}
		}
	}

	private void DrawLinear(MeshGenerationContext context, Rect rect)
	{
		Painter2D painter2D = context.painter2D;
		painter2D.fillGradient = FillGradient.MakeLinearGradient(gradient, rect.min, GetEnd(rect));
		painter2D.BeginPath();
		painter2D.MoveTo(new Vector2(rect.xMin, rect.yMin));
		painter2D.LineTo(new Vector2(rect.xMax, rect.yMin));
		painter2D.LineTo(new Vector2(rect.xMax, rect.yMax));
		painter2D.LineTo(new Vector2(rect.xMin, rect.yMax));
		painter2D.ClosePath();
		painter2D.Fill();
	}

	private void DrawRadial(MeshGenerationContext context, Rect rect)
	{
		MeshWriteData meshWriteData = context.Allocate(384, 2016);
		Vector2 vector = rect.size * 0.5f;
		for (int i = 0; i < 8; i++)
		{
			float num = (float)i / 7f;
			Color color = gradient.Evaluate(num);
			for (int j = 0; j < 48; j++)
			{
				float f = (float)j * 2f * MathF.PI / 48f;
				Vector2 vector2 = new Vector2(Mathf.Cos(f) * vector.x, Mathf.Sin(f) * vector.y);
				meshWriteData.SetNextVertex(CreateVertex(rect.center + vector2 * num, color));
			}
		}
		for (int k = 1; k < 8; k++)
		{
			for (int l = 0; l < 48; l++)
			{
				meshWriteData.SetNextIndex(GetRingVertexIndex(k - 1, l));
				meshWriteData.SetNextIndex(GetRingVertexIndex(k, l));
				meshWriteData.SetNextIndex(GetRingVertexIndex(k, l + 1));
				meshWriteData.SetNextIndex(GetRingVertexIndex(k - 1, l));
				meshWriteData.SetNextIndex(GetRingVertexIndex(k, l + 1));
				meshWriteData.SetNextIndex(GetRingVertexIndex(k - 1, l + 1));
			}
		}
	}

	private void OnCustomStyleResolved(CustomStyleResolvedEvent e)
	{
		ICustomStyle obj = e.customStyle;
		obj.TryGetValue(FromColorProperty, out var value);
		obj.TryGetValue(ToColorProperty, out var value2);
		if (!(value == fromColor) || !(value2 == toColor))
		{
			fromColor = value;
			toColor = value2;
			gradient = CreateEasedGradient(fromColor, toColor);
			MarkDirtyRepaint();
		}
	}
}
