using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Unity.Scripting.LifecycleManagement;

public class ProfanityMatcher
{
	private enum PatternNodeKind
	{
		Literal,
		Optional,
		Wildcard
	}

	private sealed record PatternNode(PatternNodeKind Kind, IReadOnlyList<int> CodePoints, PatternNode Child)
	{
		public static PatternNode Literal(IReadOnlyList<int> codePoints)
		{
			return new PatternNode(PatternNodeKind.Literal, codePoints, null);
		}

		public static PatternNode Optional(PatternNode child)
		{
			return new PatternNode(PatternNodeKind.Optional, null, child);
		}

		public static PatternNode Wildcard()
		{
			return new PatternNode(PatternNodeKind.Wildcard, null, null);
		}
	}

	private sealed record Pattern(IReadOnlyList<PatternNode> Nodes, bool RequireWordBoundaryAtStart, bool RequireWordBoundaryAtEnd);

	private readonly record struct TransformedText(string Text, List<int> OriginalIndices);

	private readonly record struct Interval(int Lower, int Upper);

	private readonly record struct CompiledPattern(string Phrase, Regex Regex);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<int, double> BlacklistDuplicateThresholds = ((IEnumerable<char>)"beolsg").ToDictionary((Func<char, int>)((char letter) => letter), (Func<char, double>)((char letter) => 2.0));

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Func<int, int?> ToAsciiLowerCase = (int codePoint) => (codePoint >= 65 && codePoint <= 90) ? (codePoint ^ 0x20) : codePoint;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<int, double> WhitelistDuplicateThresholds = new Dictionary<int, double> { { 32, 1.0 } };

	private static readonly string[] SpecialPatternCharacters = new string[4] { "[", "]", "?", "|" };

	private static readonly string[] EscapablePatternCharacters = new string[5] { "\\", "[", "]", "?", "|" };

	private const string AsciiWordBoundary = "(?:(?<=[A-Za-z0-9_])(?![A-Za-z0-9_])|(?<![A-Za-z0-9_])(?=[A-Za-z0-9_]))";

	private readonly List<CompiledPattern> patterns;

	private readonly List<string> whitelistedTerms;

	private readonly Func<int, int?> remapConfusables;

	private readonly Func<int, int?> remapLeetSpeak;

	public ProfanityMatcher(ProfanityFilterData data)
	{
		patterns = data.Phrases.SelectMany((KeyValuePair<string, ProfanityFilterPhrase> phrase) => phrase.Value.Patterns.Select((string source) => new CompiledPattern(phrase.Key, CompilePattern(ParsePattern(source))))).ToList();
		whitelistedTerms = data.Phrases.SelectMany((KeyValuePair<string, ProfanityFilterPhrase> phrase) => phrase.Value.WhitelistedTerms).ToList();
		if (whitelistedTerms.Any((string term) => term.Length == 0))
		{
			throw new ArgumentException("Whitelisted terms must not be empty");
		}
		remapConfusables = CreateRemapTransformer(data.Confusables);
		remapLeetSpeak = CreateRemapTransformer(data.LeetSpeak);
	}

