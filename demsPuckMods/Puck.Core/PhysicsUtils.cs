using UnityEngine;

public static class PhysicsUtils
{
	public static float GetCollisionForce(Collision collision)
	{
		if (collision == null)
		{
			return 0f;
		}
		float result = 0f;
		if (collision.contactCount > 0)
		{
			result = Vector3.Dot(collision.GetContact(0).normal, collision.relativeVelocity.normalized) * collision.relativeVelocity.magnitude;
		}
		return result;
	}

	public static void SetRigidbodyCollisionDetectionMode(Rigidbody rigidbody, CollisionDetectionMode mode)
	{
		if (!(rigidbody == null) && rigidbody.collisionDetectionMode != mode)
		{
			bool isKinematic = rigidbody.isKinematic;
			Vector3 linearVelocity = rigidbody.linearVelocity;
			Vector3 angularVelocity = rigidbody.angularVelocity;
			rigidbody.collisionDetectionMode = mode;
			rigidbody.isKinematic = true;
			rigidbody.isKinematic = false;
			rigidbody.isKinematic = isKinematic;
			rigidbody.linearVelocity = linearVelocity;
			rigidbody.angularVelocity = angularVelocity;
		}
	}
}
