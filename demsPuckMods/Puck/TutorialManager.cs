using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000533 RID: 1331
public static class TutorialManager
{
	// Token: 0x1700073C RID: 1852
	// (get) Token: 0x06002FAD RID: 12205 RVA: 0x0007BD19 File Offset: 0x00079F19
	// (set) Token: 0x06002FAE RID: 12206 RVA: 0x0007BD20 File Offset: 0x00079F20
	[AutoStaticsCleanup]
	public static bool IsCompleted { get; private set; }

	// Token: 0x1700073D RID: 1853
	// (get) Token: 0x06002FAF RID: 12207 RVA: 0x0007BD28 File Offset: 0x00079F28
	// (set) Token: 0x06002FB0 RID: 12208 RVA: 0x0007BD2F File Offset: 0x00079F2F
	[AutoStaticsCleanup]
	public static bool IsFirstLaunch { get; private set; }

	// Token: 0x1700073E RID: 1854
	// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x0007BD37 File Offset: 0x00079F37
	public static bool IsOnboarding
	{
		get
		{
			return TutorialManager.IsFirstLaunch || TutorialManager.isHostingOnboarding;
		}
	}

	// Token: 0x1700073F RID: 1855
	// (get) Token: 0x06002FB2 RID: 12210 RVA: 0x0007BD47 File Offset: 0x00079F47
	public static bool IsCompetitiveUnlocked
	{
		get
		{
			return TutorialManager.IsCompleted;
		}
	}

