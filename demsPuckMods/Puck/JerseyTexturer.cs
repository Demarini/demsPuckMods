using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[RequireComponent(typeof(MeshRendererTexturer))]
[ExecuteInEditMode]
public class JerseyTexturer : MonoBehaviour
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("JerseyTexturer");

	[Header("References")]
	[SerializeField]
	private List<Jersey> jerseys = new List<Jersey>();

	private MeshRendererTexturer meshRendererTexturer;

	protected virtual void Awake()
	{
		meshRendererTexturer = GetComponent<MeshRendererTexturer>();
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
