using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class SynchronizedObjectSnapshot
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SynchronizedObjectSnapshot");

	private List<SynchronizedObject> objects = new List<SynchronizedObject>();

	private List<Vector3> positions = new List<Vector3>();

	private List<SynchronizedObjectDecodedData> decodedData = new List<SynchronizedObjectDecodedData>();

	public int Count => decodedData.Count;

	public Vector3 GetPosition(int index)
	{
		return positions[index];
	}

	public bool GetUsesLod(int index)
	{
		return objects[index].UseLod;
	}

	public bool GetUsesCulling(int index)
	{
		return objects[index].UseCulling;
	}

	public SynchronizedObjectData GetData(int index)
	{
		return decodedData[index].Data;
	}

	public SynchronizedObjectDecodedData GetDecodedData(int index)
	{
		return decodedData[index];
	}

	public void Capture(SynchronizedObjectRegistry registry)
	{
		objects.Clear();
		positions.Clear();
		decodedData.Clear();
		IReadOnlyList<SynchronizedObject> readOnlyList = registry.Objects;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			SynchronizedObject synchronizedObject = readOnlyList[i];
			if ((bool)synchronizedObject)
			{
				ulong networkObjectId = synchronizedObject.NetworkObjectId;
				if (networkObjectId > 65535)
				{
					Logger.Error($"NetworkObjectId {networkObjectId} does not fit in a synchronization record and was skipped");
					continue;
				}
				SynchronizedObjectPose pose = synchronizedObject.GetPose();
				objects.Add(synchronizedObject);
				positions.Add(pose.Position);
				decodedData.Add(new SynchronizedObjectDecodedData(new SynchronizedObjectData(networkObjectId, pose.Position, pose.Rotation, pose.LinearVelocity, pose.AngularVelocity)));
			}
		}
	}

	public void Clear()
	{
		objects.Clear();
		positions.Clear();
		decodedData.Clear();
	}
}
