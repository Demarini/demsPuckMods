using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Marquee : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Text;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Text_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[1]
			{
				new UxmlAttributeNames("Text", "text", null)
			});
		}

		public override object CreateInstance()
		{
			return new Marquee();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Marquee marquee = (Marquee)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Text_UxmlAttributeFlags))
			{
				marquee.Text = Text;
			}
		}
	}

	private const float ScrollSpeed = 48f;

	private const float PauseSeconds = 2f;

	private readonly Label textLabel = new Label
	{
		name = "TextLabel",
		pickingMode = PickingMode.Ignore
	};

	private Tween scrollTween;

	[UxmlAttribute]
	public string Text
	{
		get
		{
			return textLabel.text;
		}
		set
		{
			if (!(textLabel.text == value))
			{
				textLabel.text = value;
				RestartScrolling();
			}
		}
	}

	public Marquee()
	{
		AddToClassList("marquee");
		base.pickingMode = PickingMode.Ignore;
		Add(textLabel);
		RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
	}

	private void RestartScrolling()
	{
		scrollTween?.Kill();
		SetScrollOffset(0f);
		bool num = base.panel != null && base.contentRect.width > 0f;
		float num2 = UIUtils.MeasureSingleLine(textLabel, Text).x - base.contentRect.width;
		if (num && num2 > 0f)
		{
			StartScrolling(num2);
		}
	}

	private void StartScrolling(float overflowWidth)
	{
		float num = overflowWidth / 48f;
		scrollTween = TweenUtils.RampHoldRamp(0f, overflowWidth, num, 2f, num, Ease.Linear, Ease.Linear, SetScrollOffset).PrependInterval(2f).SetLoops(-1)
			.SetClock(Clock.App);
	}

	private void SetScrollOffset(float offset)
	{
		textLabel.style.translate = new Translate(0f - offset, 0f);
	}

	private void OnGeometryChanged(GeometryChangedEvent e)
	{
		RestartScrolling();
	}

	private void OnDetachFromPanel(DetachFromPanelEvent e)
	{
		scrollTween?.Kill();
	}
}
