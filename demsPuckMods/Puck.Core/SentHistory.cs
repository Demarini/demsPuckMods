public class SentHistory<T>
{
	private const int DefaultLength = 64;

	private readonly T[] values;

	private readonly uint[] sequences;

	private readonly bool[] isValid;

	private uint nextSequence;

	public SentHistory(int length = 64)
	{
		values = new T[length];
		sequences = new uint[length];
		isValid = new bool[length];
	}

	public ref T Add(out uint sequence)
	{
		sequence = nextSequence++;
		int slot = GetSlot(sequence);
		sequences[slot] = sequence;
		isValid[slot] = true;
		return ref values[slot];
	}

	public bool TryTakeAcknowledged(ushort wireSequence, out uint sequence, out T value)
	{
		sequence = 0u;
		value = default(T);
		if (nextSequence == 0)
		{
			return false;
		}
		sequence = NetworkUtils.ExpandSequence(wireSequence, nextSequence - 1);
		int slot = GetSlot(sequence);
		if (!isValid[slot] || sequences[slot] != sequence)
		{
			return false;
		}
		isValid[slot] = false;
		value = values[slot];
		return true;
	}

	private int GetSlot(uint sequence)
	{
		return (int)(sequence % (uint)values.Length);
	}
}
