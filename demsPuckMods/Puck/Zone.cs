using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000280 RID: 640
[RequireComponent(typeof(Collider))]
public class Zone : MonoBehaviour
{
	// Token: 0x17000355 RID: 853
	// (get) Token: 0x060014B4 RID: 5300 RVA: 0x00031BC7 File Offset: 0x0002FDC7
	public string ZoneId
	{
		get
		{
			return this.zoneId;
		}
	}

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x060014B5 RID: 5301 RVA: 0x00031BCF File Offset: 0x0002FDCF
	public Vector3 Origin
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x17000357 RID: 855
	// (get) Token: 0x060014B6 RID: 5302 RVA: 0x00031BDC File Offset: 0x0002FDDC
	public IEnumerable<PlayerBody> Occupants
	{
		get
		{
			return this.occupants.Keys;
		}
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00031BE9 File Offset: 0x0002FDE9
	private void OnTriggerEnter(Collider other)
	{
		this.TryAddOccupant(other);
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x00031BE9 File Offset: 0x0002FDE9
	private void OnTriggerStay(Collider other)
	{
		this.TryAddOccupant(other);
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x00031BF4 File Offset: 0x0002FDF4
	private void TryAddOccupant(Collider other)
	{
		PlayerBody componentInParent = other.GetComponentInParent<PlayerBody>();
		if (componentInParent == null)
		{
			return;
		}
		HashSet<Collider> hashSet;
		if (!this.occupants.TryGetValue(componentInParent, out hashSet))
		{
			hashSet = new HashSet<Collider>();
			this.occupants[componentInParent] = hashSet;
		}
		bool flag = hashSet.Count == 0;
		hashSet.Add(other);
		if (flag)
		{
			EventManager.Trigger<PlayerEnterZone>(new PlayerEnterZone(this, componentInParent));
		}
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00031C54 File Offset: 0x0002FE54
	private void OnTriggerExit(Collider other)
	{
		PlayerBody componentInParent = other.GetComponentInParent<PlayerBody>();
		HashSet<Collider> hashSet;
		if (componentInParent == null || !this.occupants.TryGetValue(componentInParent, out hashSet))
		{
			return;
		}
		hashSet.Remove(other);
		if (hashSet.Count == 0)
		{
			this.occupants.Remove(componentInParent);
			EventManager.Trigger<PlayerExitZone>(new PlayerExitZone(this, componentInParent));
		}
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00031CAB File Offset: 0x0002FEAB
	private void ClearOccupant(PlayerBody playerBody)
	{
		this.occupants.Remove(playerBody);
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x00031CBA File Offset: 0x0002FEBA
	private void OnDisable()
	{
		this.occupants.Clear();
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x00031CC7 File Offset: 0x0002FEC7
	private void Awake()
	{
		this.eventListener.Subscribe<PlayerBodyDespawned>(new Action<PlayerBodyDespawned>(this.OnPlayerBodyDespawned));
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x00031CE0 File Offset: 0x0002FEE0
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x00031CED File Offset: 0x0002FEED
	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		this.ClearOccupant(message.PlayerBody);
	}

	// Token: 0x04000772 RID: 1906
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000773 RID: 1907
	[Header("Settings")]
	[SerializeField]
	private string zoneId;

	// Token: 0x04000774 RID: 1908
	private readonly Dictionary<PlayerBody, HashSet<Collider>> occupants = new Dictionary<PlayerBody, HashSet<Collider>>();
}
