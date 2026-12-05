using System;
using UnityEngine;

// Token: 0x020003E6 RID: 998
public class SynchronizedObjectSmoothing
{
	// Token: 0x060022AB RID: 8875 RVA: 0x0005F340 File Offset: 0x0005D540
	public void MarkNewSample()
	{
		this.hasNewSample = true;
	}

	// Token: 0x060022AC RID: 8876 RVA: 0x0005F349 File Offset: 0x0005D549
	public bool TryBeginAbsorb(out double sampleTime, out float projectionTime)
	{
		sampleTime = this.lastSampleTime;
		projectionTime = this.lastProjectionTime;
		if (!this.hasNewSample)
		{
			return false;
		}
		this.hasNewSample = false;
		return this.hasRenderedPose;
	}

	// Token: 0x060022AD RID: 8877 RVA: 0x0005F372 File Offset: 0x0005D572
	public void Absorb(in SynchronizedObjectPose poseAtLastRenderedTime)
	{
		this.positionCorrection = this.renderedPosition - poseAtLastRenderedTime.Position;
		this.rotationCorrection = this.renderedRotation * Quaternion.Inverse(poseAtLastRenderedTime.Rotation);
	}

	// Token: 0x060022AE RID: 8878 RVA: 0x0005F3A8 File Offset: 0x0005D5A8
	public SynchronizedObjectPose Apply(SynchronizedObjectPose pose, float deltaTime, float correctionTimeConstant)
	{
		float num = Mathf.Exp(-deltaTime / correctionTimeConstant);
		this.positionCorrection *= num;
		this.rotationCorrection = Quaternion.Slerp(Quaternion.identity, this.rotationCorrection, num);
		pose.Position += this.positionCorrection;
		pose.Rotation = this.rotationCorrection * pose.Rotation;
		return pose;
	}

	// Token: 0x060022AF RID: 8879 RVA: 0x0005F41E File Offset: 0x0005D61E
	public void CaptureRenderedPose(in SynchronizedObjectPose pose, double sampleTime, float projectionTime)
	{
		this.renderedPosition = pose.Position;
		this.renderedRotation = pose.Rotation;
		this.hasRenderedPose = true;
		this.lastSampleTime = sampleTime;
		this.lastProjectionTime = projectionTime;
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x0005F44D File Offset: 0x0005D64D
	public void Reset()
	{
		this.hasNewSample = false;
		this.hasRenderedPose = false;
		this.lastSampleTime = 0.0;
		this.lastProjectionTime = 0f;
		this.positionCorrection = Vector3.zero;
		this.rotationCorrection = Quaternion.identity;
	}

	// Token: 0x04000E02 RID: 3586
	private bool hasNewSample;

	// Token: 0x04000E03 RID: 3587
	private bool hasRenderedPose;

	// Token: 0x04000E04 RID: 3588
	private double lastSampleTime;

	// Token: 0x04000E05 RID: 3589
	private float lastProjectionTime;

	// Token: 0x04000E06 RID: 3590
	private Vector3 renderedPosition = Vector3.zero;

	// Token: 0x04000E07 RID: 3591
	private Quaternion renderedRotation = Quaternion.identity;

	// Token: 0x04000E08 RID: 3592
	private Vector3 positionCorrection = Vector3.zero;

	// Token: 0x04000E09 RID: 3593
	private Quaternion rotationCorrection = Quaternion.identity;
}
