using Linework.SoftOutline;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessing : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("References")]
	[SerializeField]
	private UniversalRenderPipelineAsset renderPipelineAsset;

	[SerializeField]
	private UniversalRendererData universalRendererData;

	[SerializeField]
	private SoftOutlineSettings puckOutlineSettings;

	private Volume volume;

	private void Awake()
	{
		eventListener.Subscribe<ShowPuckSilhouetteChanged>(OnShowPuckSilhouetteChanged);
		eventListener.Subscribe<ShowPuckOutlineChanged>(OnShowPuckOutlineChanged);
		eventListener.Subscribe<QualityChanged>(OnQualityChanged);
		eventListener.Subscribe<MotionBlurChanged>(OnMotionBlurChanged);
		volume = GetComponent<Volume>();
	}

	private void SetPuckSilhouette(bool enabled)
	{
		universalRendererData.rendererFeatures.Find((ScriptableRendererFeature x) => x.name == "Puck Silhouette").SetActive(enabled);
	}

	private void SetPuckOutline(bool enabled)
	{
		puckOutlineSettings.SetActive(enabled);
	}

	public void SetQuality(ApplicationQuality quality)
	{
		switch (quality)
		{
		case ApplicationQuality.Low:
			renderPipelineAsset.msaaSampleCount = 1;
			break;
		case ApplicationQuality.Medium:
			renderPipelineAsset.msaaSampleCount = 2;
			break;
		case ApplicationQuality.High:
			renderPipelineAsset.msaaSampleCount = 4;
			break;
		case ApplicationQuality.Ultra:
			renderPipelineAsset.msaaSampleCount = 8;
			break;
		}
	}

	private void SetMotionBlur(bool enabled)
	{
		if (volume.profile.TryGet<MotionBlur>(out var component))
		{
			component.active = enabled;
		}
	}

	private void Start()
	{
		SetPuckSilhouette(SettingsManager.ShowPuckSilhouette);
		SetPuckOutline(SettingsManager.ShowPuckOutline);
		SetQuality(SettingsManager.Quality);
		SetMotionBlur(SettingsManager.MotionBlur);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnShowPuckSilhouetteChanged(ShowPuckSilhouetteChanged message)
	{
		SetPuckSilhouette(message.NewValue);
	}

	private void OnShowPuckOutlineChanged(ShowPuckOutlineChanged message)
	{
		SetPuckOutline(message.NewValue);
	}

	private void OnQualityChanged(QualityChanged message)
	{
		SetQuality(message.NewValue);
	}

	private void OnMotionBlurChanged(MotionBlurChanged message)
	{
		SetMotionBlur(message.NewValue);
	}
}
