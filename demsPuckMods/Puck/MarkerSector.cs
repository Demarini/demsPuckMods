using UnityEngine;

public readonly record struct MarkerSector(Vector3 Apex, Vector3 Toward, float Radius, float HalfAngle, Color? Color = null);
