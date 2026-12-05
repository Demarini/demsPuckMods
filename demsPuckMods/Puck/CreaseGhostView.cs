using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000213 RID: 531
public class CreaseGhostView : MonoBehaviour
{
	// Token: 0x170002BB RID: 699
	// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x000235EB File Offset: 0x000217EB
	public Zone CreaseZone
	{
		get
		{
			return this.creaseZone;
		}
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x000235F3 File Offset: 0x000217F3
	public void EnterCrease(Zone zone)
	{
		this.creaseZone = zone;
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x000235FC File Offset: 0x000217FC
	public void ExitCrease()
	{
		this.creaseZone = null;
		this.enemiesInCrease.Clear();
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x00023610 File Offset: 0x00021810
	public void AddEnemy(PlayerBody enemy)
	{
		this.enemiesInCrease.Add(enemy);
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x0002361F File Offset: 0x0002181F
	public void RemoveEnemy(PlayerBody enemy)
	{
		this.enemiesInCrease.Remove(enemy);
	}

	// Token: 0x06000FCB RID: 4043 RVA: 0x0002362E File Offset: 0x0002182E
	public void ForgetEnemy(PlayerBody enemy)
	{
		this.enemiesInCrease.Remove(enemy);
		this.strengthByEnemy.Remove(enemy);
	}

	// Token: 0x06000FCC RID: 4044 RVA: 0x0002364C File Offset: 0x0002184C
	public void ResetAll()
	{
		foreach (PlayerBody playerBody in this.strengthByEnemy.Keys)
		{
			if (playerBody != null && playerBody.PlayerMesh != null)
			{
				playerBody.PlayerMesh.SetTransparency(0f);
			}
		}
		this.creaseZone = null;
		this.enemiesInCrease.Clear();
		this.strengthByEnemy.Clear();
	}

	// Token: 0x06000FCD RID: 4045 RVA: 0x000236E4 File Offset: 0x000218E4
	private void Update()
	{
		bool flag = this.creaseZone != null;
		if (flag)
		{
			foreach (PlayerBody playerBody in this.enemiesInCrease)
			{
				if (playerBody != null && !this.strengthByEnemy.ContainsKey(playerBody))
				{
					this.strengthByEnemy[playerBody] = 0f;
				}
			}
		}
		if (this.strengthByEnemy.Count == 0)
		{
			return;
		}
		this.scratch.Clear();
		this.scratch.AddRange(this.strengthByEnemy.Keys);
		foreach (PlayerBody playerBody2 in this.scratch)
		{
			float num = (flag && playerBody2 != null && this.enemiesInCrease.Contains(playerBody2)) ? this.TargetStrength(playerBody2) : 0f;
			float num2 = Mathf.MoveTowards(this.strengthByEnemy[playerBody2], num, this.fadeSpeed * Time.deltaTime);
			if (playerBody2 != null && playerBody2.PlayerMesh != null)
			{
				playerBody2.PlayerMesh.SetTransparency(num2);
			}
			if (num2 <= 0f && num <= 0f)
			{
				this.strengthByEnemy.Remove(playerBody2);
			}
			else
			{
				this.strengthByEnemy[playerBody2] = num2;
			}
		}
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x00023884 File Offset: 0x00021A84
	private float TargetStrength(PlayerBody enemy)
	{
		Vector3 vector = enemy.transform.position - this.creaseZone.Origin;
		vector.y = 0f;
		return Mathf.Clamp01(Mathf.InverseLerp(this.noGhostDistance, this.fullGhostDistance, vector.magnitude));
	}

	// Token: 0x040005C1 RID: 1473
	[Header("Settings")]
	[SerializeField]
	private float fullGhostDistance = 0.5f;

	// Token: 0x040005C2 RID: 1474
	[SerializeField]
	private float noGhostDistance = 2.5f;

	// Token: 0x040005C3 RID: 1475
	[SerializeField]
	private float fadeSpeed = 6f;

	// Token: 0x040005C4 RID: 1476
	private Zone creaseZone;

	// Token: 0x040005C5 RID: 1477
	private readonly HashSet<PlayerBody> enemiesInCrease = new HashSet<PlayerBody>();

	// Token: 0x040005C6 RID: 1478
	private readonly Dictionary<PlayerBody, float> strengthByEnemy = new Dictionary<PlayerBody, float>();

	// Token: 0x040005C7 RID: 1479
	private readonly List<PlayerBody> scratch = new List<PlayerBody>();
}
