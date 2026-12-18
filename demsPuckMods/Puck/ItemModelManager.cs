using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class ItemModelManager : MonoBehaviourSingleton<ItemModelManager>
{
	[Header("Prefabs")]
	[SerializeField]
	private SerializedDictionary<string, ItemModel> modelsByItemType = new SerializedDictionary<string, ItemModel>();

	public override void Awake()
	{
		base.Awake();
		foreach (KeyValuePair<string, ItemModel> item in modelsByItemType)
		{
			ItemModelCatalog.Add(item.Key, item.Value);
		}
	}

	private void OnDestroy()
	{
		foreach (string key in modelsByItemType.Keys)
		{
			ItemModelCatalog.Remove(key);
		}
	}
}
