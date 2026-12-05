using System;

public readonly record struct ToastAction(string Label, Action Clicked);
