using UnityEngine;

public class PuckElevationIndicator : MonoBehaviour
{
	private static readonly int SizeId = Shader.PropertyToID("_Size");

	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	private float maximumDistance = 15f;

	[SerializeField]
	private float raycastVerticalOffset = 0.01f;

	[SerializeField]
	private LayerMask raycastLayerMask;

	[Header("References")]
	[SerializeField]
	private MeshRenderer planeMeshRenderer;

	[SerializeField]
	private LineRenderer lineRenderer;

	private bool isVisible;

	private Material material;

	public bool IsVisible
	{
		get
		{
			return isVisible;
		}
		set
		{
			if (!ApplicationManager.IsDedicatedGameServer)
			{
				isVisible = value;
				UpdateIndicator();
			}
		}
	}

	private void Awake()
	{
		eventListener.Subscribe<ShowPuckElevationChanged>(OnShowPuckElevationChanged);
		lineRenderer.positionCount = 2;
		material = planeMeshRenderer.material;
		planeMeshRenderer.enabled = false;
		lineRenderer.enabled = false;
		if (ApplicationManager.IsDedicatedGameServer)
		{
			base.enabled = false;
		}
	}

	private void OnDestroy()
	{
		Object.Destroy(material);
		eventListener.Dispose();
	}

	private void Update()
	{
		if (IsVisible)
		{
			UpdateIndicator();
		}
	}

	private void UpdateIndicator()
	{
		RaycastHit hitInfo = default(RaycastHit);
		bool flag = isVisible && (bool)material && Physics.Raycast(base.transform.position, Vector3.down, out hitInfo, float.PositiveInfinity, raycastLayerMask);
		if (flag)
		{
			planeMeshRenderer.transform.position = hitInfo.point - Vector3.up * raycastVerticalOffset;
			planeMeshRenderer.transform.rotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal);
			material.SetFloat(SizeId, Mathf.Clamp(hitInfo.distance / maximumDistance, 0f, 1f));
			UpdateLineRendererPositions(hitInfo.point);
		}
		planeMeshRenderer.enabled = flag;
		lineRenderer.enabled = flag;
	}

	private void UpdateLineRendererPositions(Vector3 hitPosition)
	{
		lineRenderer.SetPosition(0, hitPosition);
		lineRenderer.SetPosition(1, base.transform.position);
	}

	private void Start()
	{
		IsVisible = SettingsManager.ShowPuckElevation;
	}

	private void OnShowPuckElevationChanged(ShowPuckElevationChanged message)
	{
		IsVisible = message.NewValue;
	}
}
