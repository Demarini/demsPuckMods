using UnityEngine;

public class StickSkinModel : ItemModel
{
	[Header("References")]
	[SerializeField]
	private StickMesh attackerStickMesh;

	[SerializeField]
	private StickMesh goalieStickMesh;

	public override void Show(Item item)
	{
		bool flag = SettingsManager.Role == PlayerRole.Goalie;
		bool flag2 = (ItemUtils.IsForRole(item, SettingsManager.Role) ? flag : (!flag));
		StickMesh obj = (flag2 ? goalieStickMesh : attackerStickMesh);
		attackerStickMesh.gameObject.SetActive(!flag2);
		goalieStickMesh.gameObject.SetActive(flag2);
		obj.SetSkinID(item.id, SettingsManager.Team);
	}
}
