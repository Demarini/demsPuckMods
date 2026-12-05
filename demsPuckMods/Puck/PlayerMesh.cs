using System;
using UnityEngine;

// Token: 0x0200037D RID: 893
public class PlayerMesh : MonoBehaviour
{
	// Token: 0x170004F1 RID: 1265
	// (get) Token: 0x06001F3D RID: 7997 RVA: 0x00054BF9 File Offset: 0x00052DF9
	// (set) Token: 0x06001F3E RID: 7998 RVA: 0x00054C01 File Offset: 0x00052E01
	public float Stretch
	{
		get
		{
			return this.stretch;
		}
		set
		{
			if (this.stretch == value)
			{
				return;
			}
			this.stretch = value;
			this.OnStretchChanged();
		}
	}

	// Token: 0x06001F3F RID: 7999 RVA: 0x00054C1C File Offset: 0x00052E1C
	private void Awake()
	{
		this.initialGroinBonePosition = this.groinBone.localPosition;
		this.initialTorsoBonePosition = this.torsoBone.localPosition;
		this.initialHeadBonePosition = this.headBone.localPosition;
		this.meshGhoster = base.GetComponent<MeshGhoster>();
	}

	// Token: 0x06001F40 RID: 8000 RVA: 0x00054C68 File Offset: 0x00052E68
	public void SetTransparency(float strength)
	{
		if (this.meshGhoster != null)
		{
			this.meshGhoster.SetTransparency(strength);
		}
	}

	// Token: 0x06001F41 RID: 8001 RVA: 0x00054C84 File Offset: 0x00052E84
	public void LookAt(Vector3 targetPosition, float deltaTime, bool rotateTorso = true, bool rotateHead = true)
	{
		Quaternion b = VectorMath.GetLocalLookRotation(this.torsoBone, targetPosition);
		if (rotateTorso && rotateHead)
		{
			b = VectorMath.GetLocalLookRotation(this.torsoBone, targetPosition);
			b = Quaternion.Slerp(Quaternion.identity, b, 0.5f);
		}
		else if (rotateTorso)
		{
			b = VectorMath.GetLocalLookRotation(this.torsoBone, targetPosition);
		}
		else if (rotateHead)
		{
			b = VectorMath.GetLocalLookRotation(this.headBone, targetPosition);
		}
		Vector3 vector = VectorMath.WrapEulerAngles(b.eulerAngles);
		vector = VectorMath.Vector3Clamp(vector, new Vector3(-11.25f, -45f, 0f), new Vector3(45f, 45f, 0f));
		if (rotateTorso)
		{
			this.torsoBone.localRotation = Quaternion.Lerp(this.torsoBone.localRotation, Quaternion.Euler(vector), this.lookAtSpeed * deltaTime);
		}
		if (rotateHead)
		{
			this.headBone.localRotation = Quaternion.Lerp(this.headBone.localRotation, Quaternion.Euler(vector), this.lookAtSpeed * deltaTime);
		}
	}

	// Token: 0x06001F42 RID: 8002 RVA: 0x00054D7C File Offset: 0x00052F7C
	public void SetUsername(string username)
	{
		this.PlayerTorso.SetUsername(username);
	}

	// Token: 0x06001F43 RID: 8003 RVA: 0x00054D8A File Offset: 0x00052F8A
	public void SetNumber(string number)
	{
		this.PlayerTorso.SetNumber(number);
	}

	// Token: 0x06001F44 RID: 8004 RVA: 0x00054D98 File Offset: 0x00052F98
	public void SetLegPadsActive(bool isActive)
	{
		this.PlayerLegPadLeft.gameObject.SetActive(isActive);
		this.PlayerLegPadRight.gameObject.SetActive(isActive);
	}

	// Token: 0x06001F45 RID: 8005 RVA: 0x00054DBC File Offset: 0x00052FBC
	public void SetFlagID(int flagID)
	{
		this.PlayerHead.SetFlagID(flagID);
	}

	// Token: 0x06001F46 RID: 8006 RVA: 0x00054DCA File Offset: 0x00052FCA
	public void SetHeadgearID(int headgearID, PlayerRole role)
	{
		this.PlayerHead.SetHeadgearID(headgearID, role);
	}

	// Token: 0x06001F47 RID: 8007 RVA: 0x00054DD9 File Offset: 0x00052FD9
	public void SetMustacheID(int mustacheID)
	{
		this.PlayerHead.SetMustacheID(mustacheID);
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x00054DE7 File Offset: 0x00052FE7
	public void SetBeardID(int beardID)
	{
		this.PlayerHead.SetBeardID(beardID);
	}

	// Token: 0x06001F49 RID: 8009 RVA: 0x00054DF5 File Offset: 0x00052FF5
	public void SetJerseyID(int jerseyID, PlayerTeam team)
	{
		this.PlayerTorso.SetJerseyID(jerseyID, team);
		this.PlayerGroin.SetJerseyID(jerseyID, team);
	}

	// Token: 0x06001F4A RID: 8010 RVA: 0x00054E14 File Offset: 0x00053014
	private void OnStretchChanged()
	{
		this.groinBone.localPosition = this.initialGroinBonePosition * this.Stretch;
		this.torsoBone.localPosition = this.initialTorsoBonePosition * this.Stretch;
		this.headBone.localPosition = this.initialHeadBonePosition * this.Stretch;
	}

	// Token: 0x04000C00 RID: 3072
	[Header("Settings")]
	[SerializeField]
	private float lookAtSpeed = 10f;

	// Token: 0x04000C01 RID: 3073
	[Header("References")]
	[SerializeField]
	private Transform groinBone;

	// Token: 0x04000C02 RID: 3074
	[SerializeField]
	private Transform torsoBone;

	// Token: 0x04000C03 RID: 3075
	[SerializeField]
	private Transform headBone;

	// Token: 0x04000C04 RID: 3076
	[SerializeField]
	public PlayerHead PlayerHead;

	// Token: 0x04000C05 RID: 3077
	[SerializeField]
	public PlayerTorso PlayerTorso;

	// Token: 0x04000C06 RID: 3078
	[SerializeField]
	public JerseyTexturer PlayerGroin;

	// Token: 0x04000C07 RID: 3079
	[SerializeField]
	public PlayerLegPad PlayerLegPadLeft;

	// Token: 0x04000C08 RID: 3080
	[SerializeField]
	public PlayerLegPad PlayerLegPadRight;

	// Token: 0x04000C09 RID: 3081
	private MeshGhoster meshGhoster;

	// Token: 0x04000C0A RID: 3082
	private float stretch = 1f;

	// Token: 0x04000C0B RID: 3083
	private Vector3 initialGroinBonePosition;

	// Token: 0x04000C0C RID: 3084
	private Vector3 initialTorsoBonePosition;

	// Token: 0x04000C0D RID: 3085
	private Vector3 initialHeadBonePosition;
}
