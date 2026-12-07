using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class TutorialManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TutorialManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool isHostingOnboarding;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static TutorialGuidance guidance;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		isHostingOnboarding = false;
		IsCompleted = false;
		IsFirstLaunch = false;
	}, "TutorialManager");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static bool IsCompleted { get; private set; }

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static bool IsFirstLaunch { get; private set; }

	public static bool IsOnboarding
	{
		get
		{
			if (!IsFirstLaunch)
			{
				return isHostingOnboarding;
			}
			return true;
		}
	}

	public static bool IsCompetitiveUnlocked => IsCompleted;

	public static void Initialize()
	{
		IsCompleted = SaveManager.GetBool("isTutorialCompleted", defaultValue: false);
		IsFirstLaunch = SaveManager.GetBool("isFirstLaunch", defaultValue: true);
		isHostingOnboarding = false;
		SaveManager.SetBool("isFirstLaunch", value: false);
		guidance = new TutorialGuidance();
		eventListener.Subscribe<TutorialProgressChanged>(OnTutorialProgressChanged);
		eventListener.Subscribe<UIPhaseChanged>(OnUIPhaseChanged);
		eventListener.Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		eventListener.Subscribe<ServerStartFailed>(OnServerStartFailed);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
		guidance.Dispose();
		guidance = null;
	}

	public static void SetCompleted(bool value)
	{
		if (IsCompleted != value)
		{
			bool isCompleted = IsCompleted;
			IsCompleted = value;
			SaveManager.SetBool("isTutorialCompleted", value);
			Logger.Info($"Tutorial completed changed to {value}");
			EventManager.Trigger(new TutorialCompletedChanged(isCompleted, value));
		}
	}

	public static void SetFirstLaunch(bool value)
	{
		bool isOnboarding = IsOnboarding;
		IsFirstLaunch = value;
		SaveManager.SetBool("isFirstLaunch", value);
		RaiseOnboardingChanged(isOnboarding);
	}

	private static void SetHostingOnboarding(bool isHosting)
	{
		bool isOnboarding = IsOnboarding;
		isHostingOnboarding = isHosting;
		RaiseOnboardingChanged(isOnboarding);
	}

	private static void RaiseOnboardingChanged(bool wasOnboarding)
	{
		if (IsOnboarding != wasOnboarding)
		{
			EventManager.Trigger(new TutorialOnboardingChanged(wasOnboarding, IsOnboarding));
		}
	}

	public static bool IsGameUIHidden(TutorialGameUI gameUI)
	{
		if (!GlobalStateManager.Server.IsTutorial)
		{
			return false;
		}
		IReadOnlyList<TutorialLesson> lessons = TutorialLessonCatalog.Lessons;
		for (int i = 0; i <= GlobalStateManager.TutorialProgress.LessonIndex && i < lessons.Count; i++)
		{
			if (lessons[i].IntroducedGameUI == gameUI)
			{
				return false;
			}
		}
		return true;
	}

	private static void OnTutorialProgressChanged(TutorialProgressChanged message)
	{
		if (!message.NewProgress.IsSameStage(message.OldProgress))
		{
			EventManager.Trigger(new UIHighlightsChangeRequested("tutorial", GetHighlights(message.NewProgress)));
		}
		if (TutorialProgress.IsStepCompleted(message.OldProgress, message.NewProgress))
		{
			EventManager.Trigger<TutorialStepCompleted>();
		}
		else if (TutorialProgress.IsGoalReached(message.OldProgress, message.NewProgress))
		{
			EventManager.Trigger<TutorialGoalReached>();
		}
		if (message.NewProgress.Status == TutorialStatus.Completed && message.OldProgress.Status != TutorialStatus.Completed)
		{
			SetCompleted(value: true);
			EventManager.Trigger<TutorialRunCompleted>();
		}
	}

	private static void OnUIPhaseChanged(UIPhaseChanged message)
	{
		if (message.NewUIPhase == UIPhase.Playing)
		{
			SetHostingOnboarding(isHosting: false);
		}
		TryStartOnboarding();
	}

	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		TryStartOnboarding();
	}

	private static void OnServerStartFailed(ServerStartFailed message)
	{
		SetHostingOnboarding(isHosting: false);
	}

	private static void OnServerStopped(ServerStopped message)
	{
		SetHostingOnboarding(isHosting: false);
	}

	private static void TryStartOnboarding()
	{
		bool flag = GlobalStateManager.UIPhase == UIPhase.LockerRoom && GlobalStateManager.PlayerState.PlayerData != null;
		if (IsFirstLaunch && flag)
		{
			SetHostingOnboarding(isHosting: true);
			SetFirstLaunch(value: false);
			Logger.Info("Starting onboarding with the tutorial");
			EventManager.Trigger<TutorialHostRequested>();
		}
	}

	private static IReadOnlyList<UIHighlight> GetHighlights(TutorialProgress progress)
	{
		TutorialObjective openObjective = TutorialLessonCatalog.GetOpenObjective(progress);
		if (openObjective == null)
		{
			return Array.Empty<UIHighlight>();
		}
		return openObjective.GetHighlights(progress);
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		isHostingOnboarding = false;
		IsCompleted = false;
		IsFirstLaunch = false;
	}
}
