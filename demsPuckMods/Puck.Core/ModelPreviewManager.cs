using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class ModelPreviewManager
{
	private readonly record struct Model(GameObject GameObject, Bounds Bounds, float TurnRadius);

	private const string LayerName = "Preview";

	private const float FramePadding = 1.05f;

	private const float KeyLightIntensity = 1.4f;

	private const float FillLightIntensity = 0.5f;

	private static readonly Vector3 StagePosition = new Vector3(0f, -1000f, 0f);

	private static readonly Quaternion KeyLightRotation = Quaternion.Euler(40f, -60f, 0f);

	private static readonly Quaternion FillLightRotation = Quaternion.Euler(20f, 90f, 0f);

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ModelPreviewManager");

	[NoAutoStaticsCleanup]
	private static readonly Dictionary<GameObject, Model> models = new Dictionary<GameObject, Model>();

	[NoAutoStaticsCleanup]
	private static GameObject stage;

	[NoAutoStaticsCleanup]
	private static Camera camera;

	[NoAutoStaticsCleanup]
	private static Light keyLight;

	[NoAutoStaticsCleanup]
	private static Light fillLight;

	public static void Dispose()
	{
		ObjectUtils.DestroyOwned(stage);
		models.Clear();
		stage = null;
		camera = null;
		keyLight = null;
		fillLight = null;
	}

	public static bool Render(GameObject prefab, ModelPreviewPose pose, ModelPreviewLens lens, RenderTexture target)
	{
		if (!prefab || !target || (!stage && !TryBuildStage()))
		{
			return false;
		}
		Model model = GetModel(prefab);
		model.GameObject.SetActive(value: true);
		keyLight.enabled = true;
		fillLight.enabled = true;
		Frame(model, pose, lens, (float)target.width / (float)target.height);
		TurnLights(pose.Yaw);
		UniversalRenderPipeline.SingleCameraRequest data = new UniversalRenderPipeline.SingleCameraRequest
		{
			destination = target
		};
		bool num = RenderPipeline.SupportsRenderRequest(camera, data);
		if (num)
		{
			RenderPipeline.SubmitRenderRequest(camera, data);
		}
		keyLight.enabled = false;
		fillLight.enabled = false;
		model.GameObject.SetActive(value: false);
		return num;
	}

	public static T CreateSource<T>(T prefab) where T : Component
	{
		T val = Object.Instantiate(prefab, StagePosition, Quaternion.identity);
		Renderer[] componentsInChildren = val.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].forceRenderingOff = true;
		}
		return val;
	}

	public static void DestroySource(Component source)
	{
		if (models.Remove(source.gameObject, out var value))
		{
			ObjectUtils.DestroyOwned(value.GameObject);
		}
		ObjectUtils.DestroyOwned(source.gameObject);
	}

	private static bool TryBuildStage()
	{
		int num = LayerMask.NameToLayer("Preview");
		if (num < 0)
		{
			Logger.Error("No Preview layer to render model previews on");
			return false;
		}
		stage = new GameObject("Model Preview Stage")
		{
			layer = num
		};
		stage.transform.position = StagePosition;
		Object.DontDestroyOnLoad(stage);
		camera = new GameObject("Camera").AddComponent<Camera>();
		camera.transform.SetParent(stage.transform, worldPositionStays: false);
		camera.enabled = false;
		camera.cullingMask = 1 << num;
		camera.clearFlags = CameraClearFlags.Color;
		camera.backgroundColor = Color.clear;
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
		universalAdditionalCameraData.renderPostProcessing = false;
		universalAdditionalCameraData.renderShadows = false;
		universalAdditionalCameraData.requiresDepthTexture = true;
		keyLight = CreateLight("Key Light", 1.4f, num);
		fillLight = CreateLight("Fill Light", 0.5f, num);
		return true;
	}

	private static Light CreateLight(string name, float intensity, int layer)
	{
		Light light = new GameObject(name).AddComponent<Light>();
		light.transform.SetParent(stage.transform, worldPositionStays: false);
		light.type = LightType.Directional;
		light.intensity = intensity;
		light.shadows = LightShadows.None;
		light.cullingMask = 1 << layer;
		light.enabled = false;
		return light;
	}

	private static Model GetModel(GameObject prefab)
	{
		if (models.TryGetValue(prefab, out var value) && (bool)value.GameObject)
		{
			return value;
		}
		GameObject gameObject = new GameObject(prefab.name + " Preview")
		{
			layer = stage.layer
		};
		gameObject.transform.SetParent(stage.transform, worldPositionStays: false);
		Renderer[] renderers = MeshCopyUtils.CopyMeshes(prefab.transform, gameObject.transform);
		Bounds bounds = RendererUtils.GetBounds(renderers, gameObject.transform.position);
		value = new Model(gameObject, bounds, GetTurnRadius(renderers, bounds.center));
		models[prefab] = value;
		gameObject.SetActive(value: false);
		return value;
	}

	private static void TurnLights(float yaw)
	{
		Quaternion quaternion = Quaternion.Euler(0f, yaw, 0f);
		keyLight.transform.rotation = quaternion * KeyLightRotation;
		fillLight.transform.rotation = quaternion * FillLightRotation;
	}

	private static float GetTurnRadius(Renderer[] renderers, Vector3 center)
	{
		float num = 0f;
		foreach (Renderer renderer in renderers)
		{
			Vector3[] corners = BoundsUtils.GetCorners(renderer.localBounds);
			foreach (Vector3 position in corners)
			{
				Vector3 vector = renderer.transform.TransformPoint(position) - center;
				num = Mathf.Max(num, VectorMath.Flatten(vector).magnitude);
			}
		}
		return num;
	}

	private static void Frame(Model model, ModelPreviewPose pose, ModelPreviewLens lens, float aspect)
	{
		Bounds bounds = model.Bounds;
		Quaternion quaternion = Quaternion.Euler(pose.Pitch, pose.Yaw, 0f);
		float magnitude = bounds.extents.magnitude;
		float num = 1.05f * GetFittingDistance(model, lens.Framing, lens.Slope * lens.Fill, aspect);
		camera.aspect = aspect;
		camera.fieldOfView = 2f * Mathf.Atan(lens.Slope / pose.Zoom) * 57.29578f;
		camera.transform.SetPositionAndRotation(bounds.center - quaternion * Vector3.forward * num, quaternion);
		camera.nearClipPlane = Mathf.Max(0.01f, num - magnitude * 2f);
		camera.farClipPlane = num + magnitude * 2f;
	}

	private static float GetFittingDistance(Model model, ModelPreviewFraming framing, float slope, float aspect)
	{
		if (framing == ModelPreviewFraming.Turntable)
		{
			return model.TurnRadius + Mathf.Max(model.Bounds.extents.y, model.TurnRadius / aspect) / slope;
		}
		return model.Bounds.extents.magnitude / Mathf.Sin(Mathf.Atan(slope * Mathf.Min(1f, aspect)));
	}
}
