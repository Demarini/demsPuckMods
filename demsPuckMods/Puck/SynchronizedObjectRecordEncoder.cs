using System;
using Unity.Collections;
using Unity.Netcode;

public class SynchronizedObjectRecordEncoder : IDisposable
{
	private const int InitialCapacity = 1024;

	private const int MaximumCapacity = 65536;

	private FastBufferWriter writer;

	private byte[] bytes = new byte[1024];

	public SynchronizedObjectRecords EncodeWithReferences(SynchronizedObjectData[] records, uint sendTickCount, SynchronizedObjectRecordHistory sentHistory, SynchronizedObjectSequenceWindow acknowledged)
	{
		SynchronizedObjectRecords result = Encode(records, sendTickCount, sentHistory, acknowledged);
		for (int i = 0; i < records.Length; i++)
		{
			sentHistory.Add(sendTickCount, in records[i]);
		}
		return result;
	}

	public SynchronizedObjectRecords EncodeWithoutReferences(SynchronizedObjectData[] records)
	{
		return Encode(records, 0u, null, null);
	}

	public void Dispose()
	{
		if (writer.IsInitialized)
		{
			writer.Dispose();
		}
	}

	private SynchronizedObjectRecords Encode(SynchronizedObjectData[] records, uint sendTickCount, SynchronizedObjectRecordHistory sentHistory, SynchronizedObjectSequenceWindow acknowledged)
	{
		if (!writer.IsInitialized)
		{
			writer = new FastBufferWriter(1024, Allocator.Persistent, 65536);
		}
		writer.Seek(0);
		writer.Truncate();
		BytePacker.WriteValueBitPacked(writer, (uint)records.Length);
		BitWriter bitWriter = writer.EnterBitwiseContext();
		try
		{
			SynchronizedObjectRecordCursor cursor = default(SynchronizedObjectRecordCursor);
			for (int i = 0; i < records.Length; i++)
			{
				int age = 0;
				SynchronizedObjectData record = default(SynchronizedObjectData);
				sentHistory?.TryGetNewestAcknowledged(records[i].NetworkObjectId, sendTickCount, acknowledged, out age, out record);
				SynchronizedObjectRecordCodec.Write(ref bitWriter, in records[i], age, in record, ref cursor);
			}
		}
		finally
		{
			bitWriter.Dispose();
		}
		int length = writer.Length;
		if (bytes.Length < length)
		{
			bytes = new byte[Math.Max(length, bytes.Length * 2)];
		}
		using (FastBufferReader fastBufferReader = new FastBufferReader(writer, Allocator.None, length))
		{
			fastBufferReader.ReadBytesSafe(ref bytes, length);
		}
		return new SynchronizedObjectRecords
		{
			Bytes = bytes,
			Length = length
		};
	}
}
