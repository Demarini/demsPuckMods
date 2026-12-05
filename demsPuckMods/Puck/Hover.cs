using System;
using UnityEngine;

// Token: 0x020002F6 RID: 758
[RequireComponent(typeof(Rigidbody))]
public class Hover : MonoBehaviour
{
	// Token: 0x060018FC RID: 6396 RVA: 0x0003CCD4 File Offset: 0x0003AED4
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
	}

	// Token: 0x060018FD RID: 6397 RVA: 0x0003CCF0 File Offset: 0x0003AEF0
	private void FixedUpdate()
	{
		this.pidController.proportionalGain = this.proportionalGain;
		this.pidController.integralGain = this.integralGain;
		this.pidController.derivativeGain = this.derivativeGain;
		Vector3 vector = base.transform.position + this.raycastOffset;
		Vector3 down = Vector3.down;
		Debug.DrawRay(vector, down * this.raycastDistance, Color.black);
		RaycastHit raycastHit;
		if (Physics.Raycast(vector, down, out raycastHit, this.raycastDistance, this.raycastLayerMask))
		{
			this.currentDistance = raycastHit.distance;
		}
		else
		{
			this.currentDistance = this.raycastDistance;
		}
		this.IsGrounded = (this.currentDistance < this.raycastDistance);
		float num = this.pidController.Update(Time.fixedDeltaTime, this.currentDistance, this.TargetDistance);
		num = Mathf.Clamp(num, 0f, this.maxForce);
		if (this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		this.Rigidbody.AddForce(Vector3.up * num, ForceMode.Acceleration);
	}

	// Token: 0x0400091A RID: 2330
	[Header("Settings")]
	[SerializeField]
	private float maxForce = 40f;

	// Token: 0x0400091B RID: 2331
	[SerializeField]
	private Vector3 raycastOffset = new Vector3(0f, 1f, 0f);

	// Token: 0x0400091C RID: 2332
	[SerializeField]
	private float raycastDistance = 1.45f;

	// Token: 0x0400091D RID: 2333
	[SerializeField]
	private LayerMask raycastLayerMask;

	// Token: 0x0400091E RID: 2334
	[Space(20f)]
	[SerializeField]
	private float proportionalGain = 100f;

	// Token: 0x0400091F RID: 2335
	[SerializeField]
	private float integralGain;

	// Token: 0x04000920 RID: 2336
	[SerializeField]
	private float derivativeGain = 15f;

	// Token: 0x04000921 RID: 2337
	[Space(20f)]
	public float TargetDistance = 1f;

	// Token: 0x04000922 RID: 2338
	[HideInInspector]
	public bool IsGrounded;

	// Token: 0x04000923 RID: 2339
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000924 RID: 2340
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x04000925 RID: 2341
	private PIDController pidController = new PIDController(0f, 0f, 0f);

	// Token: 0x04000926 RID: 2342
	private float currentDistance;
}
