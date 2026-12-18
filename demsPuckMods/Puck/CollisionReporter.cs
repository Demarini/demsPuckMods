using System;
using System.Collections.Generic;
using UnityEngine;

public class CollisionReporter : MonoBehaviour
{
	private class Contact
	{
		public int TouchingColliders;

		public ContactRelease Release;
	}

	[Header("Contacts")]
	[SerializeField]
	private LayerMask contactLayers;

	[SerializeField]
	private float contactMergeSeconds = 0.1f;

	[Header("Impacts")]
	[SerializeField]
	private float impactWindowSeconds = 0.1f;

	private readonly Dictionary<GameObject, Contact> contacts = new Dictionary<GameObject, Contact>();

	private GameObject strongestImpactObject;

	private float strongestImpactForce;

	private float? impactWindowStartedAt;

	private Rigidbody body;

	public event Action<GameObject> ContactStarted;

	public event Action<ContactRelease> ContactEnded;

	public event Action<GameObject, float> ImpactReported;

	public bool IsTouching(GameObject other)
	{
		if (contacts.TryGetValue(other, out var value))
		{
			return value.TouchingColliders > 0;
		}
		return false;
	}

	public bool HasContact(GameObject other)
	{
		return contacts.ContainsKey(other);
	}

	public void ReportEnter(GameObject other)
	{
		if (IsContactLayer(other))
		{
			if (contacts.TryGetValue(other, out var value))
			{
				value.TouchingColliders++;
				return;
			}
			Flush();
			contacts.Add(other, new Contact
			{
				TouchingColliders = 1
			});
			this.ContactStarted?.Invoke(other);
		}
	}

	public void ReportExit(GameObject other)
	{
		if (contacts.TryGetValue(other, out var value) && value.TouchingColliders != 0)
		{
			value.TouchingColliders--;
			if (value.TouchingColliders == 0)
			{
				value.Release = new ContactRelease(other, base.transform.position, body.linearVelocity, Time.time);
			}
		}
	}

	public void ReportImpact(GameObject impactObject, float force)
	{
		if (!impactWindowStartedAt.HasValue)
		{
			impactWindowStartedAt = Time.time;
		}
		if (!strongestImpactObject || !(force <= strongestImpactForce))
		{
			strongestImpactObject = impactObject;
			strongestImpactForce = force;
		}
	}

	public void Flush()
	{
		EndContactsReleasedBy(float.PositiveInfinity);
	}

	private bool IsContactLayer(GameObject other)
	{
		return (contactLayers.value & (1 << other.layer)) != 0;
	}

	private void EndContactsReleasedBy(float releasedBy)
	{
		ContactRelease release;
		while (TryTakeEarliestEndedContact(releasedBy, out release))
		{
			if ((bool)release.Other)
			{
				this.ContactEnded?.Invoke(release);
			}
		}
	}

	private bool TryTakeEarliestEndedContact(float releasedBy, out ContactRelease release)
	{
		KeyValuePair<GameObject, Contact> keyValuePair = default(KeyValuePair<GameObject, Contact>);
		foreach (KeyValuePair<GameObject, Contact> contact in contacts)
		{
			if ((!contact.Key || IsReleasedBy(contact.Value, releasedBy)) && (keyValuePair.Value == null || contact.Value.Release.ReleasedAt < keyValuePair.Value.Release.ReleasedAt))
			{
				keyValuePair = contact;
			}
		}
		release = keyValuePair.Value?.Release ?? default(ContactRelease);
		if (keyValuePair.Value != null)
		{
			return contacts.Remove(keyValuePair.Key);
		}
		return false;
	}

	private static bool IsReleasedBy(Contact contact, float releasedBy)
	{
		if (contact.TouchingColliders == 0)
		{
			return contact.Release.ReleasedAt <= releasedBy;
		}
		return false;
	}

	private void ReportStrongestImpactAfterWindow()
	{
		float? num = impactWindowStartedAt;
		if (!num.HasValue)
		{
			return;
		}
		float valueOrDefault = num.GetValueOrDefault();
		if (!(Time.time - valueOrDefault < impactWindowSeconds))
		{
			GameObject gameObject = strongestImpactObject;
			float arg = strongestImpactForce;
			impactWindowStartedAt = null;
			strongestImpactObject = null;
			strongestImpactForce = 0f;
			if ((bool)gameObject)
			{
				this.ImpactReported?.Invoke(gameObject, arg);
			}
		}
	}

	private void Awake()
	{
		body = GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		EndContactsReleasedBy(Time.time - contactMergeSeconds);
		ReportStrongestImpactAfterWindow();
	}

	private void OnCollisionEnter(Collision collision)
	{
		ReportImpact(collision.collider.gameObject, PhysicsUtils.GetCollisionForce(collision));
		ReportEnter(collision.gameObject);
	}

	private void OnCollisionExit(Collision collision)
	{
		ReportExit(collision.gameObject);
	}
}
