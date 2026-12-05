using System;
using UnityEngine;

// Token: 0x020002D2 RID: 722
public class MinimapMarker : MonoBehaviour
{
	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x06001785 RID: 6021 RVA: 0x00039F6E File Offset: 0x0003816E
	public MinimapIconShape IconShape
	{
		get
		{
			return this.iconShape;
		}
	}

	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x06001786 RID: 6022 RVA: 0x00039F76 File Offset: 0x00038176
	public bool IsTurnedWithObject
	{
		get
		{
			return this.isTurnedWithObject;
		}
	}

	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x06001787 RID: 6023 RVA: 0x00039F7E File Offset: 0x0003817E
	public PlayerTeam Team
	{
		get
		{
			if (this.teamMember == null)
			{
				return PlayerTeam.None;
			}
			return this.teamMember.Team;
		}
	}

	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x06001788 RID: 6024 RVA: 0x00039F98 File Offset: 0x00038198
	public MarkerSector? Sector
	{
		get
		{
			IMinimapOverlay minimapOverlay = this.overlay;
			if (minimapOverlay == null)
			{
				return null;
			}
			return minimapOverlay.MinimapSector;
		}
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x00039FBE File Offset: 0x000381BE
	private void Awake()
	{
		this.teamMember = base.GetComponent<ITeamMember>();
		this.overlay = base.GetComponent<IMinimapOverlay>();
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x00039FD8 File Offset: 0x000381D8
	private void OnEnable()
	{
		MinimapMarkerRegistry.Add(this);
		EventManager.Trigger<MinimapMarkerAdded>(new MinimapMarkerAdded(this));
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x00039FEB File Offset: 0x000381EB
	private void OnDisable()
	{
		MinimapMarkerRegistry.Remove(this);
		EventManager.Trigger<MinimapMarkerRemoved>(new MinimapMarkerRemoved(this));
	}

	// Token: 0x040008D2 RID: 2258
	[Header("Settings")]
	[SerializeField]
	private MinimapIconShape iconShape;

	// Token: 0x040008D3 RID: 2259
	[SerializeField]
	private bool isTurnedWithObject;

	// Token: 0x040008D4 RID: 2260
	private ITeamMember teamMember;

	// Token: 0x040008D5 RID: 2261
	private IMinimapOverlay overlay;
}
