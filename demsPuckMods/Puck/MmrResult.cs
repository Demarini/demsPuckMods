public readonly record struct MmrResult(int OldMmr, int NewMmr)
{
	public int Change => NewMmr - OldMmr;
}
