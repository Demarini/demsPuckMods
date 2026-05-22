using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000062 RID: 98
public class PuckCollisionDetectionModeSwitcher : MonoBehaviour
{
	// Token: 0x0600034A RID: 842 RVA: 0x000138FD File Offset: 0x00011AFD
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		Utils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousDynamic);
	}

	// Token: 0x0600034B RID: 843 RVA: 0x00013917 File Offset: 0x00011B17
	private void FixedUpdate()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (this.IsContactingStick)
		{
			Utils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousSpeculative);
		}
		else
		{
			Utils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousDynamic);
		}
		this.IsContactingStick = false;
	}

	// Token: 0x0600034C RID: 844 RVA: 0x0001394F File Offset: 0x00011B4F
	private void OnCollisionEnter(Collision collision)
	{
		if (!collision.gameObject.GetComponent<Stick>())
		{
			return;
		}
		this.IsContactingStick = true;
		Utils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousSpeculative);
	}

	// Token: 0x0600034D RID: 845 RVA: 0x0001394F File Offset: 0x00011B4F
	private void OnCollisionStay(Collision collision)
	{
		if (!collision.gameObject.GetComponent<Stick>())
		{
			return;
		}
		this.IsContactingStick = true;
		Utils.SetRigidbodyCollisionDetectionMode(this.Rigidbody, CollisionDetectionMode.ContinuousSpeculative);
	}

	// Token: 0x0600034E RID: 846 RVA: 0x00013978 File Offset: 0x00011B78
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

	// Token: 0x04000250 RID: 592
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000251 RID: 593
	[HideInInspector]
	public bool IsContactingStick;
}
