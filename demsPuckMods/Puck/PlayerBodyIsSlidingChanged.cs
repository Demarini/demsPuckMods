public readonly record struct PlayerBodyIsSlidingChanged(PlayerBody PlayerBody, bool OldIsSliding, bool NewIsSliding) : IEveryoneEvent;
