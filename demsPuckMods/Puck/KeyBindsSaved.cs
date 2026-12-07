using System.Collections.Generic;

public readonly record struct KeyBindsSaved(IReadOnlyDictionary<string, KeyBind> KeyBinds);
