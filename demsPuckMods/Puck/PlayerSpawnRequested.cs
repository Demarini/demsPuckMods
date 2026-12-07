using System;

public readonly record struct PlayerSpawnRequested(ulong ClientId, PlayerGameState GameState, PlayerCustomizationState CustomizationState, PlayerHandedness Handedness, string SteamId, string Username, int Number, int SupporterLevel, int AdminLevel, int Mmr, bool IsSupporterLevelHidden = false, bool IsAdminLevelHidden = false, bool IsMuted = false, bool IsServerAdmin = false, bool IsReplay = false, bool IsBot = false, Action<Player> Spawned = null) : IServerEvent;
