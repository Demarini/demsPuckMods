public class SynchronizedObjectSendState
{
	public SynchronizedObjectLodSelection LodSelection = SynchronizedObjectLodSelection.Default;

	public SynchronizedObjectDecodedData LastSentData;

	public bool HasLastSentData;

	public bool IsAwake;

	public uint LastFullSendTick;
}
