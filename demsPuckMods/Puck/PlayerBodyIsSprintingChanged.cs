public readonly record struct PlayerBodyIsSprintingChanged(PlayerBody PlayerBody, bool OldIsSprinting, bool NewIsSprinting) : IEveryoneEvent;
