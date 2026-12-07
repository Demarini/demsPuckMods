public readonly record struct UINavigation()
{
	public UIScreen Screen { get; init; } = UIScreen.None;

	public UIScreen SettingsBackTarget { get; init; } = UIScreen.None;

	public bool IsFriendsOpen { get; init; } = false;

	public bool IsScoreboardOpen { get; init; } = false;

	public AppearanceCategory AppearanceCategory { get; init; } = AppearanceCategory.Head;

	public AppearanceSubcategory AppearanceSubcategory { get; init; } = AppearanceSubcategory.Flags;
}
