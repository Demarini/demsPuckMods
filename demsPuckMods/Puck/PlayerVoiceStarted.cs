using UnityEngine;

public readonly record struct PlayerVoiceStarted(Player Player, AudioClip AudioClip) : IEveryoneEvent;
