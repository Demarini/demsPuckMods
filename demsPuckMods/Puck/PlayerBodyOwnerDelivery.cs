public class PlayerBodyOwnerDelivery
{
	private readonly record struct CompressedOwnerState(byte Stamina, byte Speed);

	private const float MinimumStamina = 0f;

	private const float MaximumStamina = 1f;

	private const float MinimumSpeed = 0f;

	private const float MaximumSpeed = 16f;

	private AcknowledgedValue<CompressedOwnerState> delivery;

	private uint nextSequence;

	private bool hasApplied;

	private ushort appliedSequence;

	public void Clear()
	{
		delivery = default(AcknowledgedValue<CompressedOwnerState>);
		hasApplied = false;
	}

	public bool Server_TryTakePending(float stamina, float speed, out byte compressedStamina, out byte compressedSpeed, out ushort sequence)
	{
		CompressedOwnerState current = new CompressedOwnerState(NetworkUtils.CompressFloatToUnsignedByte(stamina, 0f, 1f), NetworkUtils.CompressFloatToUnsignedByte(speed, 0f, 16f));
		compressedStamina = current.Stamina;
		compressedSpeed = current.Speed;
		sequence = 0;
		if (!delivery.IsPending(in current))
		{
			return false;
		}
		uint num = nextSequence++;
		delivery.MarkSent(in current, num);
		sequence = (ushort)num;
		return true;
	}

	public void Server_Acknowledge(ushort sequence)
	{
		if (nextSequence != 0)
		{
			delivery.Acknowledge(NetworkUtils.ExpandSequence(sequence, nextSequence - 1));
		}
	}

	public bool Client_TryAccept(ushort sequence)
	{
		if (hasApplied && !NetworkUtils.IsNewerSequence(sequence, appliedSequence))
		{
			return false;
		}
		hasApplied = true;
		appliedSequence = sequence;
		return true;
	}

	public static float DecompressStamina(byte compressedStamina)
	{
		return NetworkUtils.DecompressUnsignedByteToFloat(compressedStamina, 0f, 1f);
	}

	public static float DecompressSpeed(byte compressedSpeed)
	{
		return NetworkUtils.DecompressUnsignedByteToFloat(compressedSpeed, 0f, 16f);
	}
}
