using System;
using UnityEngine;

// Token: 0x020002FA RID: 762
[RequireComponent(typeof(Rigidbody))]
public class Skate : MonoBehaviour
{
	// Token: 0x06001970 RID: 6512 RVA: 0x0003F61A File Offset: 0x0003D81A
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x0003F634 File Offset: 0x0003D834
	private void FixedUpdate()
	{
		Vector3 vector = this.MovementDirection.InverseTransformVector(this.Rigidbody.linearVelocity);
		vector.y = 0f;
		vector.z = 0f;
		float num = -vector.x;
		this.IsTractionLost = (num > this.traction * Time.fixedDeltaTime);
		num = Mathf.Clamp(num, -this.traction * Time.fixedDeltaTime, this.traction * Time.fixedDeltaTime);
		if (this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		this.Rigidbody.AddForce(this.MovementDirection.right * num * this.Intensity, ForceMode.VelocityChange);
	}

	// Token: 0x04000997 RID: 2455
	[Header("Settings")]
	[SerializeField]
	private float traction = 0.15f;

	// Token: 0x04000998 RID: 2456
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000999 RID: 2457
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x0400099A RID: 2458
	[HideInInspector]
	public float Intensity = 1f;

	// Token: 0x0400099B RID: 2459
	[HideInInspector]
	public bool IsTractionLost;

	// Token: 0x0400099C RID: 2460
	[HideInInspector]
	public Transform MovementDirection;
}
