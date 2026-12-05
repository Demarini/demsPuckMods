using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020003DA RID: 986
public class ReplayTouchTracker : MonoBehaviour
{
	// Token: 0x17000569 RID: 1385
	// (get) Token: 0x06002262 RID: 8802 RVA: 0x0005E03C File Offset: 0x0005C23C
	public IReadOnlyDictionary<Player, float> LastContactTimeByPlayer
	{
		get
		{
			return this.lastContactTimeByPlayer;
		}
	}

	// Token: 0x06002263 RID: 8803 RVA: 0x0005E044 File Offset: 0x0005C244
	private void Awake()
	{
		this.collisionReporter = base.GetComponent<CollisionReporter>();
		this.collisionReporter.ContactStarted += this.OnContactStarted;
		this.collisionReporter.ContactEnded += this.OnContactEnded;
	}

	// Token: 0x06002264 RID: 8804 RVA: 0x0005E080 File Offset: 0x0005C280
	private void OnDestroy()
	{
		this.collisionReporter.ContactStarted -= this.OnContactStarted;
		this.collisionReporter.ContactEnded -= this.OnContactEnded;
	}

	// Token: 0x06002265 RID: 8805 RVA: 0x0005E0B0 File Offset: 0x0005C2B0
	private void OnContactStarted(GameObject other)
	{
		this.RecordContact(other, Time.time);
	}

	// Token: 0x06002266 RID: 8806 RVA: 0x0005E0BE File Offset: 0x0005C2BE
	private void OnContactEnded(ContactRelease release)
	{
		this.RecordContact(release.Other, release.ReleasedAt);
	}

	// Token: 0x06002267 RID: 8807 RVA: 0x0005E0D4 File Offset: 0x0005C2D4
	private void RecordContact(GameObject other, float time)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Stick stick;
		Player contactPlayer = PlayerUtils.GetContactPlayer(other, out stick);
		if (contactPlayer)
		{
			this.lastContactTimeByPlayer[contactPlayer] = time;
		}
	}

	// Token: 0x04000DB1 RID: 3505
	private Dictionary<Player, float> lastContactTimeByPlayer = new Dictionary<Player, float>();

	// Token: 0x04000DB2 RID: 3506
	private CollisionReporter collisionReporter;
}
