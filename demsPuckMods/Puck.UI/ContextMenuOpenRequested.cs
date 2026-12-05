using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public readonly record struct ContextMenuOpenRequested(UIView Owner, Vector2 Position, IReadOnlyList<ContextMenuItem> Items, VisualElement Target = null);
