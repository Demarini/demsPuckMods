using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020003FC RID: 1020
public class SynchronizedObjectSnapshot
{
	// Token: 0x1700058A RID: 1418
	// (get) Token: 0x06002343 RID: 9027 RVA: 0x00061355 File Offset: 0x0005F555
	public int Count
	{
		get
		{
			return this.data.Count;
		}
	}

	// Token: 0x06002344 RID: 9028 RVA: 0x00061362 File Offset: 0x0005F562
	public Vector3 GetPosition(int index)
	{
		return this.positions[index];
	}

	// Token: 0x06002345 RID: 9029 RVA: 0x00061370 File Offset: 0x0005F570
	public bool GetUsesLod(int index)
	{
		return this.objects[index].UseLod;
	}

	// Token: 0x06002346 RID: 9030 RVA: 0x00061383 File Offset: 0x0005F583
	public bool GetUsesCulling(int index)
	{
		return this.objects[index].UseCulling;
	}

	// Token: 0x06002347 RID: 9031 RVA: 0x00061396 File Offset: 0x0005F596
	public SynchronizedObjectData GetData(int index)
	{
		return this.data[index];
	}

	// Token: 0x06002348 RID: 9032 RVA: 0x000613A4 File Offset: 0x0005F5A4
	public void Capture(SynchronizedObjectRegistry registry)
	{
		this.objects.Clear();
		this.positions.Clear();
		this.data.Clear();
		IReadOnlyList<SynchronizedObject> readOnlyList = registry.Objects;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			SynchronizedObject synchronizedObject = readOnlyList[i];
			if (synchronizedObject)
			{
				ulong networkObjectId = synchronizedObject.NetworkObjectId;
				if (networkObjectId > 65535UL)
				{
					SynchronizedObjectSnapshot.Logger.Error(string.Format("NetworkObjectId {0} does not fit in a synchronization record and was skipped", networkObjectId));
				}
				else
				{
					SynchronizedObjectPose pose = synchronizedObject.GetPose();
					this.objects.Add(synchronizedObject);
					this.positions.Add(pose.Position);
					this.data.Add(new SynchronizedObjectData(networkObjectId, pose.Position, pose.Rotation, pose.LinearVelocity, pose.AngularVelocity));
				}
			}
		}
	}

	// Token: 0x06002349 RID: 9033 RVA: 0x0006147F File Offset: 0x0005F67F
	public void Clear()
	{
		this.objects.Clear();
		this.positions.Clear();
		this.data.Clear();
	}

	// Token: 0x04000E8E RID: 3726
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SynchronizedObjectSnapshot");

	// Token: 0x04000E8F RID: 3727
	private List<SynchronizedObject> objects = new List<SynchronizedObject>();

	// Token: 0x04000E90 RID: 3728
	private List<Vector3> positions = new List<Vector3>();

	// Token: 0x04000E91 RID: 3729
	private List<SynchronizedObjectData> data = new List<SynchronizedObjectData>();
}
