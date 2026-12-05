using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200036B RID: 875
public class StickGhosts : MonoBehaviour
{
	// Token: 0x06001EC9 RID: 7881 RVA: 0x00052847 File Offset: 0x00050A47
	private void Awake()
	{
		this.player = base.GetComponent<Player>();
		base.enabled = false;
	}

	// Token: 0x06001ECA RID: 7882 RVA: 0x0005285C File Offset: 0x00050A5C
	private void Update()
	{
		Stick stick = this.player.Stick;
		StickPositioner stickPositioner = this.player.StickPositioner;
		if (!(stick == null) && !(stickPositioner == null))
		{
			this.poses.Clear();
			for (int i = 0; i < this.aimAngles.Count; i++)
			{
				Vector3 position;
				Quaternion rotation;
				if (stickPositioner.TryGetStickPose(this.aimAngles[i], out position, out rotation))
				{
					this.poses.Add(new GhostPose(position, rotation));
				}
			}
			if (this.copies == null)
			{
				this.copies = new GhostCopyPool(this.material, "Stick Ghost");
			}
			this.copies.Show(stick.gameObject, this.poses, stick.BladeHandleLocalPosition, stick.ShaftHandleLocalPosition);
			return;
		}
		GhostCopyPool ghostCopyPool = this.copies;
		if (ghostCopyPool == null)
		{
			return;
		}
		ghostCopyPool.Clear();
	}

	// Token: 0x06001ECB RID: 7883 RVA: 0x00052931 File Offset: 0x00050B31
	private void OnDestroy()
	{
		GhostCopyPool ghostCopyPool = this.copies;
		if (ghostCopyPool == null)
		{
			return;
		}
		ghostCopyPool.Clear();
	}

	// Token: 0x06001ECC RID: 7884 RVA: 0x00052944 File Offset: 0x00050B44
	public void Show(IReadOnlyList<Vector2> shownAimAngles)
	{
		this.aimAngles.Clear();
		this.aimAngles.AddRange(shownAimAngles);
		base.enabled = (this.aimAngles.Count > 0);
		if (!base.enabled)
		{
			GhostCopyPool ghostCopyPool = this.copies;
			if (ghostCopyPool == null)
			{
				return;
			}
			ghostCopyPool.Clear();
		}
	}

	// Token: 0x04000B80 RID: 2944
	private readonly List<Vector2> aimAngles = new List<Vector2>();

	// Token: 0x04000B81 RID: 2945
	private readonly List<GhostPose> poses = new List<GhostPose>();

	// Token: 0x04000B82 RID: 2946
	[Header("References")]
	[SerializeField]
	private Material material;

	// Token: 0x04000B83 RID: 2947
	private Player player;

	// Token: 0x04000B84 RID: 2948
	private GhostCopyPool copies;
}
