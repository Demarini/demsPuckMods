using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class TapeModel : ItemModel
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TapeModel");

	[Header("References")]
	[SerializeField]
	private StickMesh tapeSource;

	[SerializeField]
	private TapeRollRenderer tapeRolls;

	public override void Show(Item item)
	{
		StickTape tape = tapeSource.GetTape(item.id);
		if (tape == null)
		{
			Logger.Error($"Failed to show tape {item.id}: {tapeSource.name} has no such tape");
			return;
		}
		tapeRolls.SetPatterns(tape.ShaftPattern, tape.BladePattern);
	}
}
