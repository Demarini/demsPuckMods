using System;
using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000373 RID: 883
public class MeshGhoster : MonoBehaviour
{
	// Token: 0x170004EF RID: 1263
	// (get) Token: 0x06001F07 RID: 7943 RVA: 0x00053B92 File Offset: 0x00051D92
	private Camera GhostCamera
	{
		get
		{
			if (this.ghostCamera == null || !this.ghostCamera.isActiveAndEnabled)
			{
				BaseCamera activeCamera = CameraManager.GetActiveCamera();
				this.ghostCamera = ((activeCamera != null) ? activeCamera.UnityCamera : null);
			}
			return this.ghostCamera;
		}
	}

	// Token: 0x06001F08 RID: 7944 RVA: 0x00053BCC File Offset: 0x00051DCC
	public void SetTransparency(float strength)
	{
		strength = Mathf.Clamp01(strength);
		if (this.strength == strength)
		{
			return;
		}
		if (strength > 0f && this.ghostMaterial == null)
		{
			MeshGhoster.Logger.Warning("'" + base.name + "' has no ghost material assigned — can't render the crease ghost.");
			return;
		}
		bool flag = this.strength > 0f;
		this.strength = strength;
		if (strength > 0f && !flag)
		{
			this.ApplyGhostMaterials();
		}
		if (strength <= 0f)
		{
			this.RestoreMaterials();
			return;
		}
		this.ApplyGhostStrength();
	}

	// Token: 0x06001F09 RID: 7945 RVA: 0x00053C5C File Offset: 0x00051E5C
	private void Update()
	{
		if (this.ghostInstances != null)
		{
			this.ApplyGhostTextAlpha();
		}
	}

