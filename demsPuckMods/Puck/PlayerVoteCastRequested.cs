public readonly record struct PlayerVoteCastRequested(Player Player, int VoteId, bool InFavour) : IServerEvent;
