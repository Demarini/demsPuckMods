using System.Collections.Generic;

public sealed record ProfanityFilterPhrase(IReadOnlyList<string> Patterns, IReadOnlyList<string> WhitelistedTerms);
