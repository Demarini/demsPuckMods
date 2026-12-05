using System;
using Linework.SoftOutline;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x020001BA RID: 442
public class PostProcessing : MonoBehaviour
{
	// Token: 0x06000CED RID: 3309 RVA: 0x0001BD00 File Offset: 0x00019F00
	private void Awake()
	{
		this.eventListener.Subscribe<ShowPuckSilhouetteChanged>(new Action<ShowPuckSilhouetteChanged>(this.OnShowPuckSilhouetteChanged));
		this.eventListener.Subscribe<ShowPuckOutlineChanged>(new Action<ShowPuckOutlineChanged>(this.OnShowPuckOutlineChanged));
		this.eventListener.Subscribe<QualityChanged>(new Action<QualityChanged>(this.OnQualityChanged));
		this.eventListener.Subscribe<MotionBlurChanged>(new Action<MotionBlurChanged>(this.OnMotionBlurChanged));
		this.volume = base.GetComponent<Volume>();
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x0001BD75 File Offset: 0x00019F75
	private void SetPuckSilhouette(bool enabled)
	{
		this.universalRendererData.rendererFeatures.Find((ScriptableRendererFeature x) => x.name == "Puck Silhouette").SetActive(enabled);
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x0001BDAC File Offset: 0x00019FAC
	private void SetPuckOutline(bool enabled)
	{
		this.puckOutlineSettings.SetActive(enabled);
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x0001BDBC File Offset: 0x00019FBC
	public void SetQuality(ApplicationQuality quality)
	{
		switch (quality)
		{
		case ApplicationQuality.Low:
			this.renderPipelineAsset.msaaSampleCount = 1;
			return;
		case ApplicationQuality.Medium:
			this.renderPipelineAsset.msaaSampleCount = 2;
			return;
		case ApplicationQuality.High:
			this.renderPipelineAsset.msaaSampleCount = 4;
			return;
		case ApplicationQuality.Ultra:
			this.renderPipelineAsset.msaaSampleCount = 8;
			return;
		default:
			return;
		}
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x0001BE14 File Offset: 0x0001A014
	private void SetMotionBlur(bool enabled)
	{
		MotionBlur motionBlur;
		if (this.volume.profile.TryGet<MotionBlur>(out motionBlur))
		{
			motionBlur.active = enabled;
		}
	}

	// Token: 0x06000CF2 RID: 3314 RVA: 0x0001BE3C File Offset: 0x0001A03C
	private void Start()
	{
		this.SetPuckSilhouette(SettingsManager.ShowPuckSilhouette);
		this.SetPuckOutline(SettingsManager.ShowPuckOutline);
		this.SetQuality(SettingsManager.Quality);
		this.SetMotionBlur(SettingsManager.MotionBlur);
	}

	// Token: 0x06000CF3 RID: 3315 RVA: 0x0001BE6A File Offset: 0x0001A06A
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06000CF4 RID: 3316 RVA: 0x0001BE77 File Offset: 0x0001A077
	private void OnShowPuckSilhouetteChanged(ShowPuckSilhouetteChanged message)
	{
		this.SetPuckSilhouette(message.NewValue);
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x0001BE86 File Offset: 0x0001A086
	private void OnShowPuckOutlineChanged(ShowPuckOutlineChanged message)
	{
		this.SetPuckOutline(message.NewValue);
	}

	// Token: 0x06000CF6 RID: 3318 RVA: 0x0001BE95 File Offset: 0x0001A095
	private void OnQualityChanged(QualityChanged message)
	{
		this.SetQuality(message.NewValue);
	}

	// Token: 0x06000CF7 RID: 3319 RVA: 0x0001BEA4 File Offset: 0x0001A0A4
	private void OnMotionBlurChanged(MotionBlurChanged message)
	{
		this.SetMotionBlur(message.NewValue);
	}

	// Token: 0x04000475 RID: 1141
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000476 RID: 1142
	[Header("References")]
	[SerializeField]
	private UniversalRenderPipelineAsset renderPipelineAsset;

	// Token: 0x04000477 RID: 1143
	[SerializeField]
	private UniversalRendererData universalRendererData;

	// Token: 0x04000478 RID: 1144
	[SerializeField]
	private SoftOutlineSettings puckOutlineSettings;

	// Token: 0x04000479 RID: 1145
	private Volume volume;
}
