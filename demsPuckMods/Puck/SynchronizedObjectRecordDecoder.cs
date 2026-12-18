using System;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;

public class SynchronizedObjectRecordDecoder
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SynchronizedObjectRecordDecoder");

	private const int HistoryMaximumAge = 256;

	private const int HistoryPurgeInterval = 256;

	private readonly SynchronizedObjectRecordHistory history = new SynchronizedObjectRecordHistory();

	private readonly SynchronizedObjectSequenceWindow received = new SynchronizedObjectSequenceWindow();

	private int decodesSincePurge;

	private bool hasUnacknowledgedReceipts;

	public bool TryDecodeWithReferences(SynchronizedObjectRecords payload, ushort sequence, out SynchronizedObjectData[] records)
	{
		if (!TryRead(payload, sequence, history, out records))
		{
			return false;
		}
		for (int i = 0; i < records.Length; i++)
		{
			history.Add(sequence, in records[i]);
		}
		received.Add(sequence);
		hasUnacknowledgedReceipts = true;
		if (++decodesSincePurge >= 256)
		{
			decodesSincePurge = 0;
			history.RemoveOlderThan(received.Latest, 256);
		}
		return true;
	}

	public bool TryDecodeWithoutReferences(SynchronizedObjectRecords payload, out SynchronizedObjectData[] records)
	{
		return TryRead(payload, 0, null, out records);
	}

	public bool TryTakeAcknowledgement(out ushort latestSequence, out uint previousMask)
	{
		latestSequence = 0;
		previousMask = 0u;
		if (!hasUnacknowledgedReceipts)
		{
			return false;
		}
		hasUnacknowledgedReceipts = false;
		latestSequence = received.Latest;
		previousMask = received.PreviousMask;
		return true;
	}

	public void Clear()
	{
		history.Clear();
		received.Clear();
		hasUnacknowledgedReceipts = false;
	}

	private static bool TryRead(SynchronizedObjectRecords payload, ushort sequence, SynchronizedObjectRecordHistory history, out SynchronizedObjectData[] records)
	{
		records = null;
		using FastBufferReader reader = new FastBufferReader(payload.Bytes, Allocator.Temp, payload.Length);
		try
		{
			ByteUnpacker.ReadValueBitPacked(reader, out uint value);
			records = new SynchronizedObjectData[value];
			BitReader reader2 = reader.EnterBitwiseContext();
			try
			{
				SynchronizedObjectRecordCursor cursor = default(SynchronizedObjectRecordCursor);
				for (int i = 0; i < value; i++)
				{
					records[i] = SynchronizedObjectRecordCodec.Read(ref reader2, ref cursor, sequence, history);
				}
			}
			finally
			{
				reader2.Dispose();
			}
		}
		catch (Exception ex)
		{
			Logger.Warning("Failed to decode synchronization records, skipping the tick: " + ex.Message);
			records = null;
			return false;
		}
		return true;
	}
}
