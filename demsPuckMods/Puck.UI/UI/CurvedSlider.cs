using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class CurvedSlider : Slider
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : Slider.UxmlSerializedData
	{
		[SerializeField]
		private string ValueLabel;

		[SerializeField]
		private string CeilingLabel;

		[SerializeField]
		private string ZeroLabel;

		[SerializeField]
		private string Unit;

		[SerializeField]
		private int Floor;

		[SerializeField]
		private int KneeValue;

		[SerializeField]
		private float KneePosition;

		[SerializeField]
		private int Ceiling;

		[SerializeField]
		private bool TrackGradient;

		[SerializeField]
		private bool ReverseTrackGradient;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ValueLabel_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags CeilingLabel_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ZeroLabel_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Unit_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Floor_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags KneeValue_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags KneePosition_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Ceiling_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags TrackGradient_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ReverseTrackGradient_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[10]
			{
				new UxmlAttributeNames("Floor", "floor", null),
				new UxmlAttributeNames("KneeValue", "knee-value", null),
				new UxmlAttributeNames("KneePosition", "knee-position", null),
				new UxmlAttributeNames("Ceiling", "ceiling", null),
				new UxmlAttributeNames("ValueLabel", "value-label", null),
				new UxmlAttributeNames("CeilingLabel", "ceiling-label", null),
				new UxmlAttributeNames("ZeroLabel", "zero-label", null),
				new UxmlAttributeNames("Unit", "unit", null),
				new UxmlAttributeNames("TrackGradient", "track-gradient", null),
				new UxmlAttributeNames("ReverseTrackGradient", "reverse-track-gradient", null)
			});
		}

		public override object CreateInstance()
		{
			return new CurvedSlider();
		}

		public override void Deserialize(object obj)
		{
			((BaseSlider<float>.UxmlSerializedData)this).Deserialize(obj);
			CurvedSlider curvedSlider = (CurvedSlider)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Floor_UxmlAttributeFlags))
			{
				curvedSlider.Floor = Floor;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(KneeValue_UxmlAttributeFlags))
			{
				curvedSlider.KneeValue = KneeValue;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(KneePosition_UxmlAttributeFlags))
			{
				curvedSlider.KneePosition = KneePosition;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Ceiling_UxmlAttributeFlags))
			{
				curvedSlider.Ceiling = Ceiling;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ValueLabel_UxmlAttributeFlags))
			{
				curvedSlider.ValueLabel = ValueLabel;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(CeilingLabel_UxmlAttributeFlags))
			{
				curvedSlider.CeilingLabel = CeilingLabel;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ZeroLabel_UxmlAttributeFlags))
			{
				curvedSlider.ZeroLabel = ZeroLabel;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Unit_UxmlAttributeFlags))
			{
				curvedSlider.Unit = Unit;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(TrackGradient_UxmlAttributeFlags))
			{
				curvedSlider.TrackGradient = TrackGradient;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ReverseTrackGradient_UxmlAttributeFlags))
			{
				curvedSlider.ReverseTrackGradient = ReverseTrackGradient;
			}
		}
	}

	private readonly TextField inputField;

	private Texture2D gradientTexture;

	private int floor;

	private int kneeValue = 150;

	private float kneePosition = 0.65f;

	private int ceiling = 100;

	private string valueLabel = "";

	private string ceilingLabel = "";

	private string zeroLabel = "";

	private string unit = "";

	private bool trackGradient;

	private bool reverseTrackGradient;

	public Action<int> MappedValueChanged;

	[UxmlAttribute]
	public int Floor
	{
		get
		{
			return floor;
		}
		set
		{
			floor = value;
			UpdateDisplay();
		}
	}

	[UxmlAttribute]
	public int KneeValue
	{
		get
		{
			return kneeValue;
		}
		set
		{
			kneeValue = value;
			UpdateDisplay();
		}
	}

	[UxmlAttribute]
	public float KneePosition
	{
		get
		{
			return kneePosition;
		}
		set
		{
			kneePosition = Mathf.Clamp(value, 0.01f, 0.99f);
			UpdateDisplay();
		}
	}

	[UxmlAttribute]
	public int Ceiling
	{
		get
		{
			return ceiling;
		}
		set
		{
			ceiling = value;
			UpdateDisplay();
		}
	}

	[UxmlAttribute]
	public string ValueLabel
	{
		get
		{
			return valueLabel;
		}
		set
		{
			valueLabel = value;
			UpdateDisplay();
		}
	}

	[UxmlAttribute]
	public string CeilingLabel
	{
		get
		{
			return ceilingLabel;
		}
		set
		{
			ceilingLabel = value;
			UpdateDisplay();
		}
	}

	[UxmlAttribute]
	public string ZeroLabel
	{
		get
		{
			return zeroLabel;
		}
		set
		{
			zeroLabel = value;
			UpdateDisplay();
		}
	}

	[UxmlAttribute]
	public string Unit
	{
		get
		{
			return unit;
		}
		set
		{
			unit = value;
			UpdateDisplay();
		}
	}

	[UxmlAttribute]
	public bool TrackGradient
	{
		get
		{
			return trackGradient;
		}
		set
		{
			trackGradient = value;
			ApplyTrackGradient();
		}
	}

	[UxmlAttribute]
	public bool ReverseTrackGradient
	{
		get
		{
			return reverseTrackGradient;
		}
		set
		{
			reverseTrackGradient = value;
			if (gradientTexture != null)
			{
				FillGradient(gradientTexture, reverseTrackGradient);
			}
		}
	}

	public int MappedValue
	{
		get
		{
			return SliderToValue(value);
		}
		set
		{
			this.value = ValueToSlider(value);
		}
	}

	public CurvedSlider()
	{
		base.lowValue = 0f;
		base.highValue = 1f;
		showInputField = false;
		inputField = new TextField
		{
			isDelayed = true
		};
		inputField.RegisterValueChangedCallback(OnInputFieldChanged);
		this.Q(null, "unity-base-field__input").Add(inputField);
		this.RegisterValueChangedCallback(OnValueChanged);
	}

	public void SetMappedValueWithoutNotify(int mappedValue)
	{
		SetValueWithoutNotify(ValueToSlider(mappedValue));
		UpdateDisplay();
	}

	private int SliderToValue(float sliderValue)
	{
		if (sliderValue >= 1f)
		{
			if (!string.IsNullOrEmpty(ceilingLabel))
			{
				return int.MaxValue;
			}
			return ceiling;
		}
		if (sliderValue <= kneePosition)
		{
			return Mathf.RoundToInt((float)floor + (float)(kneeValue - floor) * (sliderValue / kneePosition));
		}
		float num = (sliderValue - kneePosition) / (1f - kneePosition);
		return Mathf.RoundToInt((float)kneeValue + (float)(ceiling - kneeValue) * num);
	}

	private float ValueToSlider(int mappedValue)
	{
		if (mappedValue >= ceiling)
		{
			return 1f;
		}
		if (mappedValue <= floor)
		{
			return 0f;
		}
		if (mappedValue <= kneeValue)
		{
			return kneePosition * ((float)(mappedValue - floor) / (float)(kneeValue - floor));
		}
		float num = (float)(mappedValue - kneeValue) / (float)(ceiling - kneeValue);
		return kneePosition + (1f - kneePosition) * num;
	}

	private void ApplyTrackGradient()
	{
		VisualElement visualElement = this.Q(null, "unity-base-slider__drag-container");
		if (visualElement == null)
		{
			return;
		}
		if (!trackGradient)
		{
			visualElement.style.backgroundImage = StyleKeyword.Null;
			return;
		}
		if ((object)gradientTexture == null)
		{
			gradientTexture = BuildGradientTexture(reverseTrackGradient);
		}
		visualElement.style.backgroundImage = Background.FromTexture2D(gradientTexture);
	}

	private static Texture2D BuildGradientTexture(bool isReversed)
	{
		Texture2D obj = new Texture2D(256, 1, TextureFormat.RGBA32, mipChain: false)
		{
			name = "CurvedSliderTrackGradient",
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear,
			hideFlags = HideFlags.HideAndDontSave
		};
		FillGradient(obj, isReversed);
		return obj;
	}

	private static void FillGradient(Texture2D texture, bool isReversed)
	{
		Color a = new Color(0.33f, 0.5f, 0.33f);
		Color color = new Color(0.55f, 0.5f, 0.28f);
		Color b = new Color(0.55f, 0.3f, 0.3f);
		for (int i = 0; i < texture.width; i++)
		{
			float num = (float)i / (float)(texture.width - 1);
			if (isReversed)
			{
				num = 1f - num;
			}
			Color color2 = ((num < 0.5f) ? Color.Lerp(a, color, num * 2f) : Color.Lerp(color, b, (num - 0.5f) * 2f));
			texture.SetPixel(i, 0, color2);
		}
		texture.Apply();
	}

	private void UpdateDisplay()
	{
		((AbstractBaseField)this).label = valueLabel;
		int num = SliderToValue(value);
		string valueWithoutNotify = ((num == int.MaxValue) ? ceilingLabel : ((num == 0 && !string.IsNullOrEmpty(zeroLabel)) ? zeroLabel : (string.IsNullOrEmpty(unit) ? $"{num}" : string.Format("{0}{1}{2}", num, "\u00a0", unit))));
		inputField.SetValueWithoutNotify(valueWithoutNotify);
	}

	private void OnValueChanged(ChangeEvent<float> changeEvent)
	{
		UpdateDisplay();
		MappedValueChanged?.Invoke(SliderToValue(changeEvent.newValue));
	}

	private void OnInputFieldChanged(ChangeEvent<string> changeEvent)
	{
		string text = changeEvent.newValue.Trim();
		int parsed;
		if (MeansNoLimit(text))
		{
			MappedValue = ceiling;
		}
		else if (IsLabel(text, zeroLabel))
		{
			MappedValue = 0;
		}
		else if (TryParseDigits(text, out parsed))
		{
			MappedValue = Mathf.Clamp(parsed, floor, ceiling);
		}
		UpdateDisplay();
	}

	private bool MeansNoLimit(string text)
	{
		if (text.Length != 0)
		{
			return IsLabel(text, ceilingLabel);
		}
		return true;
	}

	private static bool IsLabel(string text, string valueLabel)
	{
		if (!string.IsNullOrEmpty(valueLabel))
		{
			return string.Equals(text, valueLabel, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool TryParseDigits(string text, out int parsed)
	{
		return int.TryParse(new string(text.Where(char.IsDigit).ToArray()), out parsed);
	}
}
