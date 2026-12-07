using System.Collections.Generic;
using UnityEngine;

public class MarkerManager : MonoBehaviourSingleton<MarkerManager>
{
	private readonly EventListener eventListener = new EventListener();

	private readonly Dictionary<string, AreaMarkerPool> areaMarkersBySource = new Dictionary<string, AreaMarkerPool>();

	private readonly Dictionary<string, PathMarker> pathMarkersBySource = new Dictionary<string, PathMarker>();

	private readonly Dictionary<string, SectorMarker> sectorMarkersBySource = new Dictionary<string, SectorMarker>();

	[Header("Prefabs")]
	[SerializeField]
	private GameObject cylinderMarkerPrefab;

	[SerializeField]
	private GameObject boxMarkerPrefab;

	[SerializeField]
	private GameObject pathMarkerPrefab;

	[SerializeField]
	private GameObject sectorMarkerPrefab;

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<AreaMarkersChangeRequested>(OnAreaMarkersChangeRequested);
		eventListener.Subscribe<PathMarkerChangeRequested>(OnPathMarkerChangeRequested);
		eventListener.Subscribe<SectorMarkerChangeRequested>(OnSectorMarkerChangeRequested);
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
		ClearMarkers();
	}

	private void ClearMarkers()
	{
		foreach (AreaMarkerPool value in areaMarkersBySource.Values)
		{
			value.Clear();
		}
		foreach (PathMarker value2 in pathMarkersBySource.Values)
		{
			value2.Clear();
		}
		foreach (SectorMarker value3 in sectorMarkersBySource.Values)
		{
			value3.Clear();
		}
		areaMarkersBySource.Clear();
		pathMarkersBySource.Clear();
		sectorMarkersBySource.Clear();
	}

	private void OnAreaMarkersChangeRequested(AreaMarkersChangeRequested message)
	{
		AreaMarkerPool value;
		bool flag = areaMarkersBySource.TryGetValue(message.Source, out value);
		if (message.Areas.Count == 0)
		{
			if (flag)
			{
				value.Clear();
				areaMarkersBySource.Remove(message.Source);
			}
			return;
		}
		if (!flag)
		{
			value = new AreaMarkerPool(cylinderMarkerPrefab, boxMarkerPrefab);
			areaMarkersBySource.Add(message.Source, value);
		}
		value.Show(message.Areas);
	}

	private void OnPathMarkerChangeRequested(PathMarkerChangeRequested message)
	{
		PathMarker value;
		bool flag = pathMarkersBySource.TryGetValue(message.Source, out value);
		if (message.Points.Count == 0)
		{
			if (flag)
			{
				value.Clear();
				pathMarkersBySource.Remove(message.Source);
			}
			return;
		}
		if (!flag)
		{
			value = new PathMarker(pathMarkerPrefab);
			pathMarkersBySource.Add(message.Source, value);
		}
		value.Show(message.Points);
	}

	private void OnSectorMarkerChangeRequested(SectorMarkerChangeRequested message)
	{
		SectorMarker value;
		bool flag = sectorMarkersBySource.TryGetValue(message.Source, out value);
		if (!message.Sector.HasValue)
		{
			if (flag)
			{
				value.Clear();
				sectorMarkersBySource.Remove(message.Source);
			}
			return;
		}
		if (!flag)
		{
			value = new SectorMarker(sectorMarkerPrefab);
			sectorMarkersBySource.Add(message.Source, value);
		}
		value.Show(message.Sector.Value);
	}

	private void OnClientStopped(ClientStopped message)
	{
		ClearMarkers();
	}
}
