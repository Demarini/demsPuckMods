using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200025A RID: 602
public class CollisionReporter : MonoBehaviour
{
	// Token: 0x14000019 RID: 25
	// (add) Token: 0x06001315 RID: 4885 RVA: 0x0002CC5C File Offset: 0x0002AE5C
	// (remove) Token: 0x06001316 RID: 4886 RVA: 0x0002CC94 File Offset: 0x0002AE94
	public event Action<GameObject> ContactStarted;

	// Token: 0x1400001A RID: 26
	// (add) Token: 0x06001317 RID: 4887 RVA: 0x0002CCCC File Offset: 0x0002AECC
	// (remove) Token: 0x06001318 RID: 4888 RVA: 0x0002CD04 File Offset: 0x0002AF04
	public event Action<ContactRelease> ContactEnded;

	// Token: 0x1400001B RID: 27
	// (add) Token: 0x06001319 RID: 4889 RVA: 0x0002CD3C File Offset: 0x0002AF3C
	// (remove) Token: 0x0600131A RID: 4890 RVA: 0x0002CD74 File Offset: 0x0002AF74
	public event Action<GameObject, float> ImpactReported;

	// Token: 0x0600131B RID: 4891 RVA: 0x0002CDAC File Offset: 0x0002AFAC
	public bool IsTouching(GameObject other)
	{
		CollisionReporter.Contact contact;
		return this.contacts.TryGetValue(other, out contact) && contact.TouchingColliders > 0;
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x0002CDD4 File Offset: 0x0002AFD4
	public void ReportEnter(GameObject other)
	{
		if (!this.IsContactLayer(other))
		{
			return;
		}
		CollisionReporter.Contact contact;
		if (this.contacts.TryGetValue(other, out contact))
		{
			contact.TouchingColliders++;
			return;
		}
		this.Flush();
		this.contacts.Add(other, new CollisionReporter.Contact
		{
			TouchingColliders = 1
		});
		Action<GameObject> contactStarted = this.ContactStarted;
		if (contactStarted == null)
		{
			return;
		}
		contactStarted(other);
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x0002CE3C File Offset: 0x0002B03C
	public void ReportExit(GameObject other)
	{
		CollisionReporter.Contact contact;
		if (!this.contacts.TryGetValue(other, out contact) || contact.TouchingColliders == 0)
		{
			return;
		}
		contact.TouchingColliders--;
		if (contact.TouchingColliders == 0)
		{
			contact.Release = new ContactRelease(other, base.transform.position, this.body.linearVelocity, Time.time);
		}
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x0002CEA0 File Offset: 0x0002B0A0
	public void ReportImpact(GameObject impactObject, float force)
	{
		if (this.impactWindowStartedAt == null)
		{
			this.impactWindowStartedAt = new float?(Time.time);
		}
		if (this.strongestImpactObject && force <= this.strongestImpactForce)
		{
			return;
		}
		this.strongestImpactObject = impactObject;
		this.strongestImpactForce = force;
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x0002CEEF File Offset: 0x0002B0EF
	public void Flush()
	{
		this.EndContactsReleasedBy(float.PositiveInfinity);
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x0002CEFC File Offset: 0x0002B0FC
	private bool IsContactLayer(GameObject other)
	{
		return (this.contactLayers.value & 1 << other.layer) != 0;
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x0002CF18 File Offset: 0x0002B118
	private void EndContactsReleasedBy(float releasedBy)
	{
		ContactRelease obj;
		while (this.TryTakeEndedContact(releasedBy, out obj))
		{
			if (obj.Other)
			{
				Action<ContactRelease> contactEnded = this.ContactEnded;
				if (contactEnded != null)
				{
					contactEnded(obj);
				}
			}
		}
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x0002CF54 File Offset: 0x0002B154
	private bool TryTakeEndedContact(float releasedBy, out ContactRelease release)
	{
		foreach (KeyValuePair<GameObject, CollisionReporter.Contact> keyValuePair in this.contacts)
		{
			if (!keyValuePair.Key || CollisionReporter.IsReleasedBy(keyValuePair.Value, releasedBy))
			{
				release = keyValuePair.Value.Release;
				this.contacts.Remove(keyValuePair.Key);
				return true;
			}
		}
		release = default(ContactRelease);
		return false;
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x0002CFF0 File Offset: 0x0002B1F0
	private static bool IsReleasedBy(CollisionReporter.Contact contact, float releasedBy)
	{
		return contact.TouchingColliders == 0 && contact.Release.ReleasedAt <= releasedBy;
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x0002D010 File Offset: 0x0002B210
	private void ReportStrongestImpactAfterWindow()
	{
		float? num = this.impactWindowStartedAt;
		if (num != null)
		{
			float valueOrDefault = num.GetValueOrDefault();
			if (Time.time - valueOrDefault >= this.impactWindowSeconds)
			{
				GameObject gameObject = this.strongestImpactObject;
				float arg = this.strongestImpactForce;
				this.impactWindowStartedAt = null;
				this.strongestImpactObject = null;
				this.strongestImpactForce = 0f;
				if (gameObject)
				{
					Action<GameObject, float> impactReported = this.ImpactReported;
					if (impactReported == null)
					{
						return;
					}
					impactReported(gameObject, arg);
				}
				return;
			}
		}
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x0002D08B File Offset: 0x0002B28B
	private void Awake()
	{
		this.body = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x0002D099 File Offset: 0x0002B299
	private void FixedUpdate()
	{
		this.EndContactsReleasedBy(Time.time - this.contactMergeSeconds);
		this.ReportStrongestImpactAfterWindow();
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x0002D0B3 File Offset: 0x0002B2B3
	private void OnCollisionEnter(Collision collision)
	{
		this.ReportImpact(collision.collider.gameObject, PhysicsUtils.GetCollisionForce(collision));
		this.ReportEnter(collision.gameObject);
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x0002D0D8 File Offset: 0x0002B2D8
	private void OnCollisionExit(Collision collision)
	{
		this.ReportExit(collision.gameObject);
	}

	// Token: 0x040006D6 RID: 1750
	[Header("Contacts")]
	[SerializeField]
	private LayerMask contactLayers;

	// Token: 0x040006D7 RID: 1751
	[SerializeField]
	private float contactMergeSeconds = 0.1f;

	// Token: 0x040006D8 RID: 1752
	[Header("Impacts")]
	[SerializeField]
	private float impactWindowSeconds = 0.1f;

	// Token: 0x040006DC RID: 1756
	private readonly Dictionary<GameObject, CollisionReporter.Contact> contacts = new Dictionary<GameObject, CollisionReporter.Contact>();

	// Token: 0x040006DD RID: 1757
	private GameObject strongestImpactObject;

	// Token: 0x040006DE RID: 1758
	private float strongestImpactForce;

	// Token: 0x040006DF RID: 1759
	private float? impactWindowStartedAt;

	// Token: 0x040006E0 RID: 1760
	private Rigidbody body;

	// Token: 0x0200025B RID: 603
	private class Contact
	{
		// Token: 0x040006E1 RID: 1761
		public int TouchingColliders;

		// Token: 0x040006E2 RID: 1762
		public ContactRelease Release;
	}
}
