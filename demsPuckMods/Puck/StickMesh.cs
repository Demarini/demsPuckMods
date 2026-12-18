using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class StickMesh : MonoBehaviour, IItemAssetSource
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("StickMesh");

	[Header("Settings")]
	[SerializeField]
	private List<StickSkin> skins = new List<StickSkin>();

	[SerializeField]
	private List<StickTape> tapes = new List<StickTape>();

	[Header("References")]
	[SerializeField]
	private MeshRenderer stickMeshRenderer;

	[SerializeField]
	private TapeRenderer shaftTapeRenderer;

	[SerializeField]
	private TapeRenderer bladeTapeRenderer;

	[Space(20f)]
	[SerializeField]
	private Collider shaftCollider;

	[SerializeField]
	private Collider bladeCollider;

	[HideInInspector]
	public Collider ShaftCollider => shaftCollider;

	[HideInInspector]
	public Collider BladeCollider => bladeCollider;

	[HideInInspector]
	public TapeRenderer ShaftTapeRenderer => shaftTapeRenderer;

	[HideInInspector]
	public TapeRenderer BladeTapeRenderer => bladeTapeRenderer;

	[HideInInspector]
	public IReadOnlyList<StickTape> Tapes => tapes;

	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(stickMeshRenderer.material);
	}

	public IEnumerable<int> GetItemIds()
	{
		return (from skin in skins
			where skin.IsDrawable
			select skin.ID).Concat(from tape in tapes
			where tape.IsDrawable
			select tape.ID);
	}

	public StickTape GetTape(int tapeID)
	{
		return tapes.Find((StickTape tape) => tape.ID == tapeID && tape.IsDrawable);
	}

	public void SetSkinID(int skinID, PlayerTeam team)
	{
		StickSkin stickSkin = skins.Find((StickSkin s) => s.ID == skinID && s.IsForTeam(team));
		if (stickSkin == null)
		{
			Logger.Warning($"Tried to set invalid skinID {skinID}");
		}
		else
		{
			RendererUtils.SwapMaterial(stickMeshRenderer, stickSkin.Material);
		}
	}

	public void SetShaftTapeID(int shaftTapeID)
	{
		SetTapeID(shaftTapeRenderer, shaftTapeID, (StickTape tape) => tape.ShaftPattern);
	}

	public void SetBladeTapeID(int bladeTapeID)
	{
		SetTapeID(bladeTapeRenderer, bladeTapeID, (StickTape tape) => tape.BladePattern);
	}

	private void SetTapeID(TapeRenderer tapeRenderer, int tapeID, Func<StickTape, TapePattern> getPattern)
	{
		if (tapeID == -1)
		{
			tapeRenderer.SetPattern(null);
			return;
		}
		StickTape tape = GetTape(tapeID);
		if (tape == null)
		{
			Logger.Warning($"Tried to set invalid tapeID {tapeID} on {tapeRenderer.name}");
		}
		else
		{
			tapeRenderer.SetPattern(getPattern(tape));
		}
	}
}
