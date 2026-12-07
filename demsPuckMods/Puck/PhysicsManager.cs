using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class PhysicsManager : MonoBehaviourSingleton<PhysicsManager>
{
	[Header("Settings")]
	[SerializeField]
	private SimulationMode simulationMode;

	[SerializeField]
	private int tickRate = 100;

	private float tickAccumulator;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		if (PhysicsManager.OnBeforeSimulate != null)
		{
			Delegate[] invocationList = PhysicsManager.OnBeforeSimulate.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				OnBeforeSimulate -= (Action<float>)invocationList[i];
			}
		}
		if (PhysicsManager.OnAfterSimulate != null)
		{
			Delegate[] invocationList = PhysicsManager.OnAfterSimulate.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				OnAfterSimulate -= (Action<float>)invocationList[i];
			}
		}
	}, "PhysicsManager");

	[HideInInspector]
	public SimulationMode SimulationMode
	{
		get
		{
			return Physics.simulationMode;
		}
		set
		{
			if (Physics.simulationMode != value)
			{
				Physics.simulationMode = value;
				tickAccumulator = 0f;
			}
		}
	}

	[HideInInspector]
	public int TickRate
	{
		get
		{
			return tickRate;
		}
		set
		{
			if (tickRate != value)
			{
				int oldTickRate = tickRate;
				tickRate = value;
				Time.fixedDeltaTime = TickInterval;
				EventManager.Trigger(new PhysicsManagerTickRateChanged(oldTickRate, tickRate));
			}
		}
	}

	[HideInInspector]
	public float TickInterval => 1f / (float)TickRate;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static event Action<float> OnBeforeSimulate;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static event Action<float> OnAfterSimulate;

	public override void Awake()
	{
		base.Awake();
		Physics.simulationMode = simulationMode;
		Time.fixedDeltaTime = TickInterval;
		StartCoroutine(AfterFixedUpdateSimulate());
	}

	private void Start()
	{
		EventManager.Trigger(new PhysicsManagerInitialized(tickRate));
	}

	private void FixedUpdate()
	{
		if (Physics.simulationMode == SimulationMode.FixedUpdate)
		{
			PhysicsManager.OnBeforeSimulate?.Invoke(Time.fixedDeltaTime);
		}
	}

	private void Update()
	{
		if (Physics.simulationMode == SimulationMode.Script)
		{
			tickAccumulator += Time.deltaTime;
			if (tickAccumulator >= TickInterval)
			{
				PhysicsManager.OnBeforeSimulate?.Invoke(TickInterval);
				Physics.Simulate(TickInterval);
				PhysicsManager.OnAfterSimulate?.Invoke(TickInterval);
				tickAccumulator -= TickInterval;
			}
		}
	}

	private IEnumerator AfterFixedUpdateSimulate()
	{
		WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();
		while (true)
		{
			yield return waitForFixedUpdate;
			if (Physics.simulationMode == SimulationMode.FixedUpdate)
			{
				PhysicsManager.OnAfterSimulate?.Invoke(Time.fixedDeltaTime);
			}
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		if (PhysicsManager.OnBeforeSimulate != null)
		{
			Delegate[] invocationList = PhysicsManager.OnBeforeSimulate.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				OnBeforeSimulate -= (Action<float>)invocationList[i];
			}
		}
		if (PhysicsManager.OnAfterSimulate != null)
		{
			Delegate[] invocationList = PhysicsManager.OnAfterSimulate.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				OnAfterSimulate -= (Action<float>)invocationList[i];
			}
		}
	}
}
