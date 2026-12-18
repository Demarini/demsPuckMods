using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public struct SynchronizedAudioLevelChanges : INetworkSerializable
{
	private const int LevelKindBitCount = 2;

	private const int VolumeKindShift = 2;

	private const int NetworkBehaviourIdShift = 4;

	private const uint LevelKindMask = 3u;

	private const uint LevelKindAbsent = 0u;

	private const uint LevelKindInstant = 1u;

	private const uint LevelKindFade = 2u;

	private const int ChangeHeaderMaximumBytes = 6;

	private const int InstantLevelBytes = 2;

	private const int FadeLevelMaximumBytes = 16;

	[AutoStaticsCleanup]
	private static readonly List<SynchronizedAudioLevelChange> receivedChanges = new List<SynchronizedAudioLevelChange>();

	public List<SynchronizedAudioLevelChange> Changes;

	public ushort Sequence;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		receivedChanges.Clear();
	}, "SynchronizedAudioLevelChanges");

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			Read(serializer, serializer.GetFastBufferReader());
		}
		else
		{
			Write(serializer, serializer.GetFastBufferWriter());
		}
	}

	public static int GetMaximumByteCount(in SynchronizedAudioLevelChange change)
	{
		int num = 6;
		if (change.HasVolume)
		{
			num += (change.Volume.IsInstant ? 2 : 16);
		}
		if (change.HasPitch)
		{
			num += (change.Pitch.IsInstant ? 2 : 16);
		}
		return num;
	}

	private void Read<T>(BufferSerializer<T> serializer, FastBufferReader reader) where T : IReaderWriter
	{
		receivedChanges.Clear();
		Changes = receivedChanges;
		reader.ReadValueSafe(out Sequence, default(FastBufferWriter.ForPrimitives));
		ByteUnpacker.ReadValueBitPacked(reader, out uint value);
		long num = 0L;
		for (uint num2 = 0u; num2 < value; num2++)
		{
			SynchronizedAudioLevelChange item = default(SynchronizedAudioLevelChange);
			ByteUnpacker.ReadValueBitPacked(reader, out long value2);
			ByteUnpacker.ReadValueBitPacked(reader, out uint value3);
			num = (long)(item.NetworkObjectId = (ulong)(num + value2));
			item.NetworkBehaviourId = (ushort)(value3 >> 4);
			uint num3 = (value3 >> 2) & 3;
			uint num4 = value3 & 3;
			if (num3 != 0)
			{
				item.ChangeMask |= 1;
				item.Volume = ReadLevel(serializer, reader, num3);
			}
			if (num4 != 0)
			{
				item.ChangeMask |= 2;
				item.Pitch = ReadLevel(serializer, reader, num4);
			}
			Changes.Add(item);
		}
	}

	private void Write<T>(BufferSerializer<T> serializer, FastBufferWriter writer) where T : IReaderWriter
	{
		int num = Changes?.Count ?? 0;
		writer.WriteValueSafe(in Sequence, default(FastBufferWriter.ForPrimitives));
		BytePacker.WriteValueBitPacked(writer, (uint)num);
		long num2 = 0L;
		for (int i = 0; i < num; i++)
		{
			SynchronizedAudioLevelChange synchronizedAudioLevelChange = Changes[i];
			uint num3 = (synchronizedAudioLevelChange.HasVolume ? GetLevelKind(synchronizedAudioLevelChange.Volume) : 0u);
			uint num4 = (synchronizedAudioLevelChange.HasPitch ? GetLevelKind(synchronizedAudioLevelChange.Pitch) : 0u);
			uint value = (uint)(synchronizedAudioLevelChange.NetworkBehaviourId << 4) | (num3 << 2) | num4;
			BytePacker.WriteValueBitPacked(writer, (long)synchronizedAudioLevelChange.NetworkObjectId - num2);
			BytePacker.WriteValueBitPacked(writer, value);
			num2 = (long)synchronizedAudioLevelChange.NetworkObjectId;
			if (num3 != 0)
			{
				WriteLevel(serializer, writer, synchronizedAudioLevelChange.Volume, num3);
			}
			if (num4 != 0)
			{
				WriteLevel(serializer, writer, synchronizedAudioLevelChange.Pitch, num4);
			}
		}
	}

	private static uint GetLevelKind(AudioLevel level)
	{
		if (!level.IsInstant)
		{
			return 2u;
		}
		return 1u;
	}

	private static AudioLevel ReadLevel<T>(BufferSerializer<T> serializer, FastBufferReader reader, uint kind) where T : IReaderWriter
	{
		if (kind == 1)
		{
			reader.ReadValueSafe(out short value, default(FastBufferWriter.ForPrimitives));
			return AudioLevel.FromCompressedValue(value);
		}
		AudioLevel value2 = default(AudioLevel);
		serializer.SerializeValue(ref value2, default(FastBufferWriter.ForNetworkSerializable));
		return value2;
	}

	private static void WriteLevel<T>(BufferSerializer<T> serializer, FastBufferWriter writer, AudioLevel level, uint kind) where T : IReaderWriter
	{
		if (kind == 1)
		{
			writer.WriteValueSafe<short>(level.CompressedValue, default(FastBufferWriter.ForPrimitives));
		}
		else
		{
			serializer.SerializeValue(ref level, default(FastBufferWriter.ForNetworkSerializable));
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		receivedChanges.Clear();
	}
}
