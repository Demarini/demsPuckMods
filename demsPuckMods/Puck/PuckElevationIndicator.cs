using System;
using UnityEngine;

// Token: 0x020003AC RID: 940
public class PuckElevationIndicator : MonoBehaviour
{
	// Token: 0x17000542 RID: 1346
	// (get) Token: 0x06002108 RID: 8456 RVA: 0x0005A0B2 File Offset: 0x000582B2
	// (set) Token: 0x06002109 RID: 8457 RVA: 0x0005A0BA File Offset: 0x000582BA
	public bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
		set
		{
			if (ApplicationManager.IsDedicatedGameServer)
			{
				return;
			}
			this.isVisible = value;
			this.UpdateIndicator();
		}
	}

	// Token: 0x0600210A RID: 8458 RVA: 0x0005A0D4 File Offset: 0x000582D4
	private void Awake()
	{
		this.eventListener.Subscribe<ShowPuckElevationChanged>(new Action<ShowPuckElevationChanged>(this.OnShowPuckElevationChanged));
		this.lineRenderer.positionCount = 2;
		this.material = this.planeMeshRenderer.material;
		this.planeMeshRenderer.enabled = false;
		this.lineRenderer.enabled = false;
		if (ApplicationManager.IsDedicatedGameServer)
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600210B RID: 8459 RVA: 0x0005A13B File Offset: 0x0005833B
	private void OnDestroy()
	{
		Object.Destroy(this.material);
		this.eventListener.Dispose();
	}

	// Token: 0x0600210C RID: 8460 RVA: 0x0005A153 File Offset: 0x00058353
	private void Update()
	{
		if (!this.IsVisible)
		{
			return;
		}
		this.UpdateIndicator();
	}

	// Token: 0x0600210D RID: 8461 RVA: 0x0005A164 File Offset: 0x00058364
	private void UpdateIndicator()
	{
		RaycastHit raycastHit = default(RaycastHit);
		bool flag = this.isVisible && this.material && Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, float.PositiveInfinity, this.raycastLayerMask);
		if (flag)
		{
			this.planeMeshRenderer.transform.position = raycastHit.point - Vector3.up * this.raycastVerticalOffset;
			this.planeMeshRenderer.transform.rotation = Quaternion.FromToRotation(Vector3.up, raycastHit.normal);
			this.material.SetFloat(PuckElevationIndicator.SizeId, Mathf.Clamp(raycastHit.distance / this.maximumDistance, 0f, 1f));
			this.UpdateLineRendererPositions(raycastHit.point);
		}
		this.planeMeshRenderer.enabled = flag;
		this.lineRenderer.enabled = flag;
	}

	// Token: 0x0600210E RID: 8462 RVA: 0x0005A25E File Offset: 0x0005845E
	private void UpdateLineRendererPositions(Vector3 hitPosition)
	{
		this.lineRenderer.SetPosition(0, hitPosition);
		this.lineRenderer.SetPosition(1, base.transform.position);
	}

	// Token: 0x0600210F RID: 8463 RVA: 0x0005A284 File Offset: 0x00058484
	private void Start()
	{
		this.IsVisible = SettingsManager.ShowPuckElevation;
	}

	// Token: 0x06002110 RID: 8464 RVA: 0x0005A291 File Offset: 0x00058491
	private void OnShowPuckElevationChanged(ShowPuckElevationChanged message)
	{
		this.IsVisible = message.NewValue;
	}

	// Token: 0x04000D09 RID: 3337
	private static readonly int SizeId = Shader.PropertyToID("_Size");

	// Token: 0x04000D0A RID: 3338
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000D0B RID: 3339
	[Header("Settings")]
	[SerializeField]
	private float maximumDistance = 15f;

	// Token: 0x04000D0C RID: 3340
	[SerializeField]
	private float raycastVerticalOffset = 0.01f;

	// Token: 0x04000D0D RID: 3341
	[SerializeField]
	private LayerMask raycastLayerMask;

	// Token: 0x04000D0E RID: 3342
	[Header("References")]
	[SerializeField]
	private MeshRenderer planeMeshRenderer;

	// Token: 0x04000D0F RID: 3343
	[SerializeField]
	private LineRenderer lineRenderer;

	// Token: 0x04000D10 RID: 3344
	private bool isVisible;

	// Token: 0x04000D11 RID: 3345
	private Material material;
}
