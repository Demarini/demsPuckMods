using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class StringUtils
{
	private const string UnparsedLessThanSign = "<noparse><</noparse>";

	public static string FilterStringNotLetters(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			if (char.IsLetter(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static string FilterStringNotLettersOrSpaces(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		for (int i = 0; i < text.Length; i += ((!char.IsSurrogatePair(text, i)) ? 1 : 2))
		{
			if (char.IsLetter(text, i) || text[i] == ' ')
			{
				stringBuilder.Append(text, i, (!char.IsSurrogatePair(text, i)) ? 1 : 2);
			}
		}
		return stringBuilder.ToString();
	}

	public static bool IsDigits(string text)
	{
		foreach (char c in text)
		{
			if (c < '0' || c > '9')
			{
				return false;
			}
		}
		return true;
	}

	public static int? ParseDigits(string text)
	{
		if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	public static string FilterStringNotDigits(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			if (char.IsDigit(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static string FilterStringSpecialCharacters(string text, string[] characterWhitelist = null, string[] characterBlacklist = null)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(text);
		while (textElementEnumerator.MoveNext())
		{
			string textElement = textElementEnumerator.GetTextElement();
			if (characterBlacklist == null || !characterBlacklist.Contains(textElement))
			{
				UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(textElement, 0);
				if (textElement.All(char.IsLetterOrDigit) || textElement.All(char.IsWhiteSpace) || unicodeCategory == UnicodeCategory.ConnectorPunctuation || unicodeCategory == UnicodeCategory.DashPunctuation || unicodeCategory == UnicodeCategory.OpenPunctuation || unicodeCategory == UnicodeCategory.ClosePunctuation || unicodeCategory == UnicodeCategory.InitialQuotePunctuation || unicodeCategory == UnicodeCategory.FinalQuotePunctuation || unicodeCategory == UnicodeCategory.OtherPunctuation || unicodeCategory == UnicodeCategory.MathSymbol || unicodeCategory == UnicodeCategory.CurrencySymbol || (characterWhitelist != null && characterWhitelist.Contains(textElement)))
				{
					stringBuilder.Append(textElement);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static string Capitalize(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return char.ToUpperInvariant(text[0]) + text.Substring(1);
		}
		return text;
	}

	public static string FlattenToSingleLine(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			stringBuilder.Append(IsLineBreakOrControl(c) ? ' ' : c);
		}
		return stringBuilder.ToString();
	}

	public static bool HasControlCharacter(string text)
	{
		for (int i = 0; i < text.Length; i++)
		{
			if (char.IsControl(text[i]))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsLineBreakOrControl(char character)
	{
		UnicodeCategory unicodeCategory = char.GetUnicodeCategory(character);
		if (unicodeCategory != UnicodeCategory.Control && unicodeCategory != UnicodeCategory.LineSeparator)
		{
			return unicodeCategory == UnicodeCategory.ParagraphSeparator;
		}
		return true;
	}

	public static string EscapeRichText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		return text.Replace("<", "<noparse><</noparse>");
	}

	public static string FilterStringRichText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		string[] richTextTags = new string[37]
		{
			"a", "align", "allcaps", "alpha", "b", "br", "color", "cspace", "font", "font-weight",
			"gradient", "i", "indent", "line-height", "line-indent", "link", "lowercase", "margin", "margin-left", "margin-right",
			"mark", "mspace", "nobr", "noparse", "pos", "s", "size", "smallcaps", "space", "sprite",
			"style", "sub", "sup", "u", "uppercase", "voffset", "width"
		};
		string text2 = "#[0-9a-fA-F]*";
		string text3 = "\\w+(?:-\\w+)?";
		string text4 = "(?:[\\s=][^>]*)?";
		string pattern = "</?(" + text2 + "|" + text3 + ")" + text4 + ">";
		MatchEvaluator evaluator = delegate(Match match)
		{
			string text7 = match.Groups[1].Value.ToLower();
			if (text7.StartsWith("#"))
			{
				return string.Empty;
			}
			return richTextTags.Contains(text7) ? string.Empty : match.Value;
		};
		string text5 = text;
		string text6;
		do
		{
			text6 = text5;
			text5 = Regex.Replace(text6, pattern, evaluator, RegexOptions.IgnoreCase);
		}
		while (text5 != text6);
		return text5;
	}

	public static string WrapInColor(string text, string color)
	{
		if (string.IsNullOrEmpty(color))
		{
			return text;
		}
		return "<color=" + color + ">" + text + "</color>";
	}

	public static bool FitsInUtf8Bytes(string text, int maxBytes)
	{
		return Encoding.UTF8.GetByteCount(text) <= maxBytes;
	}

	public static List<string> ChunkLinesByByteBudget(IReadOnlyList<string> lines, int maxBytes)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (string line in lines)
		{
			int byteCount = Encoding.UTF8.GetByteCount(line);
			int num2 = ((stringBuilder.Length > 0) ? 1 : 0);
			if (stringBuilder.Length > 0 && num + num2 + byteCount > maxBytes)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				num = 0;
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('\n');
				num++;
			}
			stringBuilder.Append(line);
			num += byteCount;
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}
}
