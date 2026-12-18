using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[RequireComponent(typeof(MeshRendererTexturer))]
[ExecuteInEditMode]
public class JerseyTexturer : MonoBehaviour, IItemAssetSource
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("JerseyTexturer");

	[Header("References")]
	[SerializeField]
	private List<Jersey> jerseys = new List<Jersey>();

	private MeshRendererTexturer meshRendererTexturer;

	protected virtual void Awake()
	{
		meshRendererTexturer = GetComponent<MeshRendererTexturer>();
	}

	public IEnumerable<int> GetItemIds()
	{
		return from jersey in jerseys
			where jersey.IsDrawable
			select jersey.ID;
	}

	public void SetJerseyID(int jerseyID, PlayerTeam team)
	{
		Jersey jersey = jerseys.Find((Jersey j) => j.ID == jerseyID && j.IsForTeam(team));
		if (jersey == null)
		{
			Logger.Warning($"Tried to set invalid jerseyID {jerseyID} for team {team}");
		}
		else
		{
			meshRendererTexturer.SetTexture(jersey.Texture);
		}
	}
}
