using System;
using UnityEngine;

// Token: 0x020003E1 RID: 993
public class SynchronizedObjectInterpolator
{
	// Token: 0x1700056F RID: 1391
	// (get) Token: 0x0600228D RID: 8845 RVA: 0x0005EB78 File Offset: 0x0005CD78
	public bool HasSamples
	{
		get
		{
			return this.samples.Count > 0;
		}
	}

	// Token: 0x17000570 RID: 1392
	// (get) Token: 0x0600228E RID: 8846 RVA: 0x0005EB88 File Offset: 0x0005CD88
	public float SampleInterval
	{
		get
		{
			return this.sampleInterval;
		}
	}

	// Token: 0x17000571 RID: 1393
	// (get) Token: 0x0600228F RID: 8847 RVA: 0x0005EB90 File Offset: 0x0005CD90
	public float ExtraLag
	{
		get
		{
			return this.extraLag;
		}
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x0005EB98 File Offset: 0x0005CD98
	public SynchronizedObjectInterpolator(int sampleCapacity)
	{
		this.samples = new SynchronizedObjectSampleRing(sampleCapacity);
	}

	// Token: 0x06002291 RID: 8849 RVA: 0x0005EBB7 File Offset: 0x0005CDB7
	public bool HasDataAtLeastAsNewAs(double serverTime)
	{
		return this.hasReceivedData && serverTime <= this.lastReceivedServerTime;
	}

	// Token: 0x06002292 RID: 8850 RVA: 0x0005EBCF File Offset: 0x0005CDCF
	public void MarkReceived(double serverTime)
	{
		this.hasReceivedData = true;
		this.lastReceivedServerTime = serverTime;
		this.isAsleep = false;
	}

	// Token: 0x06002293 RID: 8851 RVA: 0x0005EBE8 File Offset: 0x0005CDE8
	public bool Append(Vector3 position, Quaternion rotation, Vector3 linearVelocity, Vector3 angularVelocity, double serverTime, float tickInterval, byte tickRateDivisor)
	{
		if (this.samples.Count > 0 && serverTime <= this.samples.Newest.ServerTime)
		{
			return false;
		}
		this.sampleInterval = (float)tickRateDivisor * tickInterval;
		this.extraLag = this.sampleInterval - tickInterval;
		this.velocityLeadFraction = 0.5f / (float)Mathf.Max(1, (int)tickRateDivisor);
		SynchronizedObjectSampleRing synchronizedObjectSampleRing = this.samples;
		SynchronizedObjectSample synchronizedObjectSample = default(SynchronizedObjectSample);
		synchronizedObjectSample.ServerTime = serverTime;
		synchronizedObjectSample.Position = position;
		synchronizedObjectSample.Rotation = rotation;
		synchronizedObjectSample.LinearVelocity = linearVelocity;
		synchronizedObjectSample.AngularVelocity = angularVelocity;
		synchronizedObjectSampleRing.Append(synchronizedObjectSample);
		this.MarkReceived(serverTime);
		return true;
	}

	// Token: 0x06002294 RID: 8852 RVA: 0x0005EC91 File Offset: 0x0005CE91
	public void SetAsleep()
	{
		this.isAsleep = true;
	}

	// Token: 0x06002295 RID: 8853 RVA: 0x0005EC9C File Offset: 0x0005CE9C
	public void Reset()
	{
		this.hasReceivedData = false;
		this.lastReceivedServerTime = 0.0;
		this.samples.Reset();
		this.sampleInterval = 0f;
		this.extraLag = 0f;
		this.velocityLeadFraction = 0.5f;
		this.isAsleep = false;
	}

	// Token: 0x06002296 RID: 8854 RVA: 0x0005ECF4 File Offset: 0x0005CEF4
	public SynchronizedObjectPose Evaluate(double sampleTime, float projectionTime, float maxPositionExtrapolationTicks, float maxRotationExtrapolationTicks, out SynchronizedObjectPlayback playback)
	{
		SynchronizedObjectSample newest = this.samples.Newest;
		if (sampleTime >= newest.ServerTime)
		{
			return this.EvaluateAfterNewestSample(newest, sampleTime, projectionTime, maxPositionExtrapolationTicks, maxRotationExtrapolationTicks, out playback);
		}
		playback = SynchronizedObjectPlayback.Interpolated;
		SynchronizedObjectSample oldest = this.samples.Oldest;
		if (sampleTime <= oldest.ServerTime)
		{
			return SynchronizedObjectInterpolator.GetSamplePose(oldest);
		}
		return this.EvaluateBetweenSamples(newest, sampleTime, projectionTime);
	}

	// Token: 0x06002297 RID: 8855 RVA: 0x0005ED54 File Offset: 0x0005CF54
	private SynchronizedObjectPose EvaluateAfterNewestSample(in SynchronizedObjectSample newestSample, double sampleTime, float projectionTime, float maxPositionExtrapolationTicks, float maxRotationExtrapolationTicks, out SynchronizedObjectPlayback playback)
	{
		if (this.isAsleep)
		{
			playback = SynchronizedObjectPlayback.None;
			return new SynchronizedObjectPose
			{
				Position = newestSample.Position,
				Rotation = newestSample.Rotation
			};
		}
		SynchronizedObjectPose samplePose = SynchronizedObjectInterpolator.GetSamplePose(newestSample);
		samplePose.LinearVelocity = this.GetInstantaneousLinearVelocity(this.samples.Count - 1);
		float pastTime = (float)(sampleTime - newestSample.ServerTime);
		playback = SynchronizedObjectPlayback.Extrapolated;
		SynchronizedObjectInterpolator.ApplyPositionExtrapolation(ref samplePose, projectionTime);
		SynchronizedObjectInterpolator.ApplyRotationExtrapolation(ref samplePose, projectionTime);
		SynchronizedObjectInterpolator.ExtrapolatePositionWithFalloff(ref samplePose, pastTime, maxPositionExtrapolationTicks * this.sampleInterval);
		SynchronizedObjectInterpolator.ExtrapolateRotationWithFalloff(ref samplePose, pastTime, maxRotationExtrapolationTicks * this.sampleInterval);
		return samplePose;
	}

	// Token: 0x06002298 RID: 8856 RVA: 0x0005EDF4 File Offset: 0x0005CFF4
	private SynchronizedObjectPose EvaluateBetweenSamples(in SynchronizedObjectSample newestSample, double sampleTime, float projectionTime)
	{
		SynchronizedObjectPose samplePose = SynchronizedObjectInterpolator.GetSamplePose(newestSample);
		for (int i = this.samples.Count - 1; i > 0; i--)
		{
			SynchronizedObjectSample synchronizedObjectSample = this.samples[i - 1];
			if (sampleTime >= synchronizedObjectSample.ServerTime)
			{
				SynchronizedObjectSample synchronizedObjectSample2 = this.samples[i];
				double num = synchronizedObjectSample2.ServerTime - synchronizedObjectSample.ServerTime;
				float t = (float)((sampleTime - synchronizedObjectSample.ServerTime) / num);
				float sampleDeltaTime = (float)num;
				Vector3 instantaneousLinearVelocity = this.GetInstantaneousLinearVelocity(i - 1);
				Vector3 instantaneousLinearVelocity2 = this.GetInstantaneousLinearVelocity(i);
				samplePose.Position = SynchronizedObjectInterpolator.GetHermitePosition(synchronizedObjectSample.Position, instantaneousLinearVelocity, synchronizedObjectSample2.Position, instantaneousLinearVelocity2, t, sampleDeltaTime);
				samplePose.Rotation = Quaternion.Slerp(synchronizedObjectSample.Rotation, synchronizedObjectSample2.Rotation, t);
				samplePose.LinearVelocity = SynchronizedObjectInterpolator.GetHermiteLinearVelocity(synchronizedObjectSample.Position, instantaneousLinearVelocity, synchronizedObjectSample2.Position, instantaneousLinearVelocity2, t, sampleDeltaTime);
				samplePose.AngularVelocity = Vector3.Lerp(synchronizedObjectSample.AngularVelocity, synchronizedObjectSample2.AngularVelocity, t);
				SynchronizedObjectInterpolator.ApplyPositionExtrapolation(ref samplePose, projectionTime);
				SynchronizedObjectInterpolator.ApplyRotationExtrapolation(ref samplePose, projectionTime);
				return samplePose;
			}
		}
		return samplePose;
	}

	// Token: 0x06002299 RID: 8857 RVA: 0x0005EF0C File Offset: 0x0005D10C
	private Vector3 GetInstantaneousLinearVelocity(int index)
	{
		if (index + 1 < this.samples.Count)
		{
			return Vector3.LerpUnclamped(this.samples[index].LinearVelocity, this.samples[index + 1].LinearVelocity, this.velocityLeadFraction);
		}
		if (index > 0)
		{
			return Vector3.LerpUnclamped(this.samples[index - 1].LinearVelocity, this.samples[index].LinearVelocity, 1f + this.velocityLeadFraction);
		}
		return this.samples[index].LinearVelocity;
	}

	// Token: 0x0600229A RID: 8858 RVA: 0x0005EFA4 File Offset: 0x0005D1A4
	private static Vector3 GetHermitePosition(Vector3 fromPosition, Vector3 fromLinearVelocity, Vector3 toPosition, Vector3 toLinearVelocity, float t, float sampleDeltaTime)
	{
		float num = t * t;
		float num2 = num * t;
		return (2f * num2 - 3f * num + 1f) * fromPosition + (num2 - 2f * num + t) * sampleDeltaTime * fromLinearVelocity + (-2f * num2 + 3f * num) * toPosition + (num2 - num) * sampleDeltaTime * toLinearVelocity;
	}

	// Token: 0x0600229B RID: 8859 RVA: 0x0005F01C File Offset: 0x0005D21C
	private static Vector3 GetHermiteLinearVelocity(Vector3 fromPosition, Vector3 fromLinearVelocity, Vector3 toPosition, Vector3 toLinearVelocity, float t, float sampleDeltaTime)
	{
		float num = t * t;
		return (6f * t - 6f * num) * (toPosition - fromPosition) / sampleDeltaTime + (3f * num - 4f * t + 1f) * fromLinearVelocity + (3f * num - 2f * t) * toLinearVelocity;
	}

	// Token: 0x0600229C RID: 8860 RVA: 0x0005F090 File Offset: 0x0005D290
	private static SynchronizedObjectPose GetSamplePose(in SynchronizedObjectSample sample)
	{
		return new SynchronizedObjectPose
		{
			Position = sample.Position,
			Rotation = sample.Rotation,
			LinearVelocity = sample.LinearVelocity,
			AngularVelocity = sample.AngularVelocity
		};
	}

	// Token: 0x0600229D RID: 8861 RVA: 0x0005F0DC File Offset: 0x0005D2DC
	private static void ExtrapolatePositionWithFalloff(ref SynchronizedObjectPose pose, float pastTime, float maxExtrapolationTime)
	{
		float velocityFalloff = SynchronizedObjectInterpolator.GetVelocityFalloff(pastTime, maxExtrapolationTime);
		SynchronizedObjectInterpolator.ApplyPositionExtrapolation(ref pose, maxExtrapolationTime * (1f - velocityFalloff));
		pose.LinearVelocity *= velocityFalloff;
	}

	// Token: 0x0600229E RID: 8862 RVA: 0x0005F118 File Offset: 0x0005D318
	private static void ExtrapolateRotationWithFalloff(ref SynchronizedObjectPose pose, float pastTime, float maxExtrapolationTime)
	{
		float velocityFalloff = SynchronizedObjectInterpolator.GetVelocityFalloff(pastTime, maxExtrapolationTime);
		SynchronizedObjectInterpolator.ApplyRotationExtrapolation(ref pose, maxExtrapolationTime * (1f - velocityFalloff));
		pose.AngularVelocity *= velocityFalloff;
	}

	// Token: 0x0600229F RID: 8863 RVA: 0x0005F153 File Offset: 0x0005D353
	private static float GetVelocityFalloff(float pastTime, float maxExtrapolationTime)
	{
		if (pastTime <= 0f || maxExtrapolationTime <= 0f)
		{
			return 1f;
		}
		return Mathf.Exp(-pastTime / maxExtrapolationTime);
	}

	// Token: 0x060022A0 RID: 8864 RVA: 0x0005F174 File Offset: 0x0005D374
	private static void ApplyPositionExtrapolation(ref SynchronizedObjectPose pose, float pastTime)
	{
		if (pastTime <= 0f)
		{
			return;
		}
		pose.Position += pose.LinearVelocity * pastTime;
	}

	// Token: 0x060022A1 RID: 8865 RVA: 0x0005F1A4 File Offset: 0x0005D3A4
	private static void ApplyRotationExtrapolation(ref SynchronizedObjectPose pose, float pastTime)
	{
		if (pastTime <= 0f)
		{
			return;
		}
		float magnitude = pose.AngularVelocity.magnitude;
		if (magnitude <= 0f)
		{
			return;
		}
		pose.Rotation = Quaternion.AngleAxis(magnitude * pastTime * 57.29578f, pose.AngularVelocity / magnitude) * pose.Rotation;
	}

	// Token: 0x04000DEA RID: 3562
	private SynchronizedObjectSampleRing samples;

	// Token: 0x04000DEB RID: 3563
	private bool hasReceivedData;

	// Token: 0x04000DEC RID: 3564
	private double lastReceivedServerTime;

	// Token: 0x04000DED RID: 3565
	private float sampleInterval;

	// Token: 0x04000DEE RID: 3566
	private float extraLag;

	// Token: 0x04000DEF RID: 3567
	private float velocityLeadFraction = 0.5f;

	// Token: 0x04000DF0 RID: 3568
	private bool isAsleep;
}
