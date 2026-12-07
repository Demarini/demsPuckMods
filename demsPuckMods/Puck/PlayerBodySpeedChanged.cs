public readonly record struct PlayerBodySpeedChanged(PlayerBody PlayerBody, float OldSpeed, float NewSpeed) : IEveryoneEvent;
