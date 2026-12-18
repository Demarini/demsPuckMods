using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Splines;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(SplineContainer))]
public class TapeRenderer : MonoBehaviour
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TapeRenderer");

	[SerializeField]
	[Tooltip("The object the tape is wound around. Its mesh needs Read/Write enabled")]
	private MeshFilter target;

	[SerializeField]
	[Tooltip("The tape to show from the start, which code can replace with SetPattern")]
	private TapePattern pattern;

	[SerializeField]
	[Tooltip("Winds the tape the other way round, which also mirrors its slant")]
	private bool isMirrored;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("How far round the object the straight wraps begin and end, where 0 is its underside")]
	private float seam;

	public bool HasPlacement
	{
		get
		{
			if (HasTarget)
			{
				return Spline != null;
			}
			return false;
		}
	}

	public TapePlacement Placement => new TapePlacement(target.sharedMesh, TransformUtils.GetLocalMatrix(target.transform, base.transform), Spline);

	private bool HasTarget
	{
		get
		{
			if ((bool)target)
			{
				return target.sharedMesh;
			}
			return false;
		}
	}

	private Spline Spline => GetComponent<SplineContainer>().Spline;

	private TapeWinding Winding => new TapeWinding(isMirrored, seam);

	private void OnEnable()
	{
		Wind();
	}

	public void SetTarget(MeshFilter target)
	{
		this.target = target;
		Wind();
	}

	public void SetPattern(TapePattern pattern)
	{
		this.pattern = pattern;
		Wind();
	}

	public void Wind()
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			TapeMesh tapeMesh = (pattern ? GetTapeMesh() : null);
			GetComponent<MeshFilter>().sharedMesh = tapeMesh?.Mesh;
			GetComponent<MeshRenderer>().sharedMaterials = tapeMesh?.Materials ?? Array.Empty<Material>();
		}
	}

	private TapeMesh GetTapeMesh()
	{
		if (!pattern.IsDrawable)
		{
			Logger.Error("Failed to wind tape on " + base.name + ": " + pattern.name + " needs a material and a colour in every layer");
			return null;
		}
		if (!HasTarget)
		{
			Logger.Error("Failed to wind tape on " + base.name + ": no target mesh");
			return null;
		}
		if (!target.sharedMesh.isReadable)
		{
			Logger.Error("Failed to wind tape on " + base.name + ": " + target.sharedMesh.name + " needs Read/Write enabled");
			return null;
		}
		if (Spline == null)
		{
			Logger.Error("Failed to wind tape on " + base.name + ": no spline");
			return null;
		}
		if (Spline.Closed)
		{
			Logger.Error("Tape on " + base.name + " leaves a gap: a closed spline is taped only from its first point to its last");
		}
		if (IsStretched())
		{
			Logger.Error("Tape on " + base.name + " is stretched by its parent's uneven scale: move it out of the scaled object");
		}
		TapeMesh tapeMesh = TapeMeshCache.Get(Placement, Winding, pattern);
		if (tapeMesh == null)
		{
			Logger.Error("Failed to wind tape on " + base.name + ": its spline does not run through " + target.name);
		}
		return tapeMesh;
	}

	private bool IsStretched()
	{
		Vector3 lossyScale = base.transform.lossyScale;
		return lossyScale / lossyScale.x != Vector3.one;
	}
}
