public struct SynchronizedAudioLevelChange
{
	public const byte CHANGE_MASK_VOLUME = 1;

	public const byte CHANGE_MASK_PITCH = 2;

	public const byte CHANGE_MASK_ALL = 3;

	public ulong NetworkObjectId;

	public ushort NetworkBehaviourId;

	public byte ChangeMask;

	public AudioLevel Volume;

	public AudioLevel Pitch;

	public bool HasVolume => (ChangeMask & 1) != 0;

	public bool HasPitch => (ChangeMask & 2) != 0;
}
