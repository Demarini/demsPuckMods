using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000260 RID: 608
public class FaceoffTracker
{
	// Token: 0x0600134C RID: 4940 RVA: 0x0002D65E File Offset: 0x0002B85E
	public FaceoffTracker(MatchStatistics statistics)
	{
		this.statistics = statistics;
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x0002D678 File Offset: 0x0002B878
	public void Clear()
	{
		this.faceoffs.Clear();
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x0002D685 File Offset: 0x0002B885
	public void Forget(Puck puck)
	{
		this.faceoffs.Remove(puck);
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x0002D694 File Offset: 0x0002B894
	public void Begin()
	{
		IReadOnlyList<Puck> pucks = PuckRegistry.GetPucks(false);
		FaceoffTracker.Faceoff value = new FaceoffTracker.Faceoff(FaceoffTracker.FindCenter(PlayerTeam.Blue), FaceoffTracker.FindCenter(PlayerTeam.Red));
		for (int i = 0; i < pucks.Count; i++)
		{
			this.faceoffs[pucks[i]] = value;
		}
		FaceoffTracker.Logger.Info("Faceoff started between " + PlayerSnapshot.Describe(value.BlueCenter) + " and " + PlayerSnapshot.Describe(value.RedCenter));
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x0002D710 File Offset: 0x0002B910
	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		FaceoffTracker.Faceoff faceoff;
		if (!this.faceoffs.Remove(puck, out faceoff))
		{
			return;
		}
		PlayerTeam valueOrDefault = PlayerUtils.GetOpposingTeam(controller.Team).GetValueOrDefault();
		FaceoffTracker.Logger.Info(string.Format("Faceoff won by {0} when {1} gained control", controller.Team, PlayerSnapshot.Describe(new PlayerSnapshot?(controller))));
		PlayerSnapshot? center = FaceoffTracker.GetCenter(faceoff, controller.Team);
		if (center != null)
		{
			PlayerSnapshot valueOrDefault2 = center.GetValueOrDefault();
			this.statistics.RecordFaceoffWon(valueOrDefault2);
		}
		center = FaceoffTracker.GetCenter(faceoff, valueOrDefault);
		if (center != null)
		{
			PlayerSnapshot valueOrDefault3 = center.GetValueOrDefault();
			this.statistics.RecordFaceoffLost(valueOrDefault3);
		}
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x0002D7C4 File Offset: 0x0002B9C4
	private static PlayerSnapshot? GetCenter(FaceoffTracker.Faceoff faceoff, PlayerTeam team)
	{
		if (team == PlayerTeam.Blue)
		{
			return faceoff.BlueCenter;
		}
		if (team != PlayerTeam.Red)
		{
			return null;
		}
		return faceoff.RedCenter;
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x0002D7F4 File Offset: 0x0002B9F4
	private static PlayerSnapshot? FindCenter(PlayerTeam team)
	{
		PlayerPosition playerPosition = PlayerRegistry.GetPlayerPosition(team, "C");
		if (!playerPosition || !playerPosition.IsClaimed)
		{
			return null;
		}
		return new PlayerSnapshot?(PlayerSnapshot.From(playerPosition.ClaimedByPlayer));
	}

	// Token: 0x040006F0 RID: 1776
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("FaceoffTracker");

	// Token: 0x040006F1 RID: 1777
	private readonly MatchStatistics statistics;

	// Token: 0x040006F2 RID: 1778
	private readonly Dictionary<Puck, FaceoffTracker.Faceoff> faceoffs = new Dictionary<Puck, FaceoffTracker.Faceoff>();

	// Token: 0x02000261 RID: 609
	private readonly struct Faceoff : IEquatable<FaceoffTracker.Faceoff>
	{
		// Token: 0x06001354 RID: 4948 RVA: 0x0002D848 File Offset: 0x0002BA48
		public Faceoff(PlayerSnapshot? BlueCenter, PlayerSnapshot? RedCenter)
		{
			this.BlueCenter = BlueCenter;
			this.RedCenter = RedCenter;
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x0002D858 File Offset: 0x0002BA58
		// (set) Token: 0x06001356 RID: 4950 RVA: 0x0002D860 File Offset: 0x0002BA60
		public PlayerSnapshot? BlueCenter { get; set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0002D869 File Offset: 0x0002BA69
		// (set) Token: 0x06001358 RID: 4952 RVA: 0x0002D871 File Offset: 0x0002BA71
		public PlayerSnapshot? RedCenter { get; set; }

		// Token: 0x06001359 RID: 4953 RVA: 0x0002D87C File Offset: 0x0002BA7C
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Faceoff");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x0002D8C8 File Offset: 0x0002BAC8
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("BlueCenter = ");
			builder.Append(this.BlueCenter.ToString());
			builder.Append(", RedCenter = ");
			builder.Append(this.RedCenter.ToString());
			return true;
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x0002D924 File Offset: 0x0002BB24
		[CompilerGenerated]
		public static bool operator !=(FaceoffTracker.Faceoff left, FaceoffTracker.Faceoff right)
		{
			return !(left == right);
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x0002D930 File Offset: 0x0002BB30
		[CompilerGenerated]
		public static bool operator ==(FaceoffTracker.Faceoff left, FaceoffTracker.Faceoff right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0002D93A File Offset: 0x0002BB3A
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<PlayerSnapshot?>.Default.GetHashCode(this.<BlueCenter>k__BackingField) * -1521134295 + EqualityComparer<PlayerSnapshot?>.Default.GetHashCode(this.<RedCenter>k__BackingField);
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0002D963 File Offset: 0x0002BB63
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is FaceoffTracker.Faceoff && this.Equals((FaceoffTracker.Faceoff)obj);
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0002D97B File Offset: 0x0002BB7B
		[CompilerGenerated]
		public bool Equals(FaceoffTracker.Faceoff other)
		{
			return EqualityComparer<PlayerSnapshot?>.Default.Equals(this.<BlueCenter>k__BackingField, other.<BlueCenter>k__BackingField) && EqualityComparer<PlayerSnapshot?>.Default.Equals(this.<RedCenter>k__BackingField, other.<RedCenter>k__BackingField);
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0002D9AD File Offset: 0x0002BBAD
		[CompilerGenerated]
		public void Deconstruct(out PlayerSnapshot? BlueCenter, out PlayerSnapshot? RedCenter)
		{
			BlueCenter = this.BlueCenter;
			RedCenter = this.RedCenter;
		}
	}
}
