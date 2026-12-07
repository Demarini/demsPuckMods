using UnityEngine;

public class MinimapMarker : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private MinimapIconShape iconShape;

	[SerializeField]
	private bool isTurnedWithObject;

	private ITeamMember teamMember;

	private IMinimapOverlay overlay;

	public MinimapIconShape IconShape => iconShape;

	public bool IsTurnedWithObject => isTurnedWithObject;

	public PlayerTeam Team
	{
		get
		{
			if (teamMember == null)
			{
				return PlayerTeam.None;
			}
			return teamMember.Team;
		}
	}

	public MarkerSector? Sector => overlay?.MinimapSector;

	private void Awake()
	{
		teamMember = GetComponent<ITeamMember>();
		overlay = GetComponent<IMinimapOverlay>();
	}

	private void OnEnable()
	{
		MinimapMarkerRegistry.Add(this);
		EventManager.Trigger(new MinimapMarkerAdded(this));
	}

	private void OnDisable()
	{
		MinimapMarkerRegistry.Remove(this);
		EventManager.Trigger(new MinimapMarkerRemoved(this));
	}
}
