using System;
using UnityEngine.UIElements;

public class UIDebug : UIView
{
	private Label buildLabel;

	private Label hintLabel;

	private VisualElement simpleView;

	private Label simpleHintLabel;

	private Label networkingHintLabel;

	private VisualElement simpleRoundTripTimeRow;

	private VisualElement simpleLossRow;

	private Label simpleFramesLabel;

	private Label simpleFrameTimeP95Label;

	private Label simpleRoundTripTimeLabel;

	private Label simpleLossLabel;

	private VisualElement networkingView;

	private VisualElement applicationSectionView;

	private Label applicationFramesLabel;

	private Label applicationFrameTimeAverageLabel;

	private Label applicationFrameTimeP95Label;

	private Label applicationFrameTimeMaxLabel;

	private VisualElement networkSectionView;

	private Label networkSentWireBytesLabel;

	private Label networkSentPacketsLabel;

	private Label networkReceivedWireBytesLabel;

	private Label networkReceivedPacketsLabel;

	private Label networkRoundTripTimeLabel;

	private Label networkStallLabel;

	private VisualElement objectSynchronizationSectionView;

	private Label objectSynchronizationTicksLabel;

	private Label objectSynchronizationTickDeltaAverageLabel;

	private Label objectSynchronizationTickDeltaP95Label;

	private Label objectSynchronizationTickDeltaMaxLabel;

	private Label objectSynchronizationLossLabel;

	private Label objectSynchronizationReorderedLabel;

	private Label objectSynchronizationTimelineLabel;

	private Label objectSynchronizationSpeedLabel;

	private Label objectSynchronizationSnapsLabel;

	private Label objectSynchronizationExtrapolationLabel;

	private const double LossWarningPercentage = 0.01;

	private const double LossErrorPercentage = 0.02;

	private const double ReorderedWarningCount = 1.0;

	private const double ReorderedErrorCount = 2.0;

	private const double TimelineWarningDriftTicks = 0.5;

	private const double TimelineErrorDriftTicks = 1.0;

	private const double SnapWarningCount = 1.0;

	private const double SnapErrorCount = 2.0;

	private const string ErrorColor = "#e74c3c";

	private const string WarningColor = "#ffe97f";

	private const string MutedColor = "#b8b8b8";

	protected override bool ShouldBeVisible => SettingsManager.Debug != DebugMode.Off;

