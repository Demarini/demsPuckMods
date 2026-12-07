using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ReplayTouchTracker : MonoBehaviour
{
	private Dictionary<Player, float> lastContactTimeByPlayer = new Dictionary<Player, float>();

	private CollisionReporter collisionReporter;

	public IReadOnlyDictionary<Player, float> LastContactTimeByPlayer => lastContactTimeByPlayer;

	private void Awake()
	{
		collisionReporter = GetComponent<CollisionReporter>();
		collisionReporter.ContactStarted += OnContactStarted;
		collisionReporter.ContactEnded += OnContactEnded;
	}

	private void OnDestroy()
	{
		collisionReporter.ContactStarted -= OnContactStarted;
		collisionReporter.ContactEnded -= OnContactEnded;
	}

	private void OnContactStarted(GameObject other)
	{
		RecordContact(other, Time.time);
	}

	private void OnContactEnded(ContactRelease release)
	{
		RecordContact(release.Other, release.ReleasedAt);
	}

	private void RecordContact(GameObject other, float time)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Stick stick;
			Player contactPlayer = PlayerUtils.GetContactPlayer(other, out stick);
			if ((bool)contactPlayer)
			{
				lastContactTimeByPlayer[contactPlayer] = time;
			}
		}
	}
}
