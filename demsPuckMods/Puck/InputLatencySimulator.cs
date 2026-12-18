using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class InputLatencySimulator
{
	private readonly record struct DelayedRpc(double DueTime, Action Rpc);

	private readonly Player player;

	private readonly Queue<DelayedRpc> delayedRpcs = new Queue<DelayedRpc>();

	private double lastDueTime;

	public InputLatencySimulator(Player player)
	{
		this.player = player;
	}

	public void Send(Action<RpcParams> rpc)
	{
		if (ShouldDelay())
		{
			Delay(delegate
			{
				rpc(default(RpcParams));
			});
		}
		else
		{
			rpc(default(RpcParams));
		}
	}

	public void Send<T>(Action<T, RpcParams> rpc, T value)
	{
		if (ShouldDelay())
		{
			Delay(delegate
			{
				rpc(value, default(RpcParams));
			});
		}
		else
		{
			rpc(value, default(RpcParams));
		}
	}

	public void Send<T1, T2>(Action<T1, T2, RpcParams> rpc, T1 first, T2 second)
	{
		if (ShouldDelay())
		{
			Delay(delegate
			{
				rpc(first, second, default(RpcParams));
			});
		}
		else
		{
			rpc(first, second, default(RpcParams));
		}
	}

	public void Send<T1, T2, T3>(Action<T1, T2, T3, RpcParams> rpc, T1 first, T2 second, T3 third)
	{
		if (ShouldDelay())
		{
			Delay(delegate
			{
				rpc(first, second, third, default(RpcParams));
			});
		}
		else
		{
			rpc(first, second, third, default(RpcParams));
		}
	}

	public void SendDue()
	{
		double num = TimeManager.AppTime + (double)TimeManager.AppDeltaTime / 2.0;
		while (delayedRpcs.Count > 0 && delayedRpcs.Peek().DueTime <= num)
		{
			delayedRpcs.Dequeue().Rpc();
		}
	}

	public void Clear()
	{
		delayedRpcs.Clear();
		lastDueTime = 0.0;
	}

	private bool ShouldDelay()
	{
		if (delayedRpcs.Count <= 0)
		{
			return IsSimulating();
		}
		return true;
	}

	private bool IsSimulating()
	{
		if (player.IsLocalPlayer && !player.IsReplay)
		{
			return PracticeLatencyUtils.IsSimulating();
		}
		return false;
	}

	private void Delay(Action rpc)
	{
		double num = (IsSimulating() ? GetSimulatedDelay() : 0.0);
		double dueTime = (lastDueTime = Math.Max(TimeManager.AppTime + num, lastDueTime));
		delayedRpcs.Enqueue(new DelayedRpc(dueTime, rpc));
	}

	private double GetSimulatedDelay()
	{
		return Math.Max((double)SettingsManager.PracticeLatency / 1000.0 + GetNetworkBufferingDelay(), 0.0);
	}

	private static double GetNetworkBufferingDelay()
	{
		return (0f - SettingsUtils.GetTargetTimelinePositionFromNetworkBuffering(SettingsManager.NetworkBuffering)) * Time.fixedDeltaTime;
	}
}