	protected override void Initialize()
	{
		buildLabel = base.View.Query<Label>("BuildLabel");
		hintLabel = base.View.Query<Label>("HintLabel");
		simpleView = base.View.Query<VisualElement>("Simple");
		simpleHintLabel = base.View.Query<Label>("SimpleHintLabel");
		networkingHintLabel = base.View.Query<Label>("NetworkingHintLabel");
		simpleRoundTripTimeRow = base.View.Query<VisualElement>("SimpleRoundTripTimeRow");
		simpleLossRow = base.View.Query<VisualElement>("SimpleLossRow");
		simpleFramesLabel = base.View.Query<Label>("SimpleFramesLabel");
		simpleFrameTimeP95Label = base.View.Query<Label>("SimpleFrameTimeP95Label");
		simpleRoundTripTimeLabel = base.View.Query<Label>("SimpleRoundTripTimeLabel");
		simpleLossLabel = base.View.Query<Label>("SimpleLossLabel");
		networkingView = base.View.Query<VisualElement>("Networking");
		applicationSectionView = base.View.Query<VisualElement>("Application");
		applicationFramesLabel = base.View.Query<Label>("ApplicationFramesLabel");
		applicationFrameTimeAverageLabel = base.View.Query<Label>("ApplicationFrameTimeAverageLabel");
		applicationFrameTimeP95Label = base.View.Query<Label>("ApplicationFrameTimeP95Label");
		applicationFrameTimeMaxLabel = base.View.Query<Label>("ApplicationFrameTimeMaxLabel");
		networkSectionView = base.View.Query<VisualElement>("Network");
		networkSentWireBytesLabel = base.View.Query<Label>("NetworkSentWireBytesLabel");
		networkSentPacketsLabel = base.View.Query<Label>("NetworkSentPacketsLabel");
		networkReceivedWireBytesLabel = base.View.Query<Label>("NetworkReceivedWireBytesLabel");
		networkReceivedPacketsLabel = base.View.Query<Label>("NetworkReceivedPacketsLabel");
		networkRoundTripTimeLabel = base.View.Query<Label>("NetworkRoundTripTimeLabel");
		networkStallLabel = base.View.Query<Label>("NetworkStallLabel");
		objectSynchronizationSectionView = base.View.Query<VisualElement>("ObjectSynchronization");
		objectSynchronizationTicksLabel = base.View.Query<Label>("ObjectSynchronizationTicksLabel");
		objectSynchronizationTickDeltaAverageLabel = base.View.Query<Label>("ObjectSynchronizationTickDeltaAverageLabel");
		objectSynchronizationTickDeltaP95Label = base.View.Query<Label>("ObjectSynchronizationTickDeltaP95Label");
		objectSynchronizationTickDeltaMaxLabel = base.View.Query<Label>("ObjectSynchronizationTickDeltaMaxLabel");
		objectSynchronizationLossLabel = base.View.Query<Label>("ObjectSynchronizationLossLabel");
		objectSynchronizationReorderedLabel = base.View.Query<Label>("ObjectSynchronizationReorderedLabel");
		objectSynchronizationTimelineLabel = base.View.Query<Label>("ObjectSynchronizationTimelineLabel");
		objectSynchronizationSpeedLabel = base.View.Query<Label>("ObjectSynchronizationSpeedLabel");
		objectSynchronizationSnapsLabel = base.View.Query<Label>("ObjectSynchronizationSnapsLabel");
		objectSynchronizationExtrapolationLabel = base.View.Query<Label>("ObjectSynchronizationExtrapolationLabel");
		SetBuild($"PUCK {ApplicationManager.VersionName} {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
	}

	private void SetSimpleApplication(string framesText, string frameTimeP95Text)
	{
		simpleFramesLabel.text = framesText;
		simpleFrameTimeP95Label.text = frameTimeP95Text;
	}

	private void SetSimpleRoundTripTime(string text)
	{
		simpleRoundTripTimeLabel.text = text;
	}

	private void SetSimpleLoss(string text)
	{
		simpleLossLabel.text = text;
	}

	private void SetApplicationVisible(bool value)
	{
		UIUtils.SetShown(applicationSectionView, value);
	}

	private void SetApplicationFrames(string text)
	{
		applicationFramesLabel.text = text;
	}

	private void SetApplicationFrameTime(string averageText, string p95Text, string maxText)
	{
		applicationFrameTimeAverageLabel.text = averageText;
		applicationFrameTimeP95Label.text = p95Text;
		applicationFrameTimeMaxLabel.text = maxText;
	}

	private void SetNetworkVisible(bool value)
	{
		UIUtils.SetShown(networkSectionView, value);
	}

	private void SetNetworkSent(string wireBytesText, string packetsText)
	{
		networkSentWireBytesLabel.text = wireBytesText;
		networkSentPacketsLabel.text = packetsText;
	}

	private void SetNetworkReceived(string wireBytesText, string packetsText)
	{
		networkReceivedWireBytesLabel.text = wireBytesText;
		networkReceivedPacketsLabel.text = packetsText;
	}

	private void SetNetworkRoundTripTime(string text)
	{
		networkRoundTripTimeLabel.text = text;
	}

	private void SetNetworkStall(string text)
	{
		networkStallLabel.text = text;
	}

	private void SetObjectSynchronizationVisible(bool value)
	{
		UIUtils.SetShown(objectSynchronizationSectionView, value);
	}

	private void RefreshSectionsVisible(bool isApplicationVisible, bool isNetworkVisible, bool isObjectSynchronizationVisible)
	{
		DebugMode debug = SettingsManager.Debug;
		bool flag = isApplicationVisible || isNetworkVisible || isObjectSynchronizationVisible;
		bool isShown = debug == DebugMode.Advanced && flag;
		UIUtils.SetShown(simpleView, debug == DebugMode.Simple);
		UIUtils.SetShown(networkingView, isShown);
		UIUtils.SetShown(simpleRoundTripTimeRow, isNetworkVisible);
		UIUtils.SetShown(simpleLossRow, isObjectSynchronizationVisible);
	}

	private void SetBuild(string text)
	{
		buildLabel.text = text;
	}

	private void SetHint(string text)
	{
		hintLabel.text = text;
		simpleHintLabel.text = text;
		networkingHintLabel.text = text;
	}

	private void SetObjectSynchronizationTicks(string text)
	{
		objectSynchronizationTicksLabel.text = text;
	}

	private void SetObjectSynchronizationTickDelta(string averageText, string p95Text, string maxText)
	{
		objectSynchronizationTickDeltaAverageLabel.text = averageText;
		objectSynchronizationTickDeltaP95Label.text = p95Text;
		objectSynchronizationTickDeltaMaxLabel.text = maxText;
	}

	private void SetObjectSynchronizationLoss(string text)
	{
		objectSynchronizationLossLabel.text = text;
	}

	private void SetObjectSynchronizationReordered(string text)
	{
		objectSynchronizationReorderedLabel.text = text;
	}

	private void SetObjectSynchronizationTimeline(string text)
	{
		objectSynchronizationTimelineLabel.text = text;
	}

	private void SetObjectSynchronizationSpeed(string text)
	{
		objectSynchronizationSpeedLabel.text = text;
	}

	private void SetObjectSynchronizationSnaps(string text)
	{
		objectSynchronizationSnapsLabel.text = text;
	}

	private void SetObjectSynchronizationExtrapolation(string text)
	{
		objectSynchronizationExtrapolationLabel.text = text;
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<DebugChanged>(OnDebugChanged);
		Subscribe<KeyBindsLoaded>(OnKeyBindsLoaded);
		Subscribe<KeyBindsSaved>(OnKeyBindsSaved);
		Subscribe<ClientObjectSynchronizationDiagnostics>(OnClientObjectSynchronizationDiagnostics);
		Subscribe<ApplicationDiagnosticsSampled>(OnApplicationDiagnosticsSampled);
		Subscribe<ServerNetworkDiagnostics>(OnServerNetworkDiagnostics);
		Subscribe<ClientNetworkDiagnostics>(OnClientNetworkDiagnostics);
		Subscribe<ClientStopped>(OnClientStopped);
	}

	private void OnKeyBindsLoaded(KeyBindsLoaded message)
	{
		MarkDirty();
	}

	private void OnKeyBindsSaved(KeyBindsSaved message)
	{
		MarkDirty();
	}

	private void RefreshHint()
	{
		string keyBindDisplayString = InputManager.GetKeyBindDisplayString(InputManager.Debug1Action);
		SetHint("[" + keyBindDisplayString + "]");
	}

	private void OnDebugChanged(DebugChanged message)
	{
		MarkDirty();
	}

	private void OnClientStopped(ClientStopped message)
	{
		MarkDirty();
	}

	private void OnApplicationDiagnosticsSampled(ApplicationDiagnosticsSampled message)
	{
		MarkDirty();
	}

	private void OnServerNetworkDiagnostics(ServerNetworkDiagnostics message)
	{
		MarkDirty();
	}

	private void OnClientNetworkDiagnostics(ClientNetworkDiagnostics message)
	{
		MarkDirty();
	}

	private void OnClientObjectSynchronizationDiagnostics(ClientObjectSynchronizationDiagnostics message)
	{
		MarkDirty();
	}

	private void RefreshApplicationDiagnostics(ApplicationDiagnostics applicationDiagnostics)
	{
		string text = $"{applicationDiagnostics.FramesPerSecond:0.0}/s";
		string milliseconds = GetMilliseconds(applicationDiagnostics.P95FrameTime);
		SetApplicationFrames(text);
		SetApplicationFrameTime(GetMilliseconds(applicationDiagnostics.AverageFrameTime), milliseconds, GetMilliseconds(applicationDiagnostics.MaxFrameTime));
		SetSimpleApplication(text, milliseconds);
	}

	private void RefreshNetworkDiagnostics(NetworkDiagnostics networkDiagnostics)
	{
		SetNetworkSent(GetKilobytesPerSecond(networkDiagnostics.SentKilobytesPerSecond), GetPacketsPerSecond(networkDiagnostics.SentPacketsPerSecond));
		SetNetworkReceived(GetKilobytesPerSecond(networkDiagnostics.ReceivedKilobytesPerSecond), GetPacketsPerSecond(networkDiagnostics.ReceivedPacketsPerSecond));
		string roundTripTimeText = GetRoundTripTimeText();
		SetNetworkRoundTripTime(roundTripTimeText);
		SetNetworkStall(GetMilliseconds(networkDiagnostics.MaxStallTime));
		SetSimpleRoundTripTime(roundTripTimeText);
	}

	private static string GetKilobytesPerSecond(float kilobytesPerSecond)
	{
		return string.Format("{0:0.0}{1}KiB/s", kilobytesPerSecond, "\u00a0");
	}

	private static string GetPacketsPerSecond(float packetsPerSecond)
	{
		return $"{packetsPerSecond:0}/s";
	}

	private void RefreshObjectSynchronizationDiagnostics(SynchronizedObjectClientDiagnosticsData diagnosticsData)
	{
		SetObjectSynchronizationTicks($"{GetTicksPerSecond(diagnosticsData):0.0}/s");
		SetObjectSynchronizationTickDelta(GetMilliseconds(diagnosticsData.AverageTickDeltaTime), GetMilliseconds(diagnosticsData.P95TickDeltaTime), GetMilliseconds(diagnosticsData.MaxTickDeltaTime));
		string lossText = GetLossText(diagnosticsData);
		SetObjectSynchronizationLoss(lossText);
		SetSimpleLoss(lossText);
		SetObjectSynchronizationReordered(GetReorderedText(diagnosticsData));
		SetObjectSynchronizationTimeline(GetTimelineText(diagnosticsData));
		SetObjectSynchronizationSpeed($"{diagnosticsData.AverageTimelineTimescale:0.000}");
		SetObjectSynchronizationSnaps(GetSnapsText(diagnosticsData));
		SetObjectSynchronizationExtrapolation($"{diagnosticsData.ExtrapolationPercentage:0.0}%");
	}

	private static string GetLossText(SynchronizedObjectClientDiagnosticsData diagnosticsData)
	{
		return GetThresholdText($"{diagnosticsData.TickLossPercentage:0.00}%", diagnosticsData.TickLossPercentage, 0.01, 0.02);
	}

	private static string GetReorderedText(SynchronizedObjectClientDiagnosticsData diagnosticsData)
	{
		return GetThresholdText($"{diagnosticsData.OutOfOrderTickCount}", diagnosticsData.OutOfOrderTickCount, 1.0, 2.0);
	}

	private string GetRoundTripTimeText()
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		if (!localPlayer)
		{
			return string.Empty;
		}
		return UIUtils.FormatPing((long)localPlayer.Ping);
	}

