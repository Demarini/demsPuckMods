public readonly record struct PlayerBodyIsStoppingChanged(PlayerBody PlayerBody, bool OldIsStopping, bool NewIsStopping) : IEveryoneEvent;
