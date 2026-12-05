using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020003A8 RID: 936
public class PuckCollisionDetectionModeSwitcher : MonoBehaviour
{
	// Token: 0x060020E9 RID: 8425 RVA: 0x000599FA File Offset: 0x00057BFA
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		PhysicsUtils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousDynamic);
	}

	// Token: 0x060020EA RID: 8426 RVA: 0x00059A14 File Offset: 0x00057C14
	private void FixedUpdate()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (this.IsContactingStick)
		{
			PhysicsUtils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousSpeculative);
		}
		else
		{
			PhysicsUtils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousDynamic);
		}
		this.IsContactingStick = false;
	}

	// Token: 0x060020EB RID: 8427 RVA: 0x00059A4C File Offset: 0x00057C4C
	private void OnCollisionEnter(Collision collision)
	{
		Stick stick;
		if (!collision.gameObject.TryGetComponent<Stick>(out stick))
		{
			return;
		}
		this.IsContactingStick = true;
		PhysicsUtils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousSpeculative);
	}

	// Token: 0x060020EC RID: 8428 RVA: 0x00059A7C File Offset: 0x00057C7C
	private void OnCollisionStay(Collision collision)
	{
		Stick stick;
		if (!collision.gameObject.TryGetComponent<Stick>(out stick))
		{
			return;
		}
		this.IsContactingStick = true;
		PhysicsUtils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousSpeculative);
	}

	// Token: 0x060020ED RID: 8429 RVA: 0x00059AAC File Offset: 0x00057CAC
	public void OnDrawGizmos()
	{
		if (!Application.isEditor)
		{
			return;
		}
		if (this.Rigidbody)
		{
			Gizmos.color = ((this.Rigidbody.collisionDetectionMode == CollisionDetectionMode.ContinuousSpeculative) ? Color.red : Color.green);
		}
		Gizmos.DrawWireSphere(base.transform.position, 0.5f);
	}

	// Token: 0x04000CF8 RID: 3320
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000CF9 RID: 3321
	[HideInInspector]
	public bool IsContactingStick;
}
