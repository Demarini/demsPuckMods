using System;
using UnityEngine;

// Token: 0x020002F7 RID: 759
[RequireComponent(typeof(Rigidbody))]
public class KeepUpright : MonoBehaviour
{
	// Token: 0x060018FF RID: 6399 RVA: 0x0003CE82 File Offset: 0x0003B082
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
	}

	// Token: 0x06001900 RID: 6400 RVA: 0x0003CE9C File Offset: 0x0003B09C
	private void FixedUpdate()
	{
		this.pidController.proportionalGain = this.proportionalGain * this.Balance;
		this.pidController.integralGain = this.integralGain * this.Balance;
		this.pidController.derivativeGain = this.derivativeGain * this.Balance;
		Vector3 a = Vector3.Cross(this.pidController.Update(Time.fixedDeltaTime, base.transform.up, Vector3.up), Vector3.up);
		if (this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		this.Rigidbody.AddTorque(-a, ForceMode.Acceleration);
	}

	// Token: 0x04000927 RID: 2343
	[Header("Settings")]
	[SerializeField]
	private float proportionalGain = 50f;

	// Token: 0x04000928 RID: 2344
	[SerializeField]
	private float integralGain;

	// Token: 0x04000929 RID: 2345
	[SerializeField]
	private float derivativeGain = 5f;

	// Token: 0x0400092A RID: 2346
	[HideInInspector]
	public float Balance = 1f;

	// Token: 0x0400092B RID: 2347
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x0400092C RID: 2348
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x0400092D RID: 2349
	private Vector3PIDController pidController = new Vector3PIDController(0f, 0f, 0f);
}
