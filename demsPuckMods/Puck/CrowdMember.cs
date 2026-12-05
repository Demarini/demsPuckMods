using System;
using UnityEngine;
using UnityEngine.Playables;

// Token: 0x02000048 RID: 72
public class CrowdMember : MonoBehaviour
{
	// Token: 0x060001FA RID: 506 RVA: 0x000063FC File Offset: 0x000045FC
	private void Awake()
	{
		this.animator = base.GetComponent<Animator>();
		this.animator.playableGraph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00006429 File Offset: 0x00004629
	public void PlayAnimation(string animationName)
	{
		this.StopAnimations();
		this.animator.SetBool(animationName, true);
		this.animationRequested = true;
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00006445 File Offset: 0x00004645
	private void StopAnimations()
	{
		this.animator.SetBool("Seated", false);
		this.animator.SetBool("Cheering", false);
		this.animator.SetBool("Standing", false);
		this.animationRequested = true;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00006484 File Offset: 0x00004684
	public void UpdateAnimation()
	{
		if (!this.playerMesh)
		{
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(0);
		bool flag = currentAnimatorStateInfo.loop || currentAnimatorStateInfo.normalizedTime < 1f || this.animator.IsInTransition(0) || this.animationRequested;
		double num = Time.timeAsDouble - this.lastUpdateTime;
		if (flag)
		{
			this.animator.Update((float)num);
		}
		else
		{
			this.playerMesh.LookAt(this.LookTarget ? this.LookTarget.position : Vector3.zero, (float)num, false, true);
		}
		if (this.animationRequested)
		{
			this.animationRequested = false;
		}
		this.lastUpdateTime = Time.timeAsDouble;
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00006540 File Offset: 0x00004740
	public void RandomizeAppearance()
	{
		this.playerMesh.SetUsername(null);
		this.playerMesh.SetNumber(null);
		this.playerMesh.SetLegPadsActive(false);
		int headgearID = this.headgearOptions[Random.Range(0, this.headgearOptions.Length)];
		this.playerMesh.SetHeadgearID(headgearID, PlayerRole.None);
		this.RandomizeJersey();
		int mustacheID = this.mustacheOptions[Random.Range(0, this.mustacheOptions.Length)];
		this.playerMesh.SetMustacheID(mustacheID);
		int beardID = this.beardOptions[Random.Range(0, this.beardOptions.Length)];
		this.playerMesh.SetBeardID(beardID);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x000065E0 File Offset: 0x000047E0
	private void RandomizeJersey()
	{
		int jerseyID = this.spectatorJerseyOptions[Random.Range(0, this.spectatorJerseyOptions.Length)];
		this.playerMesh.PlayerGroin.SetJerseyID(jerseyID, PlayerTeam.None);
		if (Random.value < 0.45f)
		{
			PlayerTeam team = (Random.value < 0.5f) ? PlayerTeam.Blue : PlayerTeam.Red;
			int jerseyID2 = this.teamJerseyOptions[Random.Range(0, this.teamJerseyOptions.Length)];
			this.playerMesh.PlayerTorso.SetJerseyID(jerseyID2, team);
			return;
		}
		int jerseyID3 = this.spectatorJerseyOptions[Random.Range(0, this.spectatorJerseyOptions.Length)];
		this.playerMesh.PlayerTorso.SetJerseyID(jerseyID3, PlayerTeam.None);
	}

	// Token: 0x04000105 RID: 261
	[Header("References")]
	[SerializeField]
	private PlayerMesh playerMesh;

	// Token: 0x04000106 RID: 262
	[SerializeField]
	private Animator animator;

	// Token: 0x04000107 RID: 263
	[HideInInspector]
	public Transform LookTarget;

	// Token: 0x04000108 RID: 264
	private bool animationRequested;

	// Token: 0x04000109 RID: 265
	private double lastUpdateTime;

	// Token: 0x0400010A RID: 266
	private int[] headgearOptions = new int[]
	{
		-1,
		537,
		538,
		539
	};

	// Token: 0x0400010B RID: 267
	private int[] teamJerseyOptions = new int[]
	{
		2048,
		2049,
		2050,
		2051,
		2052,
		2053,
		2054
	};

	// Token: 0x0400010C RID: 268
	private int[] spectatorJerseyOptions = new int[]
	{
		2118,
		2119,
		2120,
		2121,
		2122
	};

	// Token: 0x0400010D RID: 269
	private int[] mustacheOptions = new int[]
	{
		-1,
		1024,
		1025,
		1026,
		1027,
		1029,
		1030
	};

	// Token: 0x0400010E RID: 270
	private int[] beardOptions = new int[]
	{
		-1,
		1536,
		1537,
		1538,
		1539,
		1540
	};

	// Token: 0x0400010F RID: 271
	private const float TeamJerseyChance = 0.45f;
}
