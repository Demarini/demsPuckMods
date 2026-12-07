using System.Collections.Generic;
using UnityEngine;

public readonly record struct PathMarkerChangeRequested(string Source, IReadOnlyList<Vector3> Points);