	private static string GetSnapsText(SynchronizedObjectClientDiagnosticsData diagnosticsData)
	{
		return GetThresholdText($"{diagnosticsData.SnapCount}", diagnosticsData.SnapCount, 1.0, 2.0);
	}

	private static string GetTimelineMilliseconds(SynchronizedObjectClientDiagnosticsData diagnosticsData, double timelinePosition)
	{
		return GetMilliseconds(timelinePosition * (double)diagnosticsData.TickInterval);
	}

	private static string GetTimelineText(SynchronizedObjectClientDiagnosticsData diagnosticsData)
	{
		double value = Math.Abs(diagnosticsData.AverageTimelinePosition - diagnosticsData.TargetTimelinePosition);
		string thresholdText = GetThresholdText($"{diagnosticsData.AverageTimelinePosition:0.00} ({GetTimelineMilliseconds(diagnosticsData, diagnosticsData.AverageTimelinePosition)})", value, 0.5, 1.0);
		string text = StringUtils.WrapInColor($"/ {diagnosticsData.TargetTimelinePosition:0.00} ({GetTimelineMilliseconds(diagnosticsData, diagnosticsData.TargetTimelinePosition)})", "#b8b8b8");
		return thresholdText + " " + text;
	}

	private static string GetThresholdText(string text, double value, double warningThreshold, double errorThreshold)
	{
		if (value >= errorThreshold)
		{
			return StringUtils.WrapInColor(text, "#e74c3c");
		}
		if (value >= warningThreshold)
		{
			return StringUtils.WrapInColor(text, "#ffe97f");
		}
		return text;
	}