	// Token: 0x06002FB3 RID: 12211 RVA: 0x0007BD50 File Offset: 0x00079F50
	public static void Initialize()
	{
		TutorialManager.IsCompleted = SaveManager.GetBool("isTutorialCompleted", false);
		TutorialManager.IsFirstLaunch = SaveManager.GetBool("isFirstLaunch", true);
		TutorialManager.isHostingOnboarding = false;
		SaveManager.SetBool("isFirstLaunch", false);
		TutorialManager.guidance = new TutorialGuidance();
		TutorialManager.eventListener.Subscribe<TutorialProgressChanged>(new Action<TutorialProgressChanged>(TutorialManager.OnTutorialProgressChanged));
		TutorialManager.eventListener.Subscribe<UIPhaseChanged>(new Action<UIPhaseChanged>(TutorialManager.OnUIPhaseChanged));
		TutorialManager.eventListener.Subscribe<PlayerDataChanged>(new Action<PlayerDataChanged>(TutorialManager.OnPlayerDataChanged));
		TutorialManager.eventListener.Subscribe<ServerStartFailed>(new Action<ServerStartFailed>(TutorialManager.OnServerStartFailed));
		TutorialManager.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(TutorialManager.OnServerStopped));
	}

	// Token: 0x06002FB4 RID: 12212 RVA: 0x0007BE06 File Offset: 0x0007A006
	public static void Dispose()
	{
		TutorialManager.eventListener.Dispose();
		TutorialManager.guidance.Dispose();
		TutorialManager.guidance = null;
	}

	// Token: 0x06002FB5 RID: 12213 RVA: 0x0007BE24 File Offset: 0x0007A024
	public static void SetCompleted(bool value)
	{
		if (TutorialManager.IsCompleted == value)
		{
			return;
		}
		bool isCompleted = TutorialManager.IsCompleted;
		TutorialManager.IsCompleted = value;
		SaveManager.SetBool("isTutorialCompleted", value);
		TutorialManager.Logger.Info(string.Format("Tutorial completed changed to {0}", value));
		EventManager.Trigger<TutorialCompletedChanged>(new TutorialCompletedChanged(isCompleted, value));
	}

	// Token: 0x06002FB6 RID: 12214 RVA: 0x0007BE75 File Offset: 0x0007A075
	public static void SetFirstLaunch(bool value)
	{
		bool isOnboarding = TutorialManager.IsOnboarding;
		TutorialManager.IsFirstLaunch = value;
		SaveManager.SetBool("isFirstLaunch", value);
		TutorialManager.RaiseOnboardingChanged(isOnboarding);
	}

	// Token: 0x06002FB7 RID: 12215 RVA: 0x0007BE92 File Offset: 0x0007A092
	private static void SetHostingOnboarding(bool isHosting)
	{
		bool isOnboarding = TutorialManager.IsOnboarding;
		TutorialManager.isHostingOnboarding = isHosting;
		TutorialManager.RaiseOnboardingChanged(isOnboarding);
	}

	// Token: 0x06002FB8 RID: 12216 RVA: 0x0007BEA4 File Offset: 0x0007A0A4
	private static void RaiseOnboardingChanged(bool wasOnboarding)
	{
		if (TutorialManager.IsOnboarding == wasOnboarding)
		{
			return;
		}
		EventManager.Trigger<TutorialOnboardingChanged>(new TutorialOnboardingChanged(wasOnboarding, TutorialManager.IsOnboarding));
	}

	// Token: 0x06002FB9 RID: 12217 RVA: 0x0007BEC0 File Offset: 0x0007A0C0
	public static bool IsGameUIHidden(TutorialGameUI gameUI)
	{
		if (!GlobalStateManager.Server.IsTutorial)
		{
			return false;
		}
		IReadOnlyList<TutorialLesson> lessons = TutorialLessonCatalog.Lessons;
		int num = 0;
		while (num <= GlobalStateManager.TutorialProgress.LessonIndex && num < lessons.Count)
		{
			if (lessons[num].IntroducedGameUI == gameUI)
			{
				return false;
			}
			num++;
		}
		return true;
	}

	// Token: 0x06002FBA RID: 12218 RVA: 0x0007BF14 File Offset: 0x0007A114
	private static void OnTutorialProgressChanged(TutorialProgressChanged message)
	{
		if (!message.NewProgress.IsSameStage(message.OldProgress))
		{
			EventManager.Trigger<UIHighlightsChangeRequested>(new UIHighlightsChangeRequested("tutorial", TutorialManager.GetHighlights(message.NewProgress)));
		}
		if (TutorialProgress.IsStepCompleted(message.OldProgress, message.NewProgress))
		{
			EventManager.Trigger<TutorialStepCompleted>();
		}
		else if (TutorialProgress.IsGoalReached(message.OldProgress, message.NewProgress))
		{
			EventManager.Trigger<TutorialGoalReached>();
		}
		if (message.NewProgress.Status != TutorialStatus.Completed || message.OldProgress.Status == TutorialStatus.Completed)
		{
			return;
		}
		TutorialManager.SetCompleted(true);
		EventManager.Trigger<TutorialRunCompleted>();
	}

	// Token: 0x06002FBB RID: 12219 RVA: 0x0007BFBC File Offset: 0x0007A1BC
	private static void OnUIPhaseChanged(UIPhaseChanged message)
	{
		if (message.NewUIPhase == UIPhase.Playing)
		{
			TutorialManager.SetHostingOnboarding(false);
		}
		TutorialManager.TryStartOnboarding();
	}

	// Token: 0x06002FBC RID: 12220 RVA: 0x0007BFD3 File Offset: 0x0007A1D3
	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		TutorialManager.TryStartOnboarding();
	}

	// Token: 0x06002FBD RID: 12221 RVA: 0x0007BFDA File Offset: 0x0007A1DA
	private static void OnServerStartFailed(ServerStartFailed message)
	{
		TutorialManager.SetHostingOnboarding(false);
	}

	// Token: 0x06002FBE RID: 12222 RVA: 0x0007BFDA File Offset: 0x0007A1DA
	private static void OnServerStopped(ServerStopped message)
	{
		TutorialManager.SetHostingOnboarding(false);
	}

	// Token: 0x06002FBF RID: 12223 RVA: 0x0007BFE4 File Offset: 0x0007A1E4
	private static void TryStartOnboarding()
	{
		bool flag = GlobalStateManager.UIPhase == UIPhase.LockerRoom && GlobalStateManager.PlayerState.PlayerData != null;
		if (!TutorialManager.IsFirstLaunch || !flag)
		{
			return;
		}
		TutorialManager.SetHostingOnboarding(true);
		TutorialManager.SetFirstLaunch(false);
		TutorialManager.Logger.Info("Starting onboarding with the tutorial");
		EventManager.Trigger<TutorialHostRequested>();
	}

	// Token: 0x06002FC0 RID: 12224 RVA: 0x0007C038 File Offset: 0x0007A238
	private static IReadOnlyList<UIHighlight> GetHighlights(TutorialProgress progress)
	{
		TutorialObjective openObjective = TutorialLessonCatalog.GetOpenObjective(progress);
		if (openObjective == null)
		{
			return Array.Empty<UIHighlight>();
		}
		return openObjective.GetHighlights(progress);
	}

	// Token: 0x06002FC1 RID: 12225 RVA: 0x0007C05E File Offset: 0x0007A25E
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		TutorialManager.isHostingOnboarding = false;
		TutorialManager.IsCompleted = false;
		TutorialManager.IsFirstLaunch = false;
	}

	// Token: 0x04001226 RID: 4646
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("TutorialManager");

	// Token: 0x04001227 RID: 4647
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x0400122A RID: 4650
	[AutoStaticsCleanup]
	private static bool isHostingOnboarding;

	// Token: 0x0400122B RID: 4651
	[NoAutoStaticsCleanup]
	private static TutorialGuidance guidance;

	// Token: 0x0400122C RID: 4652
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(TutorialManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "TutorialManager");
}
