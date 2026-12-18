using System;
using UI;
using UnityEngine.UIElements;

public static class ScoreboardRows
{
	public static TableRows<TKey> Bind<TKey>(Table table, VisualTreeAsset mmrAsset, Func<TKey, ScoreboardEntry> getEntry, Action<TKey, VisualElement> updateRow = null)
	{
		TableRows<TKey> tableRows = new TableRows<TKey>(table, delegate(TKey key, VisualElement row)
		{
			UpdateRow(getEntry(key), row);
			updateRow?.Invoke(key, row);
		});
		tableRows.BindText("Position", (TKey key) => getEntry(key).Position);
		tableRows.BindCell("Username", BuildUsernameCell, delegate(TKey key, VisualElement cell)
		{
			UpdateUsernameCell(getEntry(key), cell);
		});
		tableRows.BindCell("Mmr", delegate(VisualElement cell)
		{
			Mmr.AddSmall(cell, mmrAsset);
		}, delegate(TKey key, VisualElement cell)
		{
			UpdateMmrCell(getEntry(key), cell);
		});
		BindStatistic(tableRows, "Goals", getEntry, (ScoreboardEntry entry) => entry.Goals);
		BindStatistic(tableRows, "Assists", getEntry, (ScoreboardEntry entry) => entry.Assists);
		BindStatistic(tableRows, "Points", getEntry, (ScoreboardEntry entry) => entry.Goals + entry.Assists);
		BindStatistic(tableRows, "ShotsOnGoal", getEntry, (ScoreboardEntry entry) => entry.ShotsOnGoal);
		tableRows.BindText("SavePercentage", (TKey key) => GetSavePercentageText(getEntry(key)));
		tableRows.BindText("Ping", (TKey key) => GetPingText(getEntry(key)));
		return tableRows;
	}

	private static void BindStatistic<TKey>(TableRows<TKey> rows, string column, Func<TKey, ScoreboardEntry> getEntry, Func<ScoreboardEntry, int> getValue)
	{
		rows.BindText(column, (TKey key) => GetStatisticText(getEntry(key), getValue));
	}

	private static void UpdateRow(ScoreboardEntry entry, VisualElement row)
	{
		UIUtils.SetTeamClass(row, entry.Team);
		UIUtils.SetStatusClasses(row, entry.SupporterLevel, entry.AdminLevel);
		row.EnableInClassList("muted", entry.IsMuted);
		row.EnableInClassList("simulatedPing", entry.IsPingSimulated);
	}

	private static void BuildUsernameCell(VisualElement cell)
	{
		cell.Add(new VisualElement
		{
			name = "MuteIcon"
		});
		cell.Add(new VisualElement
		{
			name = "SupporterIcon"
		});
		cell.Add(new Label
		{
			name = "UsernameLabel"
		});
	}

	private static void UpdateUsernameCell(ScoreboardEntry entry, VisualElement cell)
	{
		cell.Q<Label>("UsernameLabel").text = entry.Name;
	}

	private static void UpdateMmrCell(ScoreboardEntry entry, VisualElement cell)
	{
		Mmr mmr = cell.Q<Mmr>();
		mmr.Value = entry.Mmr;
		mmr.Change = entry.MmrChange;
	}

	private static string GetStatisticText(ScoreboardEntry entry, Func<ScoreboardEntry, int> getValue)
	{
		if (!PlayerUtils.IsPlayingTeam(entry.Team))
		{
			return string.Empty;
		}
		return UIUtils.FormatCount(getValue(entry));
	}

	private static string GetSavePercentageText(ScoreboardEntry entry)
	{
		if (!PlayerUtils.IsPlayingTeam(entry.Team))
		{
			return string.Empty;
		}
		return UIUtils.FormatSavePercentage(entry.Saves, entry.GoalsAgainst);
	}

	private static string GetPingText(ScoreboardEntry entry)
	{
		long? ping = entry.Ping;
		if (ping.HasValue)
		{
			long valueOrDefault = ping.GetValueOrDefault();
			return UIUtils.FormatPing(valueOrDefault);
		}
		return "-";
	}
}