	private static float GetTicksPerSecond(SynchronizedObjectClientDiagnosticsData diagnosticsData)
	{
		if (diagnosticsData.WindowTime <= 0f)
		{
			return 0f;
		}
		return (float)diagnosticsData.TickCount / diagnosticsData.WindowTime;
	}

	private static string GetMilliseconds(double seconds)
	{
		return string.Format("{0:0.0}{1}ms", seconds * 1000.0, "\u00a0");
	}

	protected override void Render()
	{
		RefreshHint();
		ApplicationDiagnostics? latestApplicationDiagnostics = ApplicationManager.LatestApplicationDiagnostics;
		NetworkDiagnostics? latestNetworkDiagnostics = NetworkStatistics.LatestNetworkDiagnostics;
		SynchronizedObjectClientDiagnosticsData? latestDiagnosticsData = SynchronizedObjectClientReceiver.LatestDiagnosticsData;
		SetApplicationVisible(latestApplicationDiagnostics.HasValue);
		SetNetworkVisible(latestNetworkDiagnostics.HasValue);
		SetObjectSynchronizationVisible(latestDiagnosticsData.HasValue);
		RefreshSectionsVisible(latestApplicationDiagnostics.HasValue, latestNetworkDiagnostics.HasValue, latestDiagnosticsData.HasValue);
		if (latestApplicationDiagnostics.HasValue)
		{
			RefreshApplicationDiagnostics(latestApplicationDiagnostics.Value);
		}
		if (latestNetworkDiagnostics.HasValue)
		{
			RefreshNetworkDiagnostics(latestNetworkDiagnostics.Value);
		}
		if (latestDiagnosticsData.HasValue)
		{
			RefreshObjectSynchronizationDiagnostics(latestDiagnosticsData.Value);
		}
	}
}