	public string GetMatchedPhrase(string input)
	{
		using (IEnumerator<ProfanityMatch> enumerator = GetMatches(input).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.Phrase;
			}
		}
		return null;
	}

	public IEnumerable<ProfanityMatch> GetMatches(string input)
	{
		TransformedText transformed = TransformForBlacklist(input);
		List<Interval> whitelistedIntervals = null;
		foreach (CompiledPattern pattern in patterns)
		{
			Match match = pattern.Regex.Match(transformed.Text);
			while (match.Success)
			{
				int start = transformed.OriginalIndices[match.Index];
				int end = GetOriginalEndIndex(input, transformed.OriginalIndices, match.Index + match.Length - 1);
				if (whitelistedIntervals == null)
				{
					whitelistedIntervals = GetWhitelistedIntervals(input);
				}
				if (!whitelistedIntervals.Any((Interval interval) => interval.Lower <= start && end <= interval.Upper))
				{
					yield return new ProfanityMatch(pattern.Phrase, start, end - start + 1);
				}
				match = match.NextMatch();
			}
		}
	}

	private static Pattern ParsePattern(string source)
	{
		List<string> characters = new List<string>();
		for (int i = 0; i < source.Length; i += GetCodePointLength(source, i))
		{
			characters.Add(source.Substring(i, GetCodePointLength(source, i)));
		}
		int position = 0;
		List<PatternNode> list = new List<PatternNode>();
		bool requireWordBoundaryAtStart = false;
		bool requireWordBoundaryAtEnd = false;
		while (position < characters.Count)
		{
			bool flag = position == 0;
			PatternNode patternNode = ParseNode();
			if (patternNode != null)
			{
				list.Add(patternNode);
				continue;
			}
			if (flag)
			{
				requireWordBoundaryAtStart = true;
				continue;
			}
			if (position >= characters.Count)
			{
				requireWordBoundaryAtEnd = true;
				continue;
			}
			throw new FormatException("Word boundary inside pattern \"" + source + "\"");
		}
		if (list.All((PatternNode node) => node.Kind == PatternNodeKind.Optional))
		{
			throw new FormatException("Pattern \"" + source + "\" can match an empty string");
		}
		return new Pattern(list, requireWordBoundaryAtStart, requireWordBoundaryAtEnd);
		PatternNode ParseNode()
		{
			switch (characters[position])
			{
			case "[":
			{
				position++;
				if (position >= characters.Count || characters[position] == "[")
				{
					throw new FormatException("Invalid optional in pattern \"" + source + "\"");
				}
				PatternNode patternNode2 = ParseNode();
				if (patternNode2 == null || position >= characters.Count || characters[position] != "]")
				{
					throw new FormatException("Invalid optional in pattern \"" + source + "\"");
				}
				position++;
				return PatternNode.Optional(patternNode2);
			}
			case "]":
				throw new FormatException("Unexpected \"]\" in pattern \"" + source + "\"");
			case "?":
				position++;
				return PatternNode.Wildcard();
			case "|":
				position++;
				return null;
			default:
			{
				List<int> list2 = new List<int>();
				for (; position < characters.Count && !Enumerable.Contains(SpecialPatternCharacters, characters[position]); position++)
				{
					if (characters[position] == "\\")
					{
						position++;
						if (position >= characters.Count || !Enumerable.Contains(EscapablePatternCharacters, characters[position]))
						{
							throw new FormatException("Invalid escape in pattern \"" + source + "\"");
						}
					}
					list2.Add(GetCodePointAt(characters[position], 0));
				}
				return PatternNode.Literal(list2);
			}
			}
		}
	}

	private static Regex CompilePattern(Pattern pattern)
	{
		return new Regex(string.Concat(pattern.RequireWordBoundaryAtStart ? "(?:(?<=[A-Za-z0-9_])(?![A-Za-z0-9_])|(?<![A-Za-z0-9_])(?=[A-Za-z0-9_]))" : "", str2: pattern.RequireWordBoundaryAtEnd ? "(?:(?<=[A-Za-z0-9_])(?![A-Za-z0-9_])|(?<![A-Za-z0-9_])(?=[A-Za-z0-9_]))" : "", str1: string.Concat(pattern.Nodes.Select(GetRegexSource))), RegexOptions.Singleline | RegexOptions.CultureInvariant);
	}

	private static string GetRegexSource(PatternNode node)
	{
		switch (node.Kind)
		{
		case PatternNodeKind.Literal:
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int codePoint in node.CodePoints)
			{
				AppendCodePoint(stringBuilder, codePoint);
			}
			return Regex.Escape(stringBuilder.ToString());
		}
		case PatternNodeKind.Optional:
			return "(?:" + GetRegexSource(node.Child) + ")?";
		default:
			return ".";
		}
	}

	private TransformedText TransformForBlacklist(string input)
	{
		return Transform(input, new Func<int, int?>[4]
		{
			remapConfusables,
			remapLeetSpeak,
			ToAsciiLowerCase,
			CreateDuplicateCollapser(1.0, BlacklistDuplicateThresholds)
		});
	}

	private TransformedText TransformForWhitelist(string input)
	{
		return Transform(input, new Func<int, int?>[2]
		{
			ToAsciiLowerCase,
			CreateDuplicateCollapser(double.PositiveInfinity, WhitelistDuplicateThresholds)
		});
	}

	private List<Interval> GetWhitelistedIntervals(string input)
	{
		TransformedText transformedText = TransformForWhitelist(input);
		List<Interval> list = new List<Interval>();
		foreach (string whitelistedTerm in whitelistedTerms)
		{
			for (int num = transformedText.Text.IndexOf(whitelistedTerm, StringComparison.Ordinal); num != -1; num = transformedText.Text.IndexOf(whitelistedTerm, num + whitelistedTerm.Length, StringComparison.Ordinal))
			{
				list.Add(new Interval(transformedText.OriginalIndices[num], GetOriginalEndIndex(input, transformedText.OriginalIndices, num + whitelistedTerm.Length - 1)));
			}
		}
		return list;
	}

	private static Func<int, int?> CreateRemapTransformer(IReadOnlyList<KeyValuePair<string, string>> mapping)
	{
		Dictionary<int, int> remapping = new Dictionary<int, int>();
		foreach (KeyValuePair<string, string> item in mapping)
		{
			string value = item.Value;
			for (int i = 0; i < value.Length; i += GetCodePointLength(value, i))
			{
				int codePointAt = GetCodePointAt(value, i);
				if (item.Key.Length == 0)
				{
					remapping.Remove(codePointAt);
				}
				else
				{
					remapping[codePointAt] = GetCodePointAt(item.Key, 0);
				}
			}
		}
		return (int codePoint) => remapping.TryGetValue(codePoint, out var value2) ? value2 : codePoint;
	}

	private static Func<int, int?> CreateDuplicateCollapser(double defaultThreshold, Dictionary<int, double> customThresholds)
	{
		int lastCodePoint = -1;
		double remaining = -1.0;
		return delegate(int codePoint)
		{
			if (codePoint == lastCodePoint)
			{
				if (!(remaining-- > 0.0))
				{
					return (int?)null;
				}
				return codePoint;
			}
			double value;
			double num = (customThresholds.TryGetValue(codePoint, out value) ? value : defaultThreshold);
			remaining = num - 1.0;
			lastCodePoint = codePoint;
			return (!(num > 0.0)) ? ((int?)null) : new int?(codePoint);
		};
	}

	private static TransformedText Transform(string input, Func<int, int?>[] transformers)
	{
		StringBuilder stringBuilder = new StringBuilder(input.Length);
		List<int> list = new List<int>(input.Length);
		for (int i = 0; i < input.Length; i += GetCodePointLength(input, i))
		{
			int? num = GetCodePointAt(input, i);
			for (int j = 0; j < transformers.Length; j++)
			{
				num = transformers[j](num.Value);
				if (!num.HasValue)
				{
					break;
				}
			}
			if (num.HasValue)
			{
				AppendCodePoint(stringBuilder, num.Value);
				while (list.Count < stringBuilder.Length)
				{
					list.Add(i);
				}
			}
		}
		return new TransformedText(stringBuilder.ToString(), list);
	}

	private static int GetOriginalEndIndex(string input, List<int> originalIndices, int lastIndex)
	{
		int num = originalIndices[lastIndex];
		if (GetCodePointAt(input, num) <= 65535)
		{
			return num;
		}
		return num + 1;
	}

	private static int GetCodePointAt(string text, int index)
	{
		if (GetCodePointLength(text, index) != 2)
		{
			return text[index];
		}
		return char.ConvertToUtf32(text[index], text[index + 1]);
	}

	private static int GetCodePointLength(string text, int index)
	{
		if (!char.IsHighSurrogate(text[index]) || index + 1 >= text.Length || !char.IsLowSurrogate(text[index + 1]))
		{
			return 1;
		}
		return 2;
	}

	private static void AppendCodePoint(StringBuilder builder, int codePoint)
	{
		if (codePoint > 65535)
		{
			builder.Append(char.ConvertFromUtf32(codePoint));
		}
		else
		{
			builder.Append((char)codePoint);
		}
	}
}
