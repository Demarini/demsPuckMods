using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020002C1 RID: 705
public class SmoothPositioner : MonoBehaviour
{
	// Token: 0x060016E1 RID: 5857 RVA: 0x00037CD9 File Offset: 0x00035ED9
	private void Start()
	{
		this.SetPosition(this.initialPosition, true);
	}

	// Token: 0x060016E2 RID: 5858 RVA: 0x00037CE8 File Offset: 0x00035EE8
	private void OnDestroy()
	{
		Tween tween = this.positionTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		Tween tween2 = this.rotationTween;
		if (tween2 == null)
		{
			return;
		}
		tween2.Kill(false);
	}

	// Token: 0x060016E3 RID: 5859 RVA: 0x00037D10 File Offset: 0x00035F10
	public void SetPosition(string positionName, bool instant = false)
	{
		if (!this.positions.ContainsKey(positionName))
		{
			SmoothPositioner.Logger.Error("Target position " + positionName + " does not exist");
			return;
		}
		if (instant)
		{
			Tween tween = this.positionTween;
			if (tween != null)
			{
				tween.Kill(false);
			}
			Tween tween2 = this.rotationTween;
			if (tween2 != null)
			{
				tween2.Kill(false);
			}
			base.transform.position = this.positions[positionName].position;
			base.transform.rotation = this.positions[positionName].rotation;
		}
		else
		{
			if (this.currentPosition == positionName)
			{
				return;
			}
			Tween tween3 = this.positionTween;
			if (tween3 != null)
			{
				tween3.Kill(false);
			}
			Tween tween4 = this.rotationTween;
			if (tween4 != null)
			{
				tween4.Kill(false);
			}
			this.positionTween = base.transform.DOMove(this.positions[positionName].position, this.transitionDuration, false).SetEase(this.transitionEase);
			this.rotationTween = base.transform.DORotateQuaternion(this.positions[positionName].rotation, this.transitionDuration).SetEase(this.transitionEase);
		}
		this.currentPosition = positionName;
	}

	// Token: 0x060016E4 RID: 5860 RVA: 0x00037E4C File Offset: 0x0003604C
	private void OnDrawGizmos()
	{
		if (!Application.isEditor)
		{
			return;
		}
		foreach (KeyValuePair<string, Transform> keyValuePair in this.positions)
		{
			string key = keyValuePair.Key;
			Transform value = keyValuePair.Value;
			Gizmos.color = Color.black;
			Gizmos.DrawSphere(value.position, 0.05f);
			Gizmos.matrix = value.localToWorldMatrix;
			Gizmos.DrawFrustum(Vector3.zero, 60f, 1f, 0f, 1f);
			Gizmos.matrix = Matrix4x4.identity;
			Gizmos.color = Color.green;
			Gizmos.DrawLine(value.position, value.position + value.forward * 1f);
		}
	}

	// Token: 0x04000881 RID: 2177
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SmoothPositioner");

	// Token: 0x04000882 RID: 2178
	[Header("Settings")]
	[SerializeField]
	private SerializedDictionary<string, Transform> positions = new SerializedDictionary<string, Transform>();

	// Token: 0x04000883 RID: 2179
	[SerializeField]
	private string initialPosition;

	// Token: 0x04000884 RID: 2180
	[SerializeField]
	private float transitionDuration = 0.5f;

	// Token: 0x04000885 RID: 2181
	[SerializeField]
	private Ease transitionEase = Ease.Linear;

	// Token: 0x04000886 RID: 2182
	private string currentPosition;

	// Token: 0x04000887 RID: 2183
	private Tween positionTween;

	// Token: 0x04000888 RID: 2184
	private Tween rotationTween;
}
