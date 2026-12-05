using System;
using UnityEngine;

// Token: 0x020003F4 RID: 1012
public class SynchronizedObjectLodSelector
{
	// Token: 0x0600231A RID: 8986 RVA: 0x000609F3 File Offset: 0x0005EBF3
	public void Configure(SynchronizedObjectBandSettings[] lodBands, SynchronizedObjectBandSettings culling, byte noOriginTickRateDivisor, float hysteresis, bool useHighPrecisionRotation)
	{
		this.lodBands = lodBands;
		this.culling = culling;
		this.noOriginTickRateDivisor = noOriginTickRateDivisor;
		this.hysteresis = hysteresis;
		this.useHighPrecisionRotation = useHighPrecisionRotation;
	}

	// Token: 0x0600231B RID: 8987 RVA: 0x00060A1C File Offset: 0x0005EC1C
	public void BeginPlayer(Player player)
	{
		PlayerCamera playerCamera = (player != null) ? player.PlayerCamera : null;
		this.hasOrigin = (playerCamera != null);
		if (!this.hasOrigin)
		{
			this.origin = Vector3.zero;
			this.viewDirection = Vector3.zero;
			return;
		}
		this.origin = playerCamera.transform.position;
		this.viewDirection = playerCamera.transform.forward;
		this.viewDirection.y = 0f;
	}

	// Token: 0x0600231C RID: 8988 RVA: 0x00060A9A File Offset: 0x0005EC9A
	public SynchronizedObjectLodSelection Select(Vector3 position, SynchronizedObjectLodSelection previousSelection, bool usesLod, bool usesCulling)
	{
		return this.WithHighPrecisionRotation(this.GetSelection(position, previousSelection, usesLod, usesCulling));
	}

	// Token: 0x0600231D RID: 8989 RVA: 0x00060AB0 File Offset: 0x0005ECB0
	private SynchronizedObjectLodSelection GetSelection(Vector3 position, SynchronizedObjectLodSelection previousSelection, bool usesLod, bool usesCulling)
	{
		if (!this.hasOrigin)
		{
			if (!usesLod)
			{
				return SynchronizedObjectLodSelection.Default;
			}
			return this.GetNoOriginSelection();
		}
		else
		{
			Vector3 offset = position - this.origin;
			float sqrMagnitude = offset.sqrMagnitude;
			SynchronizedObjectLodSelection result = usesLod ? this.GetBandSelection(sqrMagnitude, previousSelection.BandIndex) : SynchronizedObjectLodSelection.Default;
			if (!usesCulling || !this.IsCulled(offset, sqrMagnitude, previousSelection.IsCulled))
			{
				return result;
			}
			result.Source = SynchronizedObjectLodSource.Culled;
			result.TickRateDivisor = (byte)Mathf.Max(1, (int)this.culling.TickRateDivisor);
			return result;
		}
	}

	// Token: 0x0600231E RID: 8990 RVA: 0x00060B3B File Offset: 0x0005ED3B
	private SynchronizedObjectLodSelection WithHighPrecisionRotation(SynchronizedObjectLodSelection selection)
	{
		selection.UseHighPrecisionRotation = (this.useHighPrecisionRotation && selection.Source == SynchronizedObjectLodSource.Default);
		return selection;
	}

	// Token: 0x0600231F RID: 8991 RVA: 0x00060B5C File Offset: 0x0005ED5C
	private bool IsCulled(Vector3 offset, float sqrDistance, bool wasCulled)
	{
		if (this.culling.TickRateDivisor <= 1)
		{
			return false;
		}
		float num = this.culling.MinDistance * this.GetHysteresisScale(wasCulled);
		return sqrDistance > num * num && Vector3.Dot(offset, this.viewDirection) < 0f;
	}

	// Token: 0x06002320 RID: 8992 RVA: 0x00060BA8 File Offset: 0x0005EDA8
	private SynchronizedObjectLodSelection GetBandSelection(float sqrDistance, int previousBandIndex)
	{
		SynchronizedObjectLodSelection @default = SynchronizedObjectLodSelection.Default;
		if (this.lodBands == null)
		{
			return @default;
		}
		for (int i = 0; i < this.lodBands.Length; i++)
		{
			float num = this.lodBands[i].MinDistance * this.GetHysteresisScale(i <= previousBandIndex);
			if (sqrDistance < num * num)
			{
				break;
			}
			@default.BandIndex = i;
			@default.Source = SynchronizedObjectLodSource.Band;
			@default.TickRateDivisor = (byte)Mathf.Max(1, (int)this.lodBands[i].TickRateDivisor);
		}
		return @default;
	}

	// Token: 0x06002321 RID: 8993 RVA: 0x00060C30 File Offset: 0x0005EE30
	private SynchronizedObjectLodSelection GetNoOriginSelection()
	{
		return new SynchronizedObjectLodSelection
		{
			BandIndex = -1,
			Source = SynchronizedObjectLodSource.NoOrigin,
			TickRateDivisor = (byte)Mathf.Max(1, (int)this.noOriginTickRateDivisor)
		};
	}

	// Token: 0x06002322 RID: 8994 RVA: 0x00060C6A File Offset: 0x0005EE6A
	private float GetHysteresisScale(bool isAlreadySelected)
	{
		if (!isAlreadySelected)
		{
			return 1f + this.hysteresis;
		}
		return 1f - this.hysteresis;
	}

	// Token: 0x04000E66 RID: 3686
	private SynchronizedObjectBandSettings[] lodBands;

	// Token: 0x04000E67 RID: 3687
	private SynchronizedObjectBandSettings culling;

	// Token: 0x04000E68 RID: 3688
	private byte noOriginTickRateDivisor = 1;

	// Token: 0x04000E69 RID: 3689
	private float hysteresis;

	// Token: 0x04000E6A RID: 3690
	private bool useHighPrecisionRotation = true;

	// Token: 0x04000E6B RID: 3691
	private bool hasOrigin;

	// Token: 0x04000E6C RID: 3692
	private Vector3 origin = Vector3.zero;

	// Token: 0x04000E6D RID: 3693
	private Vector3 viewDirection = Vector3.zero;
}
