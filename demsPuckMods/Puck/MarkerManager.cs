using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002CA RID: 714
public class MarkerManager : MonoBehaviourSingleton<MarkerManager>
{
	// Token: 0x06001748 RID: 5960 RVA: 0x000390B8 File Offset: 0x000372B8
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<AreaMarkersChangeRequested>(new Action<AreaMarkersChangeRequested>(this.OnAreaMarkersChangeRequested));
		this.eventListener.Subscribe<PathMarkerChangeRequested>(new Action<PathMarkerChangeRequested>(this.OnPathMarkerChangeRequested));
		this.eventListener.Subscribe<SectorMarkerChangeRequested>(new Action<SectorMarkerChangeRequested>(this.OnSectorMarkerChangeRequested));
		this.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(this.OnClientStopped));
	}

	// Token: 0x06001749 RID: 5961 RVA: 0x00039127 File Offset: 0x00037327
	private void OnDestroy()
	{
		this.eventListener.Dispose();
		this.ClearMarkers();
	}

	// Token: 0x0600174A RID: 5962 RVA: 0x0003913C File Offset: 0x0003733C
	private void ClearMarkers()
	{
		foreach (AreaMarkerPool areaMarkerPool in this.areaMarkersBySource.Values)
		{
			areaMarkerPool.Clear();
		}
		foreach (PathMarker pathMarker in this.pathMarkersBySource.Values)
		{
			pathMarker.Clear();
		}
		foreach (SectorMarker sectorMarker in this.sectorMarkersBySource.Values)
		{
			sectorMarker.Clear();
		}
		this.areaMarkersBySource.Clear();
		this.pathMarkersBySource.Clear();
		this.sectorMarkersBySource.Clear();
	}

	// Token: 0x0600174B RID: 5963 RVA: 0x0003923C File Offset: 0x0003743C
	private void OnAreaMarkersChangeRequested(AreaMarkersChangeRequested message)
	{
		AreaMarkerPool areaMarkerPool;
		bool flag = this.areaMarkersBySource.TryGetValue(message.Source, out areaMarkerPool);
		if (message.Areas.Count == 0)
		{
			if (flag)
			{
				areaMarkerPool.Clear();
				this.areaMarkersBySource.Remove(message.Source);
			}
			return;
		}
		if (!flag)
		{
			areaMarkerPool = new AreaMarkerPool(this.cylinderMarkerPrefab, this.boxMarkerPrefab);
			this.areaMarkersBySource.Add(message.Source, areaMarkerPool);
		}
		areaMarkerPool.Show(message.Areas);
	}

	// Token: 0x0600174C RID: 5964 RVA: 0x000392C0 File Offset: 0x000374C0
	private void OnPathMarkerChangeRequested(PathMarkerChangeRequested message)
	{
		PathMarker pathMarker;
		bool flag = this.pathMarkersBySource.TryGetValue(message.Source, out pathMarker);
		if (message.Points.Count == 0)
		{
			if (flag)
			{
				pathMarker.Clear();
				this.pathMarkersBySource.Remove(message.Source);
			}
			return;
		}
		if (!flag)
		{
			pathMarker = new PathMarker(this.pathMarkerPrefab);
			this.pathMarkersBySource.Add(message.Source, pathMarker);
		}
		pathMarker.Show(message.Points);
	}

	// Token: 0x0600174D RID: 5965 RVA: 0x0003933C File Offset: 0x0003753C
	private void OnSectorMarkerChangeRequested(SectorMarkerChangeRequested message)
	{
		SectorMarker sectorMarker;
		bool flag = this.sectorMarkersBySource.TryGetValue(message.Source, out sectorMarker);
		if (message.Sector == null)
		{
			if (flag)
			{
				sectorMarker.Clear();
				this.sectorMarkersBySource.Remove(message.Source);
			}
			return;
		}
		if (!flag)
		{
			sectorMarker = new SectorMarker(this.sectorMarkerPrefab);
			this.sectorMarkersBySource.Add(message.Source, sectorMarker);
		}
		sectorMarker.Show(message.Sector.Value);
	}

	// Token: 0x0600174E RID: 5966 RVA: 0x000393C3 File Offset: 0x000375C3
	private void OnClientStopped(ClientStopped message)
	{
		this.ClearMarkers();
	}

	// Token: 0x040008AD RID: 2221
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040008AE RID: 2222
	private readonly Dictionary<string, AreaMarkerPool> areaMarkersBySource = new Dictionary<string, AreaMarkerPool>();

	// Token: 0x040008AF RID: 2223
	private readonly Dictionary<string, PathMarker> pathMarkersBySource = new Dictionary<string, PathMarker>();

	// Token: 0x040008B0 RID: 2224
	private readonly Dictionary<string, SectorMarker> sectorMarkersBySource = new Dictionary<string, SectorMarker>();

	// Token: 0x040008B1 RID: 2225
	[Header("Prefabs")]
	[SerializeField]
	private GameObject cylinderMarkerPrefab;

	// Token: 0x040008B2 RID: 2226
	[SerializeField]
	private GameObject boxMarkerPrefab;

	// Token: 0x040008B3 RID: 2227
	[SerializeField]
	private GameObject pathMarkerPrefab;

	// Token: 0x040008B4 RID: 2228
	[SerializeField]
	private GameObject sectorMarkerPrefab;
}
