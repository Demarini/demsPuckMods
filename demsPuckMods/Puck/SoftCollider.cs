using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002FB RID: 763
public class SoftCollider : MonoBehaviour
{
	// Token: 0x06001973 RID: 6515 RVA: 0x0003F701 File Offset: 0x0003D901
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x0003F71C File Offset: 0x0003D91C
	public void SetSoftCollisionIgnored(Rigidbody other, bool ignored)
	{
		if (ignored && other != null)
		{
			this.ignoredRigidbodies.Add(other);
		}
		else
		{
			this.ignoredRigidbodies.Remove(other);
		}
		this.ignoredRigidbodies.RemoveWhere((Rigidbody rigidbody) => rigidbody == null);
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x0003F77C File Offset: 0x0003D97C
	private void FixedUpdate()
	{
		if (this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		this.worldOrigin = base.transform.TransformPoint(this.localOrigin);
		Vector3 forward = base.transform.forward;
		Vector3 right = base.transform.right;
		this.rayDirections[0] = (forward + right).normalized;
		this.rayDirections[1] = (forward - right).normalized;
		this.rayDirections[2] = (-forward + right).normalized;
		this.rayDirections[3] = (-forward - right).normalized;
		foreach (Vector3 vector in this.rayDirections)
		{
			Debug.DrawRay(this.worldOrigin, vector * this.distance, Color.black);
			RaycastHit raycastHit;
			if (Physics.Raycast(this.worldOrigin, vector, out raycastHit, this.distance, this.layerMask) && (!(raycastHit.rigidbody != null) || !this.ignoredRigidbodies.Contains(raycastHit.rigidbody)))
			{
				Debug.DrawRay(this.worldOrigin, vector * raycastHit.distance, Color.white);
				float d = this.distance - raycastHit.distance;
				float magnitude = Vector3.Cross(raycastHit.normal, vector).magnitude;
				float num = 1f - magnitude;
				Debug.DrawRay(raycastHit.point, raycastHit.normal * d * this.force, Color.green);
				this.Rigidbody.AddForceAtPosition(raycastHit.normal * d * (this.force * num), raycastHit.point, ForceMode.Acceleration);
			}
		}
	}

	// Token: 0x0400099D RID: 2461
	[Header("Settings")]
	[SerializeField]
	private Vector3 localOrigin = Vector3.zero;

	// Token: 0x0400099E RID: 2462
	[SerializeField]
	private LayerMask layerMask;

	// Token: 0x0400099F RID: 2463
	[SerializeField]
	private float distance = 0.5f;

	// Token: 0x040009A0 RID: 2464
	[SerializeField]
	private float force = 10f;

	// Token: 0x040009A1 RID: 2465
	[HideInInspector]
	public float Intensity = 1f;

	// Token: 0x040009A2 RID: 2466
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x040009A3 RID: 2467
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x040009A4 RID: 2468
	private readonly HashSet<Rigidbody> ignoredRigidbodies = new HashSet<Rigidbody>();

	// Token: 0x040009A5 RID: 2469
	private Vector3 worldOrigin = Vector3.zero;

	// Token: 0x040009A6 RID: 2470
	private readonly Vector3[] rayDirections = new Vector3[4];
}
