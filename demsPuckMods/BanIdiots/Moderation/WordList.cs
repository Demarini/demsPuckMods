using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>Raw shape of BanIdiotsWords.local.json.</summary>
    public class WordListData
    {
        /// <summary>Tier name -> words. Keys must match the tiers in the config.</summary>
        public Dictionary<string, List<string>> Tiers { get; set; } = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Innocent words that collapse onto a banned pattern. "nigger" with its doubled
        /// letter squeezed out is "niger", which is both a country and a substring of
        /// "Nigeria" - and a high-tier hit is a permanent ban, so this list matters.
        /// </summary>
        public List<string> Allow { get; set; } = new List<string>();

        /// <summary>
        /// Innocent multi-word phrases. Any match landing inside one of these is ignored,
        /// which is the only way to rescue a word that is a slur on its own but harmless in
        /// a fixed expression - "chink in the armor" being the one that turns up constantly
        /// in hockey talk. Matched positionally, so a second, standalone use of the same
        /// word elsewhere in the message is still caught.
        /// </summary>
        public List<string> AllowPhrases { get; set; } = new List<string>();
    }

    public class WordMatch
    {
        public string Tier;
        public string Word;
    }

    /// <summary>
    /// Tier-aware profanity matcher.
    ///
    /// Two normalised forms are kept, because one alone cannot do the job:
    ///
    ///   strict    - accents stripped, lowercased, leetspeak folded, non-letters dropped.
    ///               Repeats are preserved, so "nigger" and "niger" stay distinct words.
    ///   collapsed - strict, plus runs of a repeated letter squeezed to one. This is what
    ///               catches "niiiigger" and "n i g g e r", at the cost of conflating the
    ///               slur with innocent lookalikes.
    ///
    /// Matching runs strict-whole-word first (precise, no false positives), then optionally
    /// collapsed-substring for tiers that opt in, with the allow list as a safety net.
    /// </summary>
    public static class WordList
    {
        /// <summary>Collapsed patterns shorter than this are too false-positive-prone to use.</summary>
        private const int MinCollapsedLength = 5;

        private static readonly Dictionary<char, char> LeetMap = new Dictionary<char, char>
        {
            { '0', 'o' }, { '1', 'i' }, { '!', 'i' }, { '|', 'i' }, { '3', 'e' },
            { '4', 'a' }, { '@', 'a' }, { '5', 's' }, { '$', 's' }, { '7', 't' },
            { '+', 't' }, { '8', 'b' }, { '9', 'g' }, { '6', 'g' }, { '2', 'z' },
        };

        private static Dictionary<string, HashSet<string>> _strictPatterns = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        private static Dictionary<string, HashSet<string>> _collapsedPatterns = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

        // tiers ordered most severe first, so the first match found is the one we act on
        private static List<string> _tierOrder = new List<string>();

        // strict forms of words that are allowed to collapse onto a pattern
        private static HashSet<string> _allowList = new HashSet<string>(StringComparer.Ordinal);

        // normalised token sequences of innocent phrases; a match inside one is ignored
        private static List<string[]> _allowPhrases = new List<string[]>();

        public static int LoadedWordCount { get; private set; }

        public static void Load()
        {
            _strictPatterns = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            _collapsedPatterns = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            _tierOrder = new List<string>();
            _allowList = new HashSet<string>(StringComparer.Ordinal);
            _allowPhrases = new List<string[]>();
            LoadedWordCount = 0;

            try
            {
                string path = ModPaths.WordsPath;
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    Debug.LogError($"{ModPaths.LogPrefix} No word list at '{path}'. Filter will match nothing.");
                    return;
                }

                WordListData data = JsonStore.ReadOrDefault<WordListData>(path);
                ConfigData config = ConfigData.Instance;

                foreach (string allowed in data.Allow ?? new List<string>())
                {
                    string strict = Normalise(allowed);
                    if (strict.Length > 0) _allowList.Add(strict);
                }

                foreach (string phrase in data.AllowPhrases ?? new List<string>())
                {
                    string[] sequence = NormaliseTokens(phrase).ToArray();
                    if (sequence.Length > 0) _allowPhrases.Add(sequence);
                }

                foreach (KeyValuePair<string, List<string>> group in data.Tiers ?? new Dictionary<string, List<string>>())
                {
                    string tierName = group.Key;

                    TierConfig tier;
                    if (!config.TryGetTier(tierName, out tier))
                    {
                        int ignored = group.Value == null ? 0 : group.Value.Count;
                        Debug.LogError($"{ModPaths.LogPrefix} Word group '{tierName}' has no matching tier in config; its {ignored} words are ignored.");
                        continue;
                    }

                    var strictSet = new HashSet<string>(StringComparer.Ordinal);
                    var collapsedSet = new HashSet<string>(StringComparer.Ordinal);

                    foreach (string raw in group.Value ?? new List<string>())
                    {
                        string strict = Normalise(raw);

                        // The old filter's fatal bug: a blank line in the word list made
                        // Contains("") true for every message, banning everyone who spoke.
                        // Anything that normalises to nothing or near-nothing is dropped.
                        if (strict.Length < 2)
                        {
                            Debug.LogWarning($"{ModPaths.LogPrefix} Skipping unusable word entry '{raw}' in tier '{tierName}'.");
                            continue;
                        }

                        // A multi-word entry can only ever match once separators are stripped,
                        // which is the collapsed pass. On a strict-only tier it would sit in
                        // the list looking active while matching nothing, ever.
                        if (!tier.AggressiveMatching && ContainsWhitespace(raw))
                        {
                            Debug.LogWarning($"{ModPaths.LogPrefix} '{raw}' in tier '{tierName}' has more than one word, so it can never match on a tier without AggressiveMatching. Split it up or enable aggressive matching.");
                        }

                        strictSet.Add(strict);
                        LoadedWordCount++;

                        if (!tier.AggressiveMatching) continue;

                        string collapsed = Collapse(strict);
                        if (collapsed.Length >= MinCollapsedLength)
                        {
                            collapsedSet.Add(collapsed);
                        }
                        else
                        {
                            Debug.LogWarning($"{ModPaths.LogPrefix} '{raw}' collapses to '{collapsed}', too short for aggressive matching in tier '{tierName}'; whole-word only.");
                        }
                    }

                    _strictPatterns[tierName] = strictSet;
                    _collapsedPatterns[tierName] = collapsedSet;
                }

                _tierOrder = OrderTiersBySeverity(config);
                Debug.Log($"{ModPaths.LogPrefix} Word list loaded: {LoadedWordCount} words across {_strictPatterns.Count} tiers, " +
                          $"{_allowList.Count} allowed words, {_allowPhrases.Count} allowed phrases " +
                          $"(severity order: {string.Join(" > ", _tierOrder.ToArray())}).");
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to load word list; filter will match nothing: {ex}");
            }
        }

        /// <summary>
        /// Most severe tier first: perma before temp before warn, then the lower strike
        /// threshold. Guarantees a message carrying both a high and a medium word is
        /// punished at the high tier regardless of dictionary ordering.
        /// </summary>
        private static List<string> OrderTiersBySeverity(ConfigData config)
        {
            var names = new List<string>(_strictPatterns.Keys);

            names.Sort(delegate (string a, string b)
            {
                TierConfig ta, tb;
                config.TryGetTier(a, out ta);
                config.TryGetTier(b, out tb);
                if (ta == null || tb == null) return 0;

                int severity = ActionRank(tb.ParsedAction).CompareTo(ActionRank(ta.ParsedAction));
                if (severity != 0) return severity;
                return ta.Strikes.CompareTo(tb.Strikes);
            });

            return names;
        }

        private static int ActionRank(TierAction action)
        {
            switch (action)
            {
                case TierAction.Perma: return 3;
                case TierAction.Temp: return 2;
                default: return 1;
            }
        }

        /// <summary>Returns the most severe match in the message, or null if it is clean.</summary>
        public static WordMatch Match(string message)
        {
            if (string.IsNullOrEmpty(message)) return null;

            List<string> tokens = NormaliseTokens(message);
            string collapsedMessage = Collapse(Normalise(message));

            // Every strict pass runs before any collapsed pass, across all tiers. Precedence
            // matters: "niger" is an exact word in the evasion tier, but it also collapses
            // onto the high tier's "nigger". Whoever typed the real word deserves to be
            // judged on the real word, so exact matching gets first refusal everywhere.
            foreach (string tier in _tierOrder)
            {
                HashSet<string> strictPatterns;
                if (!_strictPatterns.TryGetValue(tier, out strictPatterns)) continue;

                for (int i = 0; i < tokens.Count; i++)
                {
                    string hit = MatchStrictPattern(strictPatterns, tokens[i]);
                    if (hit == null) continue;
                    if (IsInsideAllowedPhrase(tokens, i)) continue;

                    return new WordMatch { Tier = tier, Word = hit };
                }
            }

            foreach (string tier in _tierOrder)
            {
                HashSet<string> collapsedPatterns;
                if (_collapsedPatterns.TryGetValue(tier, out collapsedPatterns) && collapsedMessage.Length > 0)
                {
                    foreach (string pattern in collapsedPatterns)
                    {
                        if (!collapsedMessage.Contains(pattern)) continue;
                        if (IsExplainedByAllowedWord(pattern, tokens)) continue;

                        return new WordMatch { Tier = tier, Word = pattern };
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// True when the only reason the collapsed message contains the pattern is an
        /// innocent word the player actually typed - "Nigeria" carrying "niger".
        ///
        /// The strict pass has already run, so a genuine slur sitting next to an allowed
        /// word was caught on its own merits and cannot be excused here.
        /// </summary>
        private static bool IsExplainedByAllowedWord(string pattern, List<string> tokens)
        {
            foreach (string token in tokens)
            {
                if (_allowList.Contains(token) && Collapse(token).Contains(pattern)) return true;
            }

            // An allowed phrase can also be the only reason the pattern appears once the
            // whole message is squeezed together, so check those too.
            foreach (string[] phrase in _allowPhrases)
            {
                if (FindPhrase(tokens, phrase) < 0) continue;
                if (Collapse(string.Concat(phrase)).Contains(pattern)) return true;
            }

            return false;
        }

        /// <summary>
        /// Returns the pattern this token matches, or null. Handles the simple plural,
        /// because exact-token matching let "fags" and "spics" through in live chat while
        /// "fag" and "spic" were caught.
        ///
        /// Only a single trailing "s" is stripped. Stripping "es" as well would turn
        /// "spices" into "spic" and ban someone for talking about food.
        /// </summary>
        private static string MatchStrictPattern(HashSet<string> patterns, string token)
        {
            if (patterns.Contains(token)) return token;

            if (token.Length > 3 && token[token.Length - 1] == 's')
            {
                string singular = token.Substring(0, token.Length - 1);
                if (patterns.Contains(singular)) return singular;
            }

            return null;
        }

        /// <summary>
        /// True when the token at <paramref name="index"/> sits inside an occurrence of one
        /// of the allowed phrases. Positional on purpose: "chink in the armor" is excused,
        /// but "chink in the armor you chink" still trips on the second one.
        /// </summary>
        private static bool IsInsideAllowedPhrase(List<string> tokens, int index)
        {
            foreach (string[] phrase in _allowPhrases)
            {
                if (phrase.Length == 0) continue;

                for (int start = 0; start + phrase.Length <= tokens.Count; start++)
                {
                    if (index < start || index >= start + phrase.Length) continue;
                    if (MatchesAt(tokens, start, phrase)) return true;
                }
            }

            return false;
        }

        /// <summary>Index of the first occurrence of the phrase in the token list, or -1.</summary>
        private static int FindPhrase(List<string> tokens, string[] phrase)
        {
            if (phrase.Length == 0) return -1;

            for (int start = 0; start + phrase.Length <= tokens.Count; start++)
            {
                if (MatchesAt(tokens, start, phrase)) return start;
            }

            return -1;
        }

        private static bool MatchesAt(List<string> tokens, int start, string[] phrase)
        {
            for (int k = 0; k < phrase.Length; k++)
            {
                if (!string.Equals(tokens[start + k], phrase[k], StringComparison.Ordinal)) return false;
            }

            return true;
        }

        /// <summary>
        /// Strips accents, lowercases, folds leetspeak to letters, and drops everything that
        /// is not a-z. Repeated letters are preserved so "nigger" and "niger" stay different.
        /// </summary>
        public static string Normalise(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            string decomposed = input.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(decomposed.Length);

            foreach (char raw in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(raw) == UnicodeCategory.NonSpacingMark) continue;

                char c = char.ToLowerInvariant(raw);

                char mapped;
                if (LeetMap.TryGetValue(c, out mapped)) c = mapped;

                if (c < 'a' || c > 'z') continue;

                builder.Append(c);
            }

            // Fold the "ph" digraph to "f" so phonetic swaps land on the same key:
            // "phag" -> "fag", "phaggot" -> "faggot". Both turned up in live chat and
            // sailed straight through. Applied to patterns too, so they stay in sync.
            // Innocent casualties are harmless ("phone" -> "fone"); none reach a slur.
            return builder.ToString().Replace("ph", "f");
        }

        private static bool ContainsWhitespace(string value)
        {
            foreach (char c in value)
            {
                if (char.IsWhiteSpace(c)) return true;
            }

            return false;
        }

        /// <summary>Squeezes runs of the same letter to one, so "niiiigggeeer" becomes "niger".</summary>
        public static string Collapse(string normalised)
        {
            if (string.IsNullOrEmpty(normalised)) return string.Empty;

            var builder = new StringBuilder(normalised.Length);
            char previous = '\0';

            foreach (char c in normalised)
            {
                if (c == previous) continue;
                builder.Append(c);
                previous = c;
            }

            return builder.ToString();
        }

        /// <summary>Normalises each whitespace-separated word on its own, preserving boundaries.</summary>
        private static List<string> NormaliseTokens(string input)
        {
            var results = new List<string>();
            if (string.IsNullOrEmpty(input)) return results;

            foreach (string part in input.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
            {
                string normalised = Normalise(part);
                if (normalised.Length > 0) results.Add(normalised);
            }

            return results;
        }
    }
}
