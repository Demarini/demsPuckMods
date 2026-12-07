public readonly record struct MusicPlaybackState
{
	public Song Song { get; init; }

	public bool IsServerDriven { get; init; }

	public bool HasSongs { get; init; }

	public bool IsPlaying { get; init; }
}