	// Token: 0x06001F0A RID: 7946 RVA: 0x00053C6C File Offset: 0x00051E6C
	private void ApplyGhostMaterials()
	{
		if (this.ghostableRenderers == null)
		{
			this.ghostableRenderers = this.CollectGhostableRenderers();
			this.ghostableTexts = base.GetComponentsInChildren<TMP_Text>(true);
		}
		Shader shader = this.ghostMaterial.shader;
		this.ghostFadeNear = this.ghostMaterial.GetFloat(MeshGhoster.FadeNearId);
		this.ghostFadeFar = this.ghostMaterial.GetFloat(MeshGhoster.FadeFarId);
		this.ghostNearAlpha = this.ghostMaterial.GetFloat(MeshGhoster.NearAlphaId);
		this.ghostFarAlpha = this.ghostMaterial.GetFloat(MeshGhoster.FarAlphaId);
		this.ghostCameraFade = this.ghostMaterial.GetFloat(MeshGhoster.CameraFadeId);
		this.CaptureTextAlphas();
		this.preGhostMaterials = new Material[this.ghostableRenderers.Length][];
		this.ghostInstances = new Material[this.ghostableRenderers.Length][];
		for (int i = 0; i < this.ghostableRenderers.Length; i++)
		{
			Renderer renderer = this.ghostableRenderers[i];
			if (!(renderer == null))
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				this.preGhostMaterials[i] = sharedMaterials;
				Material[] array = new Material[sharedMaterials.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = this.BuildGhostInstance(sharedMaterials[j], shader);
				}
				renderer.sharedMaterials = array;
				this.ghostInstances[i] = array;
			}
		}
	}

	// Token: 0x06001F0B RID: 7947 RVA: 0x00053DB4 File Offset: 0x00051FB4
	private Renderer[] CollectGhostableRenderers()
	{
		Renderer[] componentsInChildren = base.GetComponentsInChildren<Renderer>(true);
		List<Renderer> list = new List<Renderer>(componentsInChildren.Length);
		foreach (Renderer renderer in componentsInChildren)
		{
			Shader shader = (renderer != null && renderer.sharedMaterial != null) ? renderer.sharedMaterial.shader : null;
			if (!(shader != null) || !shader.name.StartsWith("TextMeshPro"))
			{
				list.Add(renderer);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06001F0C RID: 7948 RVA: 0x00053E38 File Offset: 0x00052038
	private Material BuildGhostInstance(Material original, Shader ghostShader)
	{
		if (original == null)
		{
			return new Material(ghostShader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		if (original.shader != null && original.shader.name == "Custom/Depth")
		{
			return original;
		}
		Color color = original.color;
		Texture mainTexture = original.mainTexture;
		Vector2 mainTextureScale = original.mainTextureScale;
		Vector2 mainTextureOffset = original.mainTextureOffset;
		Texture texture = original.HasProperty(MeshGhoster.BumpMapId) ? original.GetTexture(MeshGhoster.BumpMapId) : null;
		Material material = new Material(original)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		material.shader = ghostShader;
		material.SetColor(MeshGhoster.BaseColorId, color);
		material.SetTexture(MeshGhoster.BaseMapId, mainTexture);
		material.SetTextureScale(MeshGhoster.BaseMapId, mainTextureScale);
		material.SetTextureOffset(MeshGhoster.BaseMapId, mainTextureOffset);
		if (texture != null)
		{
			material.SetTexture(MeshGhoster.BumpMapId, texture);
		}
		bool flag = (original.HasProperty(MeshGhoster.SurfaceId) && original.GetFloat(MeshGhoster.SurfaceId) >= 0.5f) || original.renderQueue >= 2501;
		material.SetFloat(MeshGhoster.BaseOpacityId, flag ? Mathf.Clamp01(color.a) : 1f);
		if (flag)
		{
			material.SetShaderPassEnabled("SRPDefaultUnlit", false);
		}
		material.SetFloat(MeshGhoster.FadeNearId, this.ghostFadeNear);
		material.SetFloat(MeshGhoster.FadeFarId, this.ghostFadeFar);
		material.SetFloat(MeshGhoster.NearAlphaId, this.ghostNearAlpha);
		material.SetFloat(MeshGhoster.FarAlphaId, this.ghostFarAlpha);
		material.SetFloat(MeshGhoster.CameraFadeId, this.ghostCameraFade);
		material.SetFloat(MeshGhoster.GhostFadeId, this.strength);
		return material;
	}

	// Token: 0x06001F0D RID: 7949 RVA: 0x00053FF8 File Offset: 0x000521F8
	private void ApplyGhostStrength()
	{
		if (this.ghostInstances == null)
		{
			return;
		}
		foreach (Material[] array2 in this.ghostInstances)
		{
			if (array2 != null)
			{
				foreach (Material material in array2)
				{
					if (material != null)
					{
						material.SetFloat(MeshGhoster.GhostFadeId, this.strength);
					}
				}
			}
		}
	}

	// Token: 0x06001F0E RID: 7950 RVA: 0x00054060 File Offset: 0x00052260
	private void ApplyGhostTextAlpha()
	{
		if (this.ghostableTexts == null)
		{
			return;
		}
		Camera camera = this.GhostCamera;
		Vector3 cameraPosition = (camera != null) ? camera.transform.position : Vector3.zero;
		foreach (TMP_Text tmp_Text in this.ghostableTexts)
		{
			if (!(tmp_Text == null))
			{
				tmp_Text.alpha = ((camera != null) ? this.GhostAlphaAt(tmp_Text.transform.position, cameraPosition) : Mathf.Lerp(1f, this.ghostFarAlpha, this.strength));
			}
		}
	}

	// Token: 0x06001F0F RID: 7951 RVA: 0x000540F8 File Offset: 0x000522F8
	private float GhostAlphaAt(Vector3 worldPosition, Vector3 cameraPosition)
	{
		float value = Vector3.Distance(worldPosition, cameraPosition);
		float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(this.ghostFadeNear, this.ghostFadeFar, value));
		float b = Mathf.Lerp(this.ghostNearAlpha, this.ghostFarAlpha, t);
		float b2 = Mathf.Lerp(this.ghostFarAlpha, b, this.ghostCameraFade);
		return Mathf.Lerp(1f, b2, this.strength);
	}

	// Token: 0x06001F10 RID: 7952 RVA: 0x00054168 File Offset: 0x00052368
	private void CaptureTextAlphas()
	{
		if (this.ghostableTexts == null)
		{
			return;
		}
		this.preGhostTextAlphas = new float[this.ghostableTexts.Length];
		for (int i = 0; i < this.ghostableTexts.Length; i++)
		{
			this.preGhostTextAlphas[i] = ((this.ghostableTexts[i] != null) ? this.ghostableTexts[i].alpha : 1f);
		}
	}

	// Token: 0x06001F11 RID: 7953 RVA: 0x000541D0 File Offset: 0x000523D0
	private void RestoreMaterials()
	{
		this.strength = 0f;
		if (this.ghostInstances == null)
		{
			return;
		}
		for (int i = 0; i < this.ghostableRenderers.Length; i++)
		{
			Renderer renderer = this.ghostableRenderers[i];
			if (renderer != null && this.preGhostMaterials[i] != null)
			{
				renderer.sharedMaterials = this.preGhostMaterials[i];
			}
			if (this.ghostInstances[i] != null)
			{
				for (int j = 0; j < this.ghostInstances[i].Length; j++)
				{
					Material material = this.ghostInstances[i][j];
					if (material != null && material != this.preGhostMaterials[i][j])
					{
						Object.Destroy(material);
					}
				}
			}
		}
		if (this.ghostableTexts != null && this.preGhostTextAlphas != null)
		{
			for (int k = 0; k < this.ghostableTexts.Length; k++)
			{
				if (this.ghostableTexts[k] != null)
				{
					this.ghostableTexts[k].alpha = this.preGhostTextAlphas[k];
				}
			}
		}
		this.preGhostMaterials = null;
		this.ghostInstances = null;
		this.preGhostTextAlphas = null;
	}

	// Token: 0x04000BC5 RID: 3013
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("MeshGhoster");

	// Token: 0x04000BC6 RID: 3014
	private static readonly int GhostFadeId = Shader.PropertyToID("_GhostFade");

	// Token: 0x04000BC7 RID: 3015
	private static readonly int CameraFadeId = Shader.PropertyToID("_CameraFade");

	// Token: 0x04000BC8 RID: 3016
	private static readonly int FadeNearId = Shader.PropertyToID("_FadeNear");

	// Token: 0x04000BC9 RID: 3017
	private static readonly int FadeFarId = Shader.PropertyToID("_FadeFar");

	// Token: 0x04000BCA RID: 3018
	private static readonly int NearAlphaId = Shader.PropertyToID("_NearAlpha");

	// Token: 0x04000BCB RID: 3019
	private static readonly int FarAlphaId = Shader.PropertyToID("_FarAlpha");

	// Token: 0x04000BCC RID: 3020
	private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

	// Token: 0x04000BCD RID: 3021
	private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

	// Token: 0x04000BCE RID: 3022
	private static readonly int BumpMapId = Shader.PropertyToID("_BumpMap");

	// Token: 0x04000BCF RID: 3023
	private static readonly int BaseOpacityId = Shader.PropertyToID("_BaseOpacity");

	// Token: 0x04000BD0 RID: 3024
	private static readonly int SurfaceId = Shader.PropertyToID("_Surface");

	// Token: 0x04000BD1 RID: 3025
	private const string DepthShaderName = "Custom/Depth";

	// Token: 0x04000BD2 RID: 3026
	[Header("References")]
	[SerializeField]
	private Material ghostMaterial;

	// Token: 0x04000BD3 RID: 3027
	private Renderer[] ghostableRenderers;

	// Token: 0x04000BD4 RID: 3028
	private TMP_Text[] ghostableTexts;

	// Token: 0x04000BD5 RID: 3029
	private Material[][] preGhostMaterials;

	// Token: 0x04000BD6 RID: 3030
	private Material[][] ghostInstances;

	// Token: 0x04000BD7 RID: 3031
	private float[] preGhostTextAlphas;

	// Token: 0x04000BD8 RID: 3032
	private float ghostFadeNear;

	// Token: 0x04000BD9 RID: 3033
	private float ghostFadeFar;

	// Token: 0x04000BDA RID: 3034
	private float ghostNearAlpha;

	// Token: 0x04000BDB RID: 3035
	private float ghostFarAlpha;

	// Token: 0x04000BDC RID: 3036
	private float ghostCameraFade;

	// Token: 0x04000BDD RID: 3037
	private float strength;

	// Token: 0x04000BDE RID: 3038
	private Camera ghostCamera;
}
