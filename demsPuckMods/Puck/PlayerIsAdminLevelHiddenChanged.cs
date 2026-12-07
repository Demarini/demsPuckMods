public readonly record struct PlayerIsAdminLevelHiddenChanged(Player Player, bool OldIsAdminLevelHidden, bool NewIsAdminLevelHidden) : IEveryoneEvent;
