using System;

public readonly record struct StatisticRow<TStatistics>(string Name, Func<TStatistics, string> Format);
