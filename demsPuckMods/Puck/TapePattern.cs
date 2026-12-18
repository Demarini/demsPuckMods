using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Tape Pattern", menuName = "Puck/Tape Pattern")]
public class TapePattern : ScriptableObject
{
	[SerializeField]
	private List<TapeLayer> layers = new List<TapeLayer>();

	public IReadOnlyList<TapeLayer> Layers => layers;

	public bool IsDrawable
	{
		get
		{
			if (layers.Count > 0)
			{
				return layers.TrueForAll((TapeLayer layer) => layer.IsDrawable);
			}
			return false;
		}
	}

	public static TapePattern Create(IEnumerable<TapeLayer> layers)
	{
		TapePattern tapePattern = ScriptableObject.CreateInstance<TapePattern>();
		tapePattern.layers = layers.ToList();
		return tapePattern;
	}
}
