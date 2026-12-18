using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class StringLights : MonoBehaviour
{
	private const int MaxPatternColors = 8;

	private const float MinPatternSeconds = 0.1f;

	private const float PatternFadeSeconds = 0.5f;

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("StringLights");

	private static readonly int PatternCount = Enum.GetValues(typeof(StringLightPattern)).Length;

	private static readonly Color Blue = new Color(0.12f, 0.35f, 1f);

	private static readonly Color Red = new Color(1f, 0.08f, 0.05f);

	private static readonly Color Green = new Color(0.1f, 0.85f, 0.2f);

	private static readonly Color Yellow = new Color(1f, 0.78f, 0.1f);

	[Header("References")]
	[SerializeField]
	private MeshRenderer meshRenderer;

	[Header("Settings")]
	[SerializeField]
	[Min(0.1f)]
	private float patternSeconds = 60f;

	[SerializeField]
	private List<Color> colorPattern = new List<Color> { Blue, Red, Green, Yellow };

	private MaterialPropertyBlock propertyBlock;

	private double cycleStartTime;

	private StringLightPattern firstPattern;

	public StringLightPattern Pattern { get; private set; }

	public IReadOnlyList<Color> ColorPattern => colorPattern;

	public MeshRenderer MeshRenderer => meshRenderer;

	public float PatternSeconds
	{
		get
		{
			return patternSeconds;
		}
		set
		{
			patternSeconds = Mathf.Max(value, 0.1f);
			cycleStartTime = Time.timeAsDouble;
		}
	}

	private MaterialPropertyBlock PropertyBlock => propertyBlock ?? (propertyBlock = new MaterialPropertyBlock());

	private void Awake()
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			base.enabled = false;
			return;
		}
		cycleStartTime = Time.timeAsDouble - (double)UnityEngine.Random.Range(0f, patternSeconds);
		firstPattern = (StringLightPattern)UnityEngine.Random.Range(0, PatternCount);
		Pattern = firstPattern;
		if (colorPattern.Count == 0 || colorPattern.Count > 8)
		{
			Logger.Error($"{base.name} has {colorPattern.Count} pattern colors, which must be 1 to {8}, lighting the bulbs in the colors that fit");
		}
		ApplyColorPattern();
	}

	private void Update()
	{
		double num = Time.timeAsDouble - cycleStartTime;
		long num2 = (long)(num / (double)patternSeconds);
		float num3 = (float)(num - (double)((float)num2 * patternSeconds));
		float num4 = Mathf.Min(num3, patternSeconds - num3);
		Pattern = (StringLightPattern)(((long)firstPattern + num2) % PatternCount);
		PropertyBlock.SetFloat(HolidayConstants.STRING_LIGHT_PATTERN_ID, (float)Pattern);
		PropertyBlock.SetFloat(HolidayConstants.STRING_LIGHT_PATTERN_TIME_ID, num3);
		PropertyBlock.SetFloat(HolidayConstants.STRING_LIGHT_PATTERN_FADE_ID, Mathf.SmoothStep(1f, 0f, num4 / 0.5f));
		MeshRenderer.SetPropertyBlock(PropertyBlock);
	}

	private void ApplyColorPattern()
	{
		Vector4[] array = new Vector4[8];
		int num = Mathf.Min(colorPattern.Count, 8);
		for (int i = 0; i < num; i++)
		{
			array[i] = colorPattern[i].linear;
		}
		PropertyBlock.SetVectorArray(HolidayConstants.STRING_LIGHT_BULB_COLORS_ID, array);
		PropertyBlock.SetFloat(HolidayConstants.STRING_LIGHT_BULB_COLOR_COUNT_ID, num);
		MeshRenderer.SetPropertyBlock(PropertyBlock);
	}
}
