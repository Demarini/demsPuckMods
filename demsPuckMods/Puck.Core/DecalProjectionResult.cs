using System.Collections.Generic;
using UnityEngine;

public readonly record struct DecalProjectionResult(IReadOnlyList<Vector2> Coordinates, IReadOnlyList<bool> IsFacing, Vector2 Size, DecalLayout Layout);
