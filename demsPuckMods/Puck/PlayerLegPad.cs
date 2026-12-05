using System;
using AYellowpaper.SerializedCollections;
using DG.Tweening;
using DG.Tweening.CustomPlugins;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x0200037C RID: 892
public class PlayerLegPad : MonoBehaviour
{
	// Token: 0x170004F0 RID: 1264
	// (get) Token: 0x06001F31 RID: 7985 RVA: 0x000548F6 File Offset: 0x00052AF6
	// (set) Token: 0x06001F32 RID: 7986 RVA: 0x000548FE File Offset: 0x00052AFE
	public PlayerLegPadState State
	{
		get
		{
			return this.state;
		}
		set
		{
			this.OnStateChanged(this.state, value);
			this.state = value;
		}
	}

	// Token: 0x06001F33 RID: 7987 RVA: 0x00054914 File Offset: 0x00052B14
	private void Awake()
	{
		this.localPosition = base.transform.localPosition;
		this.localRotation = base.transform.localRotation;
	}

	// Token: 0x06001F34 RID: 7988 RVA: 0x00054938 File Offset: 0x00052B38
	private void Update()
	{
		this.ShootLegPadRaycast();
		base.transform.localPosition = new Vector3(this.localPosition.x, this.localYPosition, this.localPosition.z);
		base.transform.localRotation = this.localRotation;
	}

	// Token: 0x06001F35 RID: 7989 RVA: 0x00054988 File Offset: 0x00052B88
	private void OnDestroy()
	{
		Tween tween = this.localPositionTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		Tween tween2 = this.localRotationTween;
		if (tween2 == null)
		{
			return;
		}
		tween2.Kill(false);
	}

	// Token: 0x06001F36 RID: 7990 RVA: 0x000549B0 File Offset: 0x00052BB0
	private void ShootLegPadRaycast()
	{
		Vector3 vector = base.transform.parent.TransformPoint(this.localPosition);
		vector.y = base.transform.parent.position.y;
		vector += base.transform.parent.up;
		Vector3 vector2 = -base.transform.parent.up;
		Debug.DrawRay(vector, vector2 * this.raycastDistance, Color.red);
		RaycastHit raycastHit;
		if (Physics.Raycast(vector, vector2, out raycastHit, this.raycastDistance, this.raycastLayerMask))
		{
			this.localYPosition = base.transform.parent.InverseTransformPoint(raycastHit.point).y + this.localPosition.y;
			return;
		}
		this.localYPosition = base.transform.parent.InverseTransformPoint(vector + vector2 * this.raycastDistance).y + this.localPosition.y;
	}

	// Token: 0x06001F37 RID: 7991 RVA: 0x00054AB8 File Offset: 0x00052CB8
	private void OnStateChanged(PlayerLegPadState oldState, PlayerLegPadState newState)
	{
		Tween tween = this.localPositionTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		Tween tween2 = this.localRotationTween;
		if (tween2 != null)
		{
			tween2.Kill(false);
		}
		if (oldState == PlayerLegPadState.Butterfly && newState == PlayerLegPadState.ButterflyExtended)
		{
			this.localPosition = this.positions[oldState].localPosition;
			this.localRotation = this.positions[oldState].localRotation;
		}
		this.localPositionTween = DOTween.To(() => this.localPosition, delegate(Vector3 value)
		{
			this.localPosition = value;
		}, this.positions[newState].localPosition, this.transitionDuration);
		this.localRotationTween = DOTween.To<Quaternion, Quaternion, NoOptions>(PureQuaternionPlugin.Plug(), () => this.localRotation, delegate(Quaternion value)
		{
			this.localRotation = value;
		}, this.positions[newState].localRotation, this.transitionDuration);
	}

	// Token: 0x04000BF6 RID: 3062
	[Header("Settings")]
	[SerializeField]
	private float raycastDistance = 1f;

	// Token: 0x04000BF7 RID: 3063
	[SerializeField]
	private float transitionDuration = 0.15f;

	// Token: 0x04000BF8 RID: 3064
	[Space(20f)]
	[SerializeField]
	private LayerMask raycastLayerMask;

	// Token: 0x04000BF9 RID: 3065
	[Header("References")]
	[SerializeField]
	private SerializedDictionary<PlayerLegPadState, Transform> positions = new SerializedDictionary<PlayerLegPadState, Transform>();

	// Token: 0x04000BFA RID: 3066
	private PlayerLegPadState state;

	// Token: 0x04000BFB RID: 3067
	private Vector3 localPosition = Vector3.zero;

	// Token: 0x04000BFC RID: 3068
	private float localYPosition;

	// Token: 0x04000BFD RID: 3069
	private Quaternion localRotation = Quaternion.identity;

	// Token: 0x04000BFE RID: 3070
	private Tween localPositionTween;

	// Token: 0x04000BFF RID: 3071
	private Tween localRotationTween;
}
