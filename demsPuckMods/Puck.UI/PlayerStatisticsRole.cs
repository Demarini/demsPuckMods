using System.Collections.Generic;
using System.Linq;
using UI;
using UnityEngine.UIElements;

public class PlayerStatisticsRole<TStatistics> where TStatistics : RoleStatistics
{
	private readonly Label captionLabel;

	private readonly StatisticRow<TStatistics>[] headlineRows;

	private readonly StatBlock[] headline;

	private readonly TableRows<StatisticRow<TStatistics>>[] lists;

	private TStatistics statistics;

	public Tab Tab { get; }

	public bool HasPlayed => PlayerStatisticsPanel.HasPlayed(statistics);

	public PlayerStatisticsRole(Tab tab, StatisticRow<TStatistics>[] headlineRows, StatisticRow<TStatistics>[] listRows)
	{
		Tab = tab;
		this.headlineRows = headlineRows;
		captionLabel = AddCaptionLabel();
		headline = BuildHeadline();
		lists = BindLists(listRows);
	}

	public void Paint(TStatistics statistics)
	{
		this.statistics = statistics;
		captionLabel.text = (HasPlayed ? StatisticRows.FormatTimeOnIce(statistics.timeOnIce) : "NO DATA");
		Tab.SetEnabled(HasPlayed);
		Tab.tabHeader.SetEnabled(HasPlayed);
		for (int i = 0; i < headlineRows.Length; i++)
		{
			headline[i].Value = StatisticRows.Format(headlineRows[i], statistics);
		}
		TableRows<StatisticRow<TStatistics>>[] array = lists;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].UpdateAll();
		}
	}

	private Label AddCaptionLabel()
	{
		Label label = new Label
		{
			name = "CaptionLabel",
			pickingMode = PickingMode.Ignore
		};
		Tab.tabHeader.Insert(0, label);
		return label;
	}

	private StatBlock[] BuildHeadline()
	{
		VisualElement visualElement = Tab.Q("Headline");
		StatBlock[] array = headlineRows.Select((StatisticRow<TStatistics> row) => new StatBlock
		{
			Caption = row.Name
		}).ToArray();
		visualElement.Clear();
		StatBlock[] array2 = array;
		foreach (StatBlock statBlock in array2)
		{
			statBlock.AddToClassList("sunken");
			statBlock.AddToClassList("large");
			visualElement.Add(statBlock);
		}
		return array;
	}

	private TableRows<StatisticRow<TStatistics>>[] BindLists(StatisticRow<TStatistics>[] rows)
	{
		List<Table> list = Tab.Q("Lists").Query<Table>().ToList();
		int rowsPerTable = (rows.Length + list.Count - 1) / list.Count;
		return list.Select((Table table, int index) => StatisticRows.Bind(table, rows.Skip(index * rowsPerTable).Take(rowsPerTable).ToArray(), () => statistics)).ToArray();
	}
}
