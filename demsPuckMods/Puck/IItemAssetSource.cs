using System.Collections.Generic;

public interface IItemAssetSource
{
	IEnumerable<int> GetItemIds();
}
