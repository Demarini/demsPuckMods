using UnityEngine;

[DisallowMultipleComponent]
public class SkyboxOverride : MonoBehaviour
{
	[SerializeField]
	[Tooltip("The sky shown instead of the scene's own while this object is active")]
	private Material skybox;

	private Material sceneSkybox;

	public Material Skybox => skybox;

	private void OnEnable()
	{
		sceneSkybox = RenderSettings.skybox;
		RenderSettings.skybox = skybox;
	}

	private void OnDisable()
	{
		RenderSettings.skybox = sceneSkybox;
	}
}
