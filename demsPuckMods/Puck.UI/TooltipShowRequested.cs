using System.Collections.Generic;
using UnityEngine.UIElements;

public readonly record struct TooltipShowRequested(VisualElement Target, string Summary, IReadOnlyList<TooltipOption> Options, string Note);
