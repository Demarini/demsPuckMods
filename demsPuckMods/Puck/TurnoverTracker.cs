using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000275 RID: 629
public class TurnoverTracker
{
	// Token: 0x06001439 RID: 5177 RVA: 0x0002FFED File Offset: 0x0002E1ED
	public TurnoverTracker(MatchStatistics statistics)
	{
		this.statistics = statistics;
	}

	// Token: 0x0600143A RID: 5178 RVA: 0x00030007 File Offset: 0x0002E207
	public void Clear()
	{
		this.challenges.Clear();
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x00030014 File Offset: 0x0002E214
	public void Forget(Puck puck)
	{
		this.challenges.Remove(puck);
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x00030024 File Offset: 0x0002E224
	public void HandleStickTouch(Puck puck, PlayerSnapshot toucher)
	{
		Player controller = puck.Controller;
		if (!controller || controller.Team == toucher.Team)
		{
			return;
		}
		this.GetOrAddChallenges(puck).Add(new TurnoverTracker.Challenge(toucher.SteamId, PlayerSnapshot.From(controller)));
	}

	// Token: 0x0600143D RID: 5181 RVA: 0x00030070 File Offset: 0x0002E270
	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		List<TurnoverTracker.Challenge> list;
		if (!this.challenges.Remove(puck, out list))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].ChallengerSteamId == controller.SteamId)
			{
				this.statistics.RecordTakeaway(controller, list[i].Controller);
				return;
			}
		}
	}

	// Token: 0x0600143E RID: 5182 RVA: 0x000300D8 File Offset: 0x0002E2D8
	private List<TurnoverTracker.Challenge> GetOrAddChallenges(Puck puck)
	{
		List<TurnoverTracker.Challenge> list;
		if (!this.challenges.TryGetValue(puck, out list))
		{
			list = new List<TurnoverTracker.Challenge>();
			this.challenges.Add(puck, list);
		}
		return list;
	}

	// Token: 0x04000743 RID: 1859
	private readonly MatchStatistics statistics;

	// Token: 0x04000744 RID: 1860
	private readonly Dictionary<Puck, List<TurnoverTracker.Challenge>> challenges = new Dictionary<Puck, List<TurnoverTracker.Challenge>>();

	// Token: 0x02000276 RID: 630
	private readonly struct Challenge : IEquatable<TurnoverTracker.Challenge>
	{
		// Token: 0x0600143F RID: 5183 RVA: 0x00030109 File Offset: 0x0002E309
		public Challenge(string ChallengerSteamId, PlayerSnapshot Controller)
		{
			this.ChallengerSteamId = ChallengerSteamId;
			this.Controller = Controller;
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x00030119 File Offset: 0x0002E319
		// (set) Token: 0x06001441 RID: 5185 RVA: 0x00030121 File Offset: 0x0002E321
		public string ChallengerSteamId { get; set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x0003012A File Offset: 0x0002E32A
		// (set) Token: 0x06001443 RID: 5187 RVA: 0x00030132 File Offset: 0x0002E332
		public PlayerSnapshot Controller { get; set; }

		// Token: 0x06001444 RID: 5188 RVA: 0x0003013C File Offset: 0x0002E33C
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Challenge");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00030188 File Offset: 0x0002E388
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("ChallengerSteamId = ");
			builder.Append(this.ChallengerSteamId);
			builder.Append(", Controller = ");
			builder.Append(this.Controller.ToString());
			return true;
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x000301D6 File Offset: 0x0002E3D6
		[CompilerGenerated]
		public static bool operator !=(TurnoverTracker.Challenge left, TurnoverTracker.Challenge right)
		{
			return !(left == right);
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000301E2 File Offset: 0x0002E3E2
		[CompilerGenerated]
		public static bool operator ==(TurnoverTracker.Challenge left, TurnoverTracker.Challenge right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x000301EC File Offset: 0x0002E3EC
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<string>.Default.GetHashCode(this.<ChallengerSteamId>k__BackingField) * -1521134295 + EqualityComparer<PlayerSnapshot>.Default.GetHashCode(this.<Controller>k__BackingField);
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00030215 File Offset: 0x0002E415
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is TurnoverTracker.Challenge && this.Equals((TurnoverTracker.Challenge)obj);
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0003022D File Offset: 0x0002E42D
		[CompilerGenerated]
		public bool Equals(TurnoverTracker.Challenge other)
		{
			return EqualityComparer<string>.Default.Equals(this.<ChallengerSteamId>k__BackingField, other.<ChallengerSteamId>k__BackingField) && EqualityComparer<PlayerSnapshot>.Default.Equals(this.<Controller>k__BackingField, other.<Controller>k__BackingField);
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0003025F File Offset: 0x0002E45F
		[CompilerGenerated]
		public void Deconstruct(out string ChallengerSteamId, out PlayerSnapshot Controller)
		{
			ChallengerSteamId = this.ChallengerSteamId;
			Controller = this.Controller;
		}
	}
}
