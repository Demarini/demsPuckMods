using System;
using UnityEngine;

// Token: 0x020002FD RID: 765
[RequireComponent(typeof(Rigidbody))]
public class VelocityLean : MonoBehaviour
{
	// Token: 0x0600197A RID: 6522 RVA: 0x0003F9EE File Offset: 0x0003DBEE
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x0003FA08 File Offset: 0x0003DC08
	private void FixedUpdate()
	{
		float d = this.UseWorldLinearVelocity ? this.Rigidbody.linearVelocity.magnitude : this.MovementDirection.InverseTransformVector(this.Rigidbody.linearVelocity).z;
		float y = this.MovementDirection.InverseTransformVector(this.Rigidbody.angularVelocity).y;
		if (this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		this.Rigidbody.AddTorque(d * (this.Inverted ? (-base.transform.right) : base.transform.right) * this.linearForceMultiplier * this.LinearIntensity, ForceMode.Acceleration);
		this.Rigidbody.AddTorque(-y * (this.Inverted ? (-base.transform.forward) : base.transform.forward) * this.angularForceMultiplier * this.AngularIntensity, ForceMode.Acceleration);
	}

	// Token: 0x040009A9 RID: 2473
	[Header("Settings")]
	[SerializeField]
	private float linearForceMultiplier = 1f;

	// Token: 0x040009AA RID: 2474
	[SerializeField]
	private float angularForceMultiplier = 6f;

	// Token: 0x040009AB RID: 2475
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x040009AC RID: 2476
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x040009AD RID: 2477
	[HideInInspector]
	public float LinearIntensity = 1f;

	// Token: 0x040009AE RID: 2478
	[HideInInspector]
	public float AngularIntensity = 1f;

	// Token: 0x040009AF RID: 2479
	[HideInInspector]
	public bool Inverted;

	// Token: 0x040009B0 RID: 2480
	[HideInInspector]
	public bool UseWorldLinearVelocity;

	// Token: 0x040009B1 RID: 2481
	[HideInInspector]
	public Transform MovementDirection;
}
