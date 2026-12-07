using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class ModelPreviewManager
{
	private readonly record struct Model(GameObject GameObject, Bounds Bounds);

	private const string LayerName = "Preview";

	private const float FieldOfView = 20f;

	private const float FramePadding = 1.05f;

	private const float KeyLightIntensity = 1.4f;

	private const float FillLightIntensity = 0.5f;

	private static readonly Vector3 StagePosition = new Vector3(0f, -1000f, 0f);

	private static readonly Quaternion KeyLightRotation = Quaternion.Euler(40f, 150f, 0f);

	private static readonly Quaternion FillLightRotation = Quaternion.Euler(20f, -60f, 0f);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ModelPreviewManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<GameObject, Model> models = new Dictionary<GameObject, Model>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static GameObject stage;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Camera camera;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Light keyLight;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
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

	public static bool Render(GameObject prefab, ModelPreviewPose pose, RenderTexture target)
	{
		if (!prefab || !target || (!stage && !TryBuildStage()))
		{
			return false;
		}
		Model model = GetModel(prefab);
		model.GameObject.SetActive(value: true);
		keyLight.enabled = true;
		fillLight.enabled = true;
		Frame(model.Bounds, pose, (float)target.width / (float)target.height);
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
		camera.fieldOfView = 20f;
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
		universalAdditionalCameraData.renderPostProcessing = false;
		universalAdditionalCameraData.renderShadows = false;
		universalAdditionalCameraData.requiresDepthTexture = true;
		keyLight = CreateLight("Key Light", KeyLightRotation, 1.4f, num);
		fillLight = CreateLight("Fill Light", FillLightRotation, 0.5f, num);
		return true;
	}

	private static Light CreateLight(string name, Quaternion rotation, float intensity, int layer)
	{
		Light light = new GameObject(name).AddComponent<Light>();
		light.transform.SetParent(stage.transform, worldPositionStays: false);
		light.transform.rotation = rotation;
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
		value = new Model(gameObject, RendererUtils.GetBounds(MeshCopyUtils.CopyMeshes(prefab.transform, gameObject.transform), gameObject.transform.position));
		models[prefab] = value;
		gameObject.SetActive(value: false);
		return value;
	}

	private static void Frame(Bounds bounds, ModelPreviewPose pose, float aspect)
	{
		Quaternion quaternion = Quaternion.Euler(pose.Pitch, pose.Yaw, 0f);
		float magnitude = bounds.extents.magnitude;
		float num = 0.17453292f;
		float b = Mathf.Atan(Mathf.Tan(num) * aspect);
		float num2 = magnitude * 1.05f / Mathf.Sin(Mathf.Min(num, b));
		camera.aspect = aspect;
		camera.transform.SetPositionAndRotation(bounds.center - quaternion * Vector3.forward * num2, quaternion);
		camera.nearClipPlane = Mathf.Max(0.01f, num2 - magnitude * 2f);
		camera.farClipPlane = num2 + magnitude * 2f;
	}
}
