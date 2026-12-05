using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200025C RID: 604
public class PhysicsManager : MonoBehaviourSingleton<PhysicsManager>
{
	// Token: 0x1400001C RID: 28
	// (add) Token: 0x0600132B RID: 4907 RVA: 0x0002D110 File Offset: 0x0002B310
	// (remove) Token: 0x0600132C RID: 4908 RVA: 0x0002D144 File Offset: 0x0002B344
	[AutoStaticsCleanup]
	public static event Action<float> OnBeforeSimulate;

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x0600132D RID: 4909 RVA: 0x0002D178 File Offset: 0x0002B378
	// (remove) Token: 0x0600132E RID: 4910 RVA: 0x0002D1AC File Offset: 0x0002B3AC
	[AutoStaticsCleanup]
	public static event Action<float> OnAfterSimulate;

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x0600132F RID: 4911 RVA: 0x0002D1DF File Offset: 0x0002B3DF
	// (set) Token: 0x06001330 RID: 4912 RVA: 0x0002D1E6 File Offset: 0x0002B3E6
	[HideInInspector]
	public SimulationMode SimulationMode
	{
		get
		{
			return Physics.simulationMode;
		}
		set
		{
			if (Physics.simulationMode == value)
			{
				return;
			}
			Physics.simulationMode = value;
			this.tickAccumulator = 0f;
		}
	}

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x06001331 RID: 4913 RVA: 0x0002D202 File Offset: 0x0002B402
	// (set) Token: 0x06001332 RID: 4914 RVA: 0x0002D20A File Offset: 0x0002B40A
	[HideInInspector]
	public int TickRate
	{
		get
		{
			return this.tickRate;
		}
		set
		{
			if (this.tickRate == value)
			{
				return;
			}
			int oldTickRate = this.tickRate;
			this.tickRate = value;
			Time.fixedDeltaTime = this.TickInterval;
			EventManager.Trigger<PhysicsManagerTickRateChanged>(new PhysicsManagerTickRateChanged(oldTickRate, this.tickRate));
		}
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x06001333 RID: 4915 RVA: 0x0002D23E File Offset: 0x0002B43E
	[HideInInspector]
	public float TickInterval
	{
		get
		{
			return 1f / (float)this.TickRate;
		}
	}

	// Token: 0x06001334 RID: 4916 RVA: 0x0002D24D File Offset: 0x0002B44D
	public override void Awake()
	{
		base.Awake();
		Physics.simulationMode = this.simulationMode;
		Time.fixedDeltaTime = this.TickInterval;
		base.StartCoroutine(this.AfterFixedUpdateSimulate());
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x0002D278 File Offset: 0x0002B478
	private void Start()
	{
		EventManager.Trigger<PhysicsManagerInitialized>(new PhysicsManagerInitialized(this.tickRate));
	}

	// Token: 0x06001336 RID: 4918 RVA: 0x0002D28A File Offset: 0x0002B48A
	private void FixedUpdate()
	{
		if (Physics.simulationMode != SimulationMode.FixedUpdate)
		{
			return;
		}
		Action<float> onBeforeSimulate = PhysicsManager.OnBeforeSimulate;
		if (onBeforeSimulate == null)
		{
			return;
		}
		onBeforeSimulate(Time.fixedDeltaTime);
	}

	// Token: 0x06001337 RID: 4919 RVA: 0x0002D2A8 File Offset: 0x0002B4A8
	private void Update()
	{
		if (Physics.simulationMode != SimulationMode.Script)
		{
			return;
		}
		this.tickAccumulator += Time.deltaTime;
		if (this.tickAccumulator >= this.TickInterval)
		{
			Action<float> onBeforeSimulate = PhysicsManager.OnBeforeSimulate;
			if (onBeforeSimulate != null)
			{
				onBeforeSimulate(this.TickInterval);
			}
			Physics.Simulate(this.TickInterval);
			Action<float> onAfterSimulate = PhysicsManager.OnAfterSimulate;
			if (onAfterSimulate != null)
			{
				onAfterSimulate(this.TickInterval);
			}
			this.tickAccumulator -= this.TickInterval;
		}
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x0002D328 File Offset: 0x0002B528
	private IEnumerator AfterFixedUpdateSimulate()
	{
		WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();
		for (;;)
		{
			yield return waitForFixedUpdate;
			if (Physics.simulationMode == SimulationMode.FixedUpdate)
			{
				Action<float> onAfterSimulate = PhysicsManager.OnAfterSimulate;
				if (onAfterSimulate != null)
				{
					onAfterSimulate(Time.fixedDeltaTime);
				}
			}
		}
		yield break;
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x0002D330 File Offset: 0x0002B530
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		if (PhysicsManager.OnBeforeSimulate != null)
		{
			Delegate[] invocationList = PhysicsManager.OnBeforeSimulate.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				PhysicsManager.OnBeforeSimulate -= (Action<float>)invocationList[i];
			}
		}
		if (PhysicsManager.OnAfterSimulate != null)
		{
			Delegate[] invocationList = PhysicsManager.OnAfterSimulate.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				PhysicsManager.OnAfterSimulate -= (Action<float>)invocationList[i];
			}
		}
	}

	// Token: 0x040006E3 RID: 1763
	[Header("Settings")]
	[SerializeField]
	private SimulationMode simulationMode;

	// Token: 0x040006E4 RID: 1764
	[SerializeField]
	private int tickRate = 100;

	// Token: 0x040006E7 RID: 1767
	private float tickAccumulator;

	// Token: 0x040006E8 RID: 1768
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(PhysicsManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "PhysicsManager");
}
