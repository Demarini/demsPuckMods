using System;
using UnityEngine;

// Token: 0x020002AB RID: 683
[RequireComponent(typeof(Collider))]
public class Interactable : MonoBehaviour
{
	// Token: 0x14000023 RID: 35
	// (add) Token: 0x06001616 RID: 5654 RVA: 0x00035AE0 File Offset: 0x00033CE0
	// (remove) Token: 0x06001617 RID: 5655 RVA: 0x00035B18 File Offset: 0x00033D18
	public event Action<Interactable> UseRequested;

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x06001618 RID: 5656 RVA: 0x00035B50 File Offset: 0x00033D50
	// (remove) Token: 0x06001619 RID: 5657 RVA: 0x00035B88 File Offset: 0x00033D88
	public event Action<Player> Used;

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x0600161A RID: 5658 RVA: 0x00035BBD File Offset: 0x00033DBD
	// (set) Token: 0x0600161B RID: 5659 RVA: 0x00035BC5 File Offset: 0x00033DC5
	public Collider Collider { get; private set; }

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x0600161C RID: 5660 RVA: 0x00035BCE File Offset: 0x00033DCE
	public string Label
	{
		get
		{
			return this.label;
		}
	}

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x0600161D RID: 5661 RVA: 0x00035BD6 File Offset: 0x00033DD6
	// (set) Token: 0x0600161E RID: 5662 RVA: 0x00035BDE File Offset: 0x00033DDE
	public bool IsAvailable { get; private set; } = true;

	// Token: 0x17000389 RID: 905
	// (get) Token: 0x0600161F RID: 5663 RVA: 0x00035BE7 File Offset: 0x00033DE7
	public Vector3 Center
	{
		get
		{
			return base.transform.TransformPoint(this.localCenter);
		}
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x00035BFC File Offset: 0x00033DFC
	protected virtual void Awake()
	{
		this.Collider = base.GetComponent<Collider>();
		this.localCenter = base.transform.InverseTransformPoint(this.Collider.bounds.center);
	}

	// Token: 0x06001621 RID: 5665 RVA: 0x00035C39 File Offset: 0x00033E39
	public void SetAvailable(bool isAvailable)
	{
		this.IsAvailable = isAvailable;
	}

	// Token: 0x06001622 RID: 5666 RVA: 0x00035C42 File Offset: 0x00033E42
	public void SetHolder(Player player)
	{
		this.holder = player;
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x00035C4B File Offset: 0x00033E4B
	public bool IsHeldBy(Player player)
	{
		return player && this.holder == player;
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x00035C63 File Offset: 0x00033E63
	public void SetLabel(string newLabel)
	{
		this.label = newLabel;
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x00035C6C File Offset: 0x00033E6C
	public void Client_Use()
	{
		Action<Interactable> useRequested = this.UseRequested;
		if (useRequested == null)
		{
			return;
		}
		useRequested(this);
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x00035C7F File Offset: 0x00033E7F
	public void Server_Use(Player player)
	{
		Action<Player> used = this.Used;
		if (used == null)
		{
			return;
		}
		used(player);
	}

	// Token: 0x0400082F RID: 2095
	[Header("Interactable")]
	[SerializeField]
	private string label;

	// Token: 0x04000830 RID: 2096
	private Vector3 localCenter;

	// Token: 0x04000831 RID: 2097
	private Player holder;
}
