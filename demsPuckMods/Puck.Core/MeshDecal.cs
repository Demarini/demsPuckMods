using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MeshDecal : MonoBehaviour
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MeshDecal");

	[Header("References")]
	[SerializeField]
	private MeshRenderer target;

	[Header("Settings")]
	[SerializeReference]
	private DecalProjection projection = new PerimeterDecalProjection();

	[SerializeField]
	private List<Texture> textures = new List<Texture>();

	[SerializeField]
	[Min(0f)]
	private float gap;

	[SerializeField]
	[Min(1f)]
	private int stripHeight = 512;

	private MeshFilter meshFilter;

	private MeshRenderer meshRenderer;

	private Mesh mesh;

	private RenderTexture strip;

	public MeshRenderer Target => target;

	public DecalProjection Projection => projection;

	public IReadOnlyList<Texture> Textures => textures;

	public void Place(MeshRenderer newTarget, DecalProjection newProjection, IEnumerable<Texture> newTextures)
	{
		target = newTarget;
		projection = newProjection;
		SetTextures(newTextures);
	}

	public void SetTextures(IEnumerable<Texture> newTextures)
	{
		textures = new List<Texture>(newTextures);
		if (base.isActiveAndEnabled)
		{
			Build();
		}
	}

	private void Awake()
	{
		meshFilter = GetComponent<MeshFilter>();
		meshRenderer = GetComponent<MeshRenderer>();
	}

	private void OnEnable()
	{
		Build();
	}

	private void OnDisable()
	{
		Release();
	}

	private void Build()
	{
		Release();
		List<Texture> list = textures.FindAll((Texture texture2) => texture2 != null);
		if (list.Count == 0 || projection == null)
		{
			return;
		}
		if (target == null)
		{
			Logger.Warning(base.name + " has no target surface to place decals on");
			return;
		}
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
		{
			return;
		}
		MeshFilter component;
		Mesh mesh = (target.TryGetComponent<MeshFilter>(out component) ? component.sharedMesh : null);
		if (mesh == null || !mesh.isReadable || target.isPartOfStaticBatch)
		{
			Logger.Warning(base.name + " needs a readable target mesh that is not batching static");
			return;
		}
		DecalProjectionResult result = projection.Project(mesh);
		if (result.Size.x <= 0f || result.Size.y <= 0f)
		{
			Logger.Warning(base.name + " has no area on " + target.name + " to place decals on");
			return;
		}
		this.mesh = DecalUtils.CreateDecalMesh(mesh, result, base.transform.worldToLocalMatrix * target.transform.localToWorldMatrix);
		bool flag = result.Layout == DecalLayout.Wrap;
		int num;
		if (list.Count == 1)
		{
			num = ((!flag) ? 1 : 0);
			if (num != 0)
			{
				goto IL_018b;
			}
		}
		else
		{
			num = 0;
		}
		strip = DecalUtils.BuildStrip(list, stripHeight, gap, flag);
		goto IL_018b;
		IL_018b:
		Texture texture = ((num != 0) ? list[0] : strip);
		meshFilter.sharedMesh = this.mesh;
		MatchLightingOfTarget();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetTexture(DecalConstants.DECAL_MAP_ID, texture);
		materialPropertyBlock.SetVector(DecalConstants.DECAL_SCALE_OFFSET_ID, DecalUtils.CalculateScaleOffset(result, (float)texture.width / (float)texture.height));
		materialPropertyBlock.SetFloat(DecalConstants.DECAL_REPEAT_ID, flag ? 1f : 0f);
		meshRenderer.SetPropertyBlock(materialPropertyBlock);
	}

	private void MatchLightingOfTarget()
	{
		base.gameObject.layer = target.gameObject.layer;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = target.receiveShadows;
		meshRenderer.lightmapIndex = target.lightmapIndex;
		meshRenderer.lightmapScaleOffset = target.lightmapScaleOffset;
		meshRenderer.lightProbeUsage = target.lightProbeUsage;
		meshRenderer.probeAnchor = target.probeAnchor;
		meshRenderer.reflectionProbeUsage = target.reflectionProbeUsage;
		meshRenderer.renderingLayerMask = target.renderingLayerMask;
	}

	private void Release()
	{
		meshFilter.sharedMesh = null;
		meshRenderer.SetPropertyBlock(null);
		ObjectUtils.DestroyOwned(mesh);
		mesh = null;
		ObjectUtils.DestroyOwned(strip);
		strip = null;
	}
}
