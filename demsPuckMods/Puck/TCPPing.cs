public readonly record struct TCPPing<TReply>(TReply Reply, int RoundTripMs);
