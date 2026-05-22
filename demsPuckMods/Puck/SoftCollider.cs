using System;
using UnityEngine;

// Token: 0x02000068 RID: 104
public class SoftCollider : MonoBehaviour
{
	// Token: 0x0600036B RID: 875 RVA: 0x00014032 File Offset: 0x00012232
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x0600036C RID: 876 RVA: 0x00014040 File Offset: 0x00012240
	private void FixedUpdate()
	{
		this.worldOrigin = base.transform.TransformPoint(this.localOrigin);
		foreach (Vector3 vector in new Vector3[]
		{
			(base.transform.forward + base.transform.right).normalized,
			(base.transform.forward - base.transform.right).normalized,
			(-base.transform.forward + base.transform.right).normalized,
			(-base.transform.forward - base.transform.right).normalized
		})
		{
			Debug.DrawRay(this.worldOrigin, vector * this.distance, Color.black);
			RaycastHit raycastHit;
			if (Physics.Raycast(this.worldOrigin, vector, out raycastHit, this.distance, this.layerMask))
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

	// Token: 0x04000267 RID: 615
	[Header("Settings")]
	[SerializeField]
	private Vector3 localOrigin = Vector3.zero;

	// Token: 0x04000268 RID: 616
	[SerializeField]
	private LayerMask layerMask;

	// Token: 0x04000269 RID: 617
	[SerializeField]
	private float distance = 0.5f;

	// Token: 0x0400026A RID: 618
	[SerializeField]
	private float force = 10f;

	// Token: 0x0400026B RID: 619
	[HideInInspector]
	public float Intensity = 1f;

	// Token: 0x0400026C RID: 620
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x0400026D RID: 621
	private Vector3 worldOrigin = Vector3.zero;
}
