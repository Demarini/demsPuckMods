using System.Collections.Generic;

public readonly record struct KeyBindsLoaded(IReadOnlyDictionary<string, KeyBind> KeyBinds);
