public readonly record struct TutorialProgressChanged(TutorialProgress OldProgress, TutorialProgress NewProgress) : IClientEvent;
