using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

public sealed class DiagnosticsTable
{
	private const string LinePrefix = "Diagnostics ";

	private const string ColumnSeparator = "  ";

	private const int SectionWidth = 12;

	private const int ColumnWidth = 12;

	private readonly string section;

	private readonly List<string> columns = new List<string>();

	private readonly List<bool> leftAlignedColumns = new List<bool>();

	private readonly List<List<string>> rows = new List<List<string>>();

	public DiagnosticsTable(string section)
	{
		this.section = section;
	}

	public DiagnosticsTable AddRow()
	{
		rows.Add(new List<string>());
		return this;
	}

	public DiagnosticsTable Add(string column, float value)
	{
		return AddCell(column, value.ToString("F1", CultureInfo.InvariantCulture), leftAligned: false);
	}

	public DiagnosticsTable Add(string column, double value)
	{
		return Add(column, (float)value);
	}

	public DiagnosticsTable Add(string column, long value)
	{
		return AddCell(column, value.ToString(CultureInfo.InvariantCulture), leftAligned: false);
	}

	public DiagnosticsTable Add(string column, ulong value)
	{
		return AddCell(column, value.ToString(CultureInfo.InvariantCulture), leftAligned: false);
	}

	public DiagnosticsTable Add(string column, string value)
	{
		return AddCell(column, value, leftAligned: true);
	}

	public static string[] DescribeReport(string title, params DiagnosticsTable[] tables)
	{
		DiagnosticsTable[] array = tables.Where((DiagnosticsTable table) => table.rows.Count > 0).ToArray();
		if (array.Length == 0)
		{
			return Array.Empty<string>();
		}
		string element = new string(' ', array[0].GetFirstHeaderIndent()) + title + " diagnostics";
		return array.SelectMany((DiagnosticsTable table) => table.DescribeLines()).Prepend(element).ToArray();
	}

	private IEnumerable<string> DescribeLines()
	{
		int[] widths = GetWidths();
		return rows.Select((List<string> row) => DescribeLine(row, widths)).Prepend(DescribeLine(columns, widths));
	}

	private int[] GetWidths()
	{
		return columns.Select((string column, int i) => Math.Max(12, Math.Max(column.Length, rows.Max((List<string> row) => row[i].Length)))).ToArray();
	}

	private int GetFirstHeaderIndent()
	{
		int num = ((!leftAlignedColumns[0]) ? (GetWidths()[0] - columns[0].Length) : 0);
		return "Diagnostics ".Length + 12 + "  ".Length + num;
	}

	private DiagnosticsTable AddCell(string column, string value, bool leftAligned)
	{
		List<string> list = rows[rows.Count - 1];
		if (rows.Count == 1)
		{
			columns.Add(column);
			leftAlignedColumns.Add(leftAligned);
		}
		else if (list.Count >= columns.Count || columns[list.Count] != column)
		{
			throw new ArgumentException("Diagnostics " + section + " rows must add the same columns in the same order");
		}
		list.Add(value);
		return this;
	}

	private string DescribeLine(List<string> cells, int[] widths)
	{
		StringBuilder stringBuilder = new StringBuilder("Diagnostics ").Append(section.PadRight(12));
		for (int i = 0; i < cells.Count; i++)
		{
			string value = (leftAlignedColumns[i] ? cells[i].PadRight(widths[i]) : cells[i].PadLeft(widths[i]));
			stringBuilder.Append("  ").Append(value);
		}
		return stringBuilder.ToString().TrimEnd();
	}
}
