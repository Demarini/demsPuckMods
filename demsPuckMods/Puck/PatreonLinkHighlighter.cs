using System;
using Unity.Scripting.LifecycleManagement;

public static class PatreonLinkHighlighter
{
	private const string Source = "patreonLink";

	private static readonly UIHighlight[] Highlights = new UIHighlight[2]
	{
		UIHighlight.SettingsGameTab,
		UIHighlight.SettingsPatreonLink
	};

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	public static void Initialize()
	{
		eventListener.Subscribe<PatreonLinkShowRequested>(OnPatreonLinkShowRequested);
		eventListener.Subscribe<UINavigationChanged>(OnUINavigationChanged);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static void OnPatreonLinkShowRequested(PatreonLinkShowRequested message)
	{
		EventManager.Trigger(new UIHighlightsChangeRequested("patreonLink", Highlights));
	}

	private static void OnUINavigationChanged(UINavigationChanged message)
	{
		if (message.OldUINavigation.Screen == UIScreen.Settings && message.NewUINavigation.Screen != UIScreen.Settings)
		{
			EventManager.Trigger(new UIHighlightsChangeRequested("patreonLink", Array.Empty<UIHighlight>()));
		}
	}
}
