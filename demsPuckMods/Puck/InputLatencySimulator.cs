using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// Token: 0x0200030D RID: 781
public class InputLatencySimulator
{
	// Token: 0x060019B6 RID: 6582 RVA: 0x00041168 File Offset: 0x0003F368
	public InputLatencySimulator(Player player)
	{
		this.player = player;
	}

	// Token: 0x060019B7 RID: 6583 RVA: 0x00041184 File Offset: 0x0003F384
	public void Send(Action<RpcParams> rpc)
	{
		if (this.ShouldDelay())
		{
			this.Delay(delegate
			{
				rpc(default(RpcParams));
			});
			return;
		}
		rpc(default(RpcParams));
	}

	// Token: 0x060019B8 RID: 6584 RVA: 0x000411D0 File Offset: 0x0003F3D0
	public void Send<T>(Action<T, RpcParams> rpc, T value)
	{
		if (this.ShouldDelay())
		{
			this.Delay(delegate
			{
				rpc(value, default(RpcParams));
			});
			return;
		}
		rpc(value, default(RpcParams));
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x00041228 File Offset: 0x0003F428
	public void Send<T1, T2>(Action<T1, T2, RpcParams> rpc, T1 first, T2 second)
	{
		if (this.ShouldDelay())
		{
			this.Delay(delegate
			{
				rpc(first, second, default(RpcParams));
			});
			return;
		}
		rpc(first, second, default(RpcParams));
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x0004128C File Offset: 0x0003F48C
	public void SendDue()
	{
		double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
		while (this.delayedRpcs.Count > 0 && this.delayedRpcs.Peek().DueTime <= realtimeSinceStartupAsDouble)
		{
			this.delayedRpcs.Dequeue().Rpc();
		}
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x000412DD File Offset: 0x0003F4DD
	public void Clear()
	{
		this.delayedRpcs.Clear();
		this.lastDueTime = 0.0;
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x000412F9 File Offset: 0x0003F4F9
	private bool ShouldDelay()
	{
		return this.delayedRpcs.Count > 0 || this.IsSimulating();
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x00041311 File Offset: 0x0003F511
	private bool IsSimulating()
	{
		return this.player.IsLocalPlayer && !this.player.IsReplay && PracticeLatencyUtils.IsSimulating();
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x00041334 File Offset: 0x0003F534
	private void Delay(Action rpc)
	{
		double num = this.IsSimulating() ? ((double)SettingsManager.PracticeLatency / 1000.0) : 0.0;
		double dueTime = Math.Max(Time.realtimeSinceStartupAsDouble + num, this.lastDueTime);
		this.lastDueTime = dueTime;
		this.delayedRpcs.Enqueue(new InputLatencySimulator.DelayedRpc(dueTime, rpc));
	}

	// Token: 0x040009EA RID: 2538
	private readonly Player player;

	// Token: 0x040009EB RID: 2539
	private readonly Queue<InputLatencySimulator.DelayedRpc> delayedRpcs = new Queue<InputLatencySimulator.DelayedRpc>();

	// Token: 0x040009EC RID: 2540
	private double lastDueTime;

	// Token: 0x0200030E RID: 782
	private readonly struct DelayedRpc : IEquatable<InputLatencySimulator.DelayedRpc>
	{
		// Token: 0x060019BF RID: 6591 RVA: 0x00041391 File Offset: 0x0003F591
		public DelayedRpc(double DueTime, Action Rpc)
		{
			this.DueTime = DueTime;
			this.Rpc = Rpc;
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x000413A1 File Offset: 0x0003F5A1
		// (set) Token: 0x060019C1 RID: 6593 RVA: 0x000413A9 File Offset: 0x0003F5A9
		public double DueTime { get; set; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x000413B2 File Offset: 0x0003F5B2
		// (set) Token: 0x060019C3 RID: 6595 RVA: 0x000413BA File Offset: 0x0003F5BA
		public Action Rpc { get; set; }

		// Token: 0x060019C4 RID: 6596 RVA: 0x000413C4 File Offset: 0x0003F5C4
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DelayedRpc");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x00041410 File Offset: 0x0003F610
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("DueTime = ");
			builder.Append(this.DueTime.ToString());
			builder.Append(", Rpc = ");
			builder.Append(this.Rpc);
			return true;
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x0004145E File Offset: 0x0003F65E
		[CompilerGenerated]
		public static bool operator !=(InputLatencySimulator.DelayedRpc left, InputLatencySimulator.DelayedRpc right)
		{
			return !(left == right);
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x0004146A File Offset: 0x0003F66A
		[CompilerGenerated]
		public static bool operator ==(InputLatencySimulator.DelayedRpc left, InputLatencySimulator.DelayedRpc right)
		{
			return left.Equals(right);
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x00041474 File Offset: 0x0003F674
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<double>.Default.GetHashCode(this.<DueTime>k__BackingField) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(this.<Rpc>k__BackingField);
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x0004149D File Offset: 0x0003F69D
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is InputLatencySimulator.DelayedRpc && this.Equals((InputLatencySimulator.DelayedRpc)obj);
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x000414B5 File Offset: 0x0003F6B5
		[CompilerGenerated]
		public bool Equals(InputLatencySimulator.DelayedRpc other)
		{
			return EqualityComparer<double>.Default.Equals(this.<DueTime>k__BackingField, other.<DueTime>k__BackingField) && EqualityComparer<Action>.Default.Equals(this.<Rpc>k__BackingField, other.<Rpc>k__BackingField);
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x000414E7 File Offset: 0x0003F6E7
		[CompilerGenerated]
		public void Deconstruct(out double DueTime, out Action Rpc)
		{
			DueTime = this.DueTime;
			Rpc = this.Rpc;
		}
	}
}
