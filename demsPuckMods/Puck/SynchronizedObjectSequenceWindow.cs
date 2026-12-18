public class SynchronizedObjectSequenceWindow
{
	private const int MaskLength = 64;

	private const int PreviousMaskLength = 32;

	private ulong mask;

	public ushort Latest { get; private set; }

	public bool HasLatest { get; private set; }

	public uint PreviousMask => (uint)(mask >> 1);

	public void Add(ushort sequence)
	{
		if (!HasLatest)
		{
			Latest = sequence;
			mask = 1uL;
			HasLatest = true;
			return;
		}
		int num = (short)(Latest - sequence);
		if (num < 0)
		{
			int num2 = -num;
			mask = ((num2 >= 64) ? 0 : (mask << num2));
			mask |= 1uL;
			Latest = sequence;
		}
		else if (num < 64)
		{
			mask |= (ulong)(1L << num);
		}
	}

	public void Add(ushort latest, uint previousMask)
	{
		Add(latest);
		for (int i = 1; i <= 32; i++)
		{
			if ((previousMask & (uint)(1 << i - 1)) != 0)
			{
				Add((ushort)(latest - i));
			}
		}
	}

	public bool Contains(ushort sequence)
	{
		if (!HasLatest)
		{
			return false;
		}
		int num = (short)(Latest - sequence);
		if (num >= 0 && num < 64)
		{
			return (mask & (ulong)(1L << num)) != 0;
		}
		return false;
	}

	public void Clear()
	{
		HasLatest = false;
		mask = 0uL;
		Latest = 0;
	}
}
