using System;
using System.Collections.Generic;

// Token: 0x02000401 RID: 1025
public class SynchronizedObjectRegistry
{
	// Token: 0x1700058E RID: 1422
	// (get) Token: 0x06002391 RID: 9105 RVA: 0x000626CA File Offset: 0x000608CA
	public IReadOnlyList<SynchronizedObject> Objects
	{
		get
		{
			return this.objects;
		}
	}

	// Token: 0x06002392 RID: 9106 RVA: 0x000626D2 File Offset: 0x000608D2
	public void Add(SynchronizedObject synchronizedObject)
	{
		this.objects.Add(synchronizedObject);
		this.networkObjectIdObjectMap[synchronizedObject.NetworkObjectId] = synchronizedObject;
	}

	// Token: 0x06002393 RID: 9107 RVA: 0x000626F2 File Offset: 0x000608F2
	public void Remove(SynchronizedObject synchronizedObject)
	{
		this.objects.Remove(synchronizedObject);
		this.networkObjectIdObjectMap.Remove(synchronizedObject.NetworkObjectId);
	}

	// Token: 0x06002394 RID: 9108 RVA: 0x00062713 File Offset: 0x00060913
	public bool TryGet(ulong networkObjectId, out SynchronizedObject synchronizedObject)
	{
		return this.networkObjectIdObjectMap.TryGetValue(networkObjectId, out synchronizedObject) && synchronizedObject != null;
	}

	// Token: 0x06002395 RID: 9109 RVA: 0x0006272E File Offset: 0x0006092E
	public void Clear()
	{
		this.objects.Clear();
		this.networkObjectIdObjectMap.Clear();
	}

	// Token: 0x04000EBC RID: 3772
	private readonly List<SynchronizedObject> objects = new List<SynchronizedObject>();

	// Token: 0x04000EBD RID: 3773
	private Dictionary<ulong, SynchronizedObject> networkObjectIdObjectMap = new Dictionary<ulong, SynchronizedObject>();
}
