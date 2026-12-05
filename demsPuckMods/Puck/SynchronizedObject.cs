using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020003FE RID: 1022
public class SynchronizedObject : NetworkBehaviour
{
	// Token: 0x1700058B RID: 1419
	// (get) Token: 0x06002351 RID: 9041 RVA: 0x0006155B File Offset: 0x0005F75B
	public bool IsDrivenExternally
	{
		get
		{
			return this.Rigidbody.isKinematic;
		}
	}

	// Token: 0x06002352 RID: 9042 RVA: 0x00061568 File Offset: 0x0005F768
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.clientInterpolator = new SynchronizedObjectInterpolator(64);
		this.clientSmoothing = new SynchronizedObjectSmoothing();
	}

	// Token: 0x06002353 RID: 9043 RVA: 0x0006158E File Offset: 0x0005F78E
	protected override void OnNetworkPostSpawn()
	{
		EventManager.Trigger<SynchronizedObjectSpawned>(new SynchronizedObjectSpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06002354 RID: 9044 RVA: 0x000615A1 File Offset: 0x0005F7A1
	public override void OnNetworkDespawn()
	{
		EventManager.Trigger<SynchronizedObjectDespawned>(new SynchronizedObjectDespawned(this));
		base.OnNetworkDespawn();
	}

	// Token: 0x06002355 RID: 9045 RVA: 0x000615B4 File Offset: 0x0005F7B4
	public void DriveExternally(SynchronizedObjectDriveCadence cadence)
	{
		this.Rigidbody.isKinematic = true;
		this.Rigidbody.interpolation = SynchronizedObject.GetDrivenInterpolation(cadence);
	}

	// Token: 0x06002356 RID: 9046 RVA: 0x000615D3 File Offset: 0x0005F7D3
	private static RigidbodyInterpolation GetDrivenInterpolation(SynchronizedObjectDriveCadence cadence)
	{
		if (cadence != SynchronizedObjectDriveCadence.PerTick || ApplicationManager.IsDedicatedGameServer)
		{
			return RigidbodyInterpolation.None;
		}
		return RigidbodyInterpolation.Interpolate;
	}

	// Token: 0x06002357 RID: 9047 RVA: 0x000615E9 File Offset: 0x0005F7E9
	public void SetDrivenPose(in SynchronizedObjectPose pose)
	{
		this.drivenPose = pose;
		this.hasDrivenPose = true;
		this.Rigidbody.Move(pose.Position, pose.Rotation);
	}

	// Token: 0x06002358 RID: 9048 RVA: 0x00061618 File Offset: 0x0005F818
	public SynchronizedObjectPose GetPose()
	{
		if (this.hasDrivenPose)
		{
			return this.drivenPose;
		}
		return new SynchronizedObjectPose
		{
			Position = this.Rigidbody.position,
			Rotation = this.Rigidbody.rotation,
			LinearVelocity = this.GetLinearVelocityAtPosition(),
			AngularVelocity = this.Rigidbody.angularVelocity
		};
	}

	// Token: 0x06002359 RID: 9049 RVA: 0x00061680 File Offset: 0x0005F880
	public Vector3 GetLinearVelocityAtPosition()
	{
		return this.Rigidbody.GetPointVelocity(this.Rigidbody.position);
	}

	// Token: 0x0600235A RID: 9050 RVA: 0x00061698 File Offset: 0x0005F898
	public bool Client_HasNewerDataThan(double serverTime)
	{
		return this.clientInterpolator.HasDataAtLeastAsNewAs(serverTime);
	}

	// Token: 0x0600235B RID: 9051 RVA: 0x000616A6 File Offset: 0x0005F8A6
	public void Client_ApplyReliableSynchronizedObjectData(Vector3 position, Quaternion rotation, double serverTime)
	{
		if (this.Client_HasNewerDataThan(serverTime))
		{
			return;
		}
		this.clientInterpolator.MarkReceived(serverTime);
		base.transform.SetPositionAndRotation(position, rotation);
	}

	// Token: 0x0600235C RID: 9052 RVA: 0x000616CB File Offset: 0x0005F8CB
	public void Client_BufferSynchronizedObjectData(Vector3 position, Quaternion rotation, Vector3 linearVelocity, Vector3 angularVelocity, double serverTime, float tickInterval, byte tickRateDivisor)
	{
		if (this.clientInterpolator.Append(position, rotation, linearVelocity, angularVelocity, serverTime, tickInterval, tickRateDivisor))
		{
			this.clientSmoothing.MarkNewSample();
		}
	}

	// Token: 0x0600235D RID: 9053 RVA: 0x000616F0 File Offset: 0x0005F8F0
	public void Client_SetAsleep()
	{
		this.clientInterpolator.SetAsleep();
		this.PredictedLinearVelocity = Vector3.zero;
		this.PredictedAngularVelocity = Vector3.zero;
	}

	// Token: 0x0600235E RID: 9054 RVA: 0x00061713 File Offset: 0x0005F913
	public void Client_ResetInterpolation()
	{
		this.clientInterpolator.Reset();
		this.clientSmoothing.Reset();
	}

	// Token: 0x0600235F RID: 9055 RVA: 0x0006172C File Offset: 0x0005F92C
	public SynchronizedObjectPlayback Client_Interpolate(double localTimeline, float deltaTime, float latencyCompensationTime, float maxPositionExtrapolationTicks, float maxRotationExtrapolationTicks)
	{
		if (!this.clientInterpolator.HasSamples)
		{
			return SynchronizedObjectPlayback.None;
		}
		double sampleTime = localTimeline + (double)latencyCompensationTime - (double)this.clientInterpolator.ExtraLag;
		float extraLag = this.clientInterpolator.ExtraLag;
		double sampleTime2;
		float projectionTime;
		if (this.clientSmoothing.TryBeginAbsorb(out sampleTime2, out projectionTime))
		{
			SynchronizedObjectSmoothing synchronizedObjectSmoothing = this.clientSmoothing;
			SynchronizedObjectPlayback synchronizedObjectPlayback;
			SynchronizedObjectPose synchronizedObjectPose = this.clientInterpolator.Evaluate(sampleTime2, projectionTime, maxPositionExtrapolationTicks, maxRotationExtrapolationTicks, out synchronizedObjectPlayback);
			synchronizedObjectSmoothing.Absorb(synchronizedObjectPose);
		}
		SynchronizedObjectPlayback result;
		SynchronizedObjectPose synchronizedObjectPose2 = this.clientSmoothing.Apply(this.clientInterpolator.Evaluate(sampleTime, extraLag, maxPositionExtrapolationTicks, maxRotationExtrapolationTicks, out result), deltaTime, this.clientInterpolator.SampleInterval);
		base.transform.SetPositionAndRotation(synchronizedObjectPose2.Position, synchronizedObjectPose2.Rotation);
		this.PredictedLinearVelocity = synchronizedObjectPose2.LinearVelocity;
		this.PredictedAngularVelocity = synchronizedObjectPose2.AngularVelocity;
		this.clientSmoothing.CaptureRenderedPose(synchronizedObjectPose2, sampleTime, extraLag);
		return result;
	}

	// Token: 0x06002360 RID: 9056 RVA: 0x00061809 File Offset: 0x0005FA09
	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();
		if (!NetworkManager.Singleton.IsServer)
		{
			this.DriveExternally(SynchronizedObjectDriveCadence.PerFrame);
		}
	}

	// Token: 0x06002362 RID: 9058 RVA: 0x00061850 File Offset: 0x0005FA50
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06002363 RID: 9059 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06002364 RID: 9060 RVA: 0x00061866 File Offset: 0x0005FA66
	protected internal override string __getTypeName()
	{
		return "SynchronizedObject";
	}

	// Token: 0x04000E98 RID: 3736
	private const int ClientSampleCapacity = 64;

	// Token: 0x04000E99 RID: 3737
	[Header("Settings")]
	[Tooltip("Lets Server Lod Bands on Synchronized Object Manager override the server defaults for this object by its distance from each player. Disabling it keeps the defaults at every distance.")]
	public bool UseLod = true;

	// Token: 0x04000E9A RID: 3738
	[Tooltip("Lets Server Culling on Synchronized Object Manager override the server defaults and any LOD band for this object while it is behind a player's camera. Disabling it keeps whatever the distance produced.")]
	public bool UseCulling = true;

	// Token: 0x04000E9B RID: 3739
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000E9C RID: 3740
	[HideInInspector]
	public Vector3 PredictedLinearVelocity = Vector3.zero;

	// Token: 0x04000E9D RID: 3741
	[HideInInspector]
	public Vector3 PredictedAngularVelocity = Vector3.zero;

	// Token: 0x04000E9E RID: 3742
	private SynchronizedObjectInterpolator clientInterpolator;

	// Token: 0x04000E9F RID: 3743
	private SynchronizedObjectSmoothing clientSmoothing;

	// Token: 0x04000EA0 RID: 3744
	private bool hasDrivenPose;

	// Token: 0x04000EA1 RID: 3745
	private SynchronizedObjectPose drivenPose;
}
