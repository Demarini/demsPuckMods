public readonly record struct UIState
{
	public bool IsMouseRequired { get; init; }

	public bool IsGameInputBlocked { get; init; }

	public bool IsClickClaimed { get; init; }

	public bool IsGameMouseInputBlocked
	{
		get
		{
			if (!IsMouseRequired)
			{
				return IsGameInputBlocked;
			}
			return true;
		}
	}
}
