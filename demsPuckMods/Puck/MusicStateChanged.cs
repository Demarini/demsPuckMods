public readonly record struct MusicStateChanged(MusicState OldMusicState, MusicState NewMusicState) : IEveryoneEvent;
