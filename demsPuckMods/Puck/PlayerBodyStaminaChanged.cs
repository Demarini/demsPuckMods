public readonly record struct PlayerBodyStaminaChanged(PlayerBody PlayerBody, float OldStamina, float NewStamina) : IEveryoneEvent;
