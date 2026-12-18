using System;
using Unity.Netcode;

public static class SynchronizedObjectRecordCodec
{
	private readonly struct BitTiers(int narrowBits, int mediumBits, int fullBits)
	{
		public readonly int NarrowBits = narrowBits;

		public readonly int MediumBits = mediumBits;

		public readonly int FullBits = fullBits;
	}

	private readonly struct ComponentEncoding(ushort mask, BitTiers tiers, BitTiers deltaTiers)
	{
		public readonly ushort Mask = mask;

		public readonly BitTiers Tiers = tiers;

		public readonly BitTiers DeltaTiers = deltaTiers;
	}

	public const int MAX_REFERENCE_AGE = 31;

	private const int ReferenceAgeBits = 5;

	private const int MotionMaskBits = 10;

	private const int ShortBits = 16;

	private const int DeltaFullBits = 17;

	private const int CompressedRotationBits = 32;

	private const int TickRateDivisorBits = 8;

	private const int RotationIndexBits = 2;

	private const ushort MotionMask = 1023;

	private const int RotationComponentCount = 4;

	private const long MaxRotationUnit = 65535L;

	private const long MaxRotationUnitSquared = 4294836225L;

	private const long PositionXPredictionDivisor = 50L;

	private const long PositionYZPredictionDivisor = 100L;

	private static readonly BitTiers IdGapTiers = new BitTiers(3, 8, 17);

	private static readonly BitTiers HorizontalPositionTiers = new BitTiers(16, 16, 16);

	private static readonly BitTiers HeightTiers = new BitTiers(6, 10, 16);

	private static readonly BitTiers HorizontalVelocityTiers = new BitTiers(12, 13, 16);

	private static readonly BitTiers VerticalVelocityTiers = new BitTiers(7, 10, 16);

	private static readonly BitTiers TiltAngularVelocityTiers = new BitTiers(8, 11, 16);

	private static readonly BitTiers TurnAngularVelocityTiers = new BitTiers(10, 13, 16);

	private static readonly BitTiers RotationResidualTiers = new BitTiers(4, 10, 19);

	private static readonly BitTiers PositionDeltaTiers = new BitTiers(4, 10, 17);

	private static readonly BitTiers VelocityDeltaTiers = new BitTiers(9, 11, 17);

	private static readonly BitTiers RotationDeltaTiers = new BitTiers(3, 12, 17);

	private static readonly ComponentEncoding PositionX = new ComponentEncoding(1, HorizontalPositionTiers, PositionDeltaTiers);

	private static readonly ComponentEncoding PositionY = new ComponentEncoding(2, HeightTiers, PositionDeltaTiers);

	private static readonly ComponentEncoding PositionZ = new ComponentEncoding(4, HorizontalPositionTiers, PositionDeltaTiers);

	private static readonly ComponentEncoding LinearVelocityX = new ComponentEncoding(16, HorizontalVelocityTiers, VelocityDeltaTiers);

	private static readonly ComponentEncoding LinearVelocityY = new ComponentEncoding(32, VerticalVelocityTiers, VelocityDeltaTiers);

	private static readonly ComponentEncoding LinearVelocityZ = new ComponentEncoding(64, HorizontalVelocityTiers, VelocityDeltaTiers);

	private static readonly ComponentEncoding AngularVelocityX = new ComponentEncoding(128, TiltAngularVelocityTiers, VelocityDeltaTiers);

	private static readonly ComponentEncoding AngularVelocityY = new ComponentEncoding(256, TurnAngularVelocityTiers, VelocityDeltaTiers);

	private static readonly ComponentEncoding AngularVelocityZ = new ComponentEncoding(512, TiltAngularVelocityTiers, VelocityDeltaTiers);

	public static void Write(ref BitWriter writer, in SynchronizedObjectData record, int referenceAge, in SynchronizedObjectData reference, ref SynchronizedObjectRecordCursor cursor)
	{
		bool flag = referenceAge > 0;
		ushort changeMask = record.ChangeMask;
		WriteId(ref writer, record.NetworkObjectId, ref cursor);
		WriteReferenceAge(ref writer, referenceAge, ref cursor);
		WriteChangeMask(ref writer, changeMask, flag, reference.ChangeMask);
		ushort deltaMask = (ushort)(flag ? GetDeltaMask(changeMask, reference.ChangeMask) : 0);
		WriteComponent(ref writer, in LinearVelocityX, changeMask, deltaMask, record.Vx, reference.Vx);
		WriteComponent(ref writer, in LinearVelocityY, changeMask, deltaMask, record.Vy, reference.Vy);
		WriteComponent(ref writer, in LinearVelocityZ, changeMask, deltaMask, record.Vz, reference.Vz);
		SynchronizedObjectData synchronizedObjectData = PredictPositions(in record, in reference, referenceAge);
		WriteComponent(ref writer, in PositionX, changeMask, deltaMask, record.X, synchronizedObjectData.X);
		WriteComponent(ref writer, in PositionY, changeMask, deltaMask, record.Y, synchronizedObjectData.Y);
		WriteComponent(ref writer, in PositionZ, changeMask, deltaMask, record.Z, synchronizedObjectData.Z);
		WriteRotation(ref writer, in record, in reference, deltaMask);
		WriteComponent(ref writer, in AngularVelocityX, changeMask, deltaMask, record.Ax, reference.Ax);
		WriteComponent(ref writer, in AngularVelocityY, changeMask, deltaMask, record.Ay, reference.Ay);
		WriteComponent(ref writer, in AngularVelocityZ, changeMask, deltaMask, record.Az, reference.Az);
		if ((changeMask & 0x800) != 0)
		{
			WriteBits(ref writer, record.TickRateDivisor, 8);
		}
	}

	public static SynchronizedObjectData Read(ref BitReader reader, ref SynchronizedObjectRecordCursor cursor, ushort sequence, SynchronizedObjectRecordHistory history)
	{
		SynchronizedObjectData record = new SynchronizedObjectData
		{
			NetworkObjectId = ReadId(ref reader, ref cursor)
		};
		int num = ReadReferenceAge(ref reader, ref cursor);
		bool flag = num > 0;
		SynchronizedObjectData reference = (flag ? GetReference(history, record.NetworkObjectId, sequence, num) : default(SynchronizedObjectData));
		record.ChangeMask = ReadChangeMask(ref reader, flag, reference.ChangeMask);
		ushort changeMask = record.ChangeMask;
		ushort deltaMask = (ushort)(flag ? GetDeltaMask(changeMask, reference.ChangeMask) : 0);
		record.Vx = ReadComponent(ref reader, in LinearVelocityX, changeMask, deltaMask, reference.Vx);
		record.Vy = ReadComponent(ref reader, in LinearVelocityY, changeMask, deltaMask, reference.Vy);
		record.Vz = ReadComponent(ref reader, in LinearVelocityZ, changeMask, deltaMask, reference.Vz);
		SynchronizedObjectData synchronizedObjectData = PredictPositions(in record, in reference, num);
		record.X = ReadComponent(ref reader, in PositionX, changeMask, deltaMask, synchronizedObjectData.X);
		record.Y = ReadComponent(ref reader, in PositionY, changeMask, deltaMask, synchronizedObjectData.Y);
		record.Z = ReadComponent(ref reader, in PositionZ, changeMask, deltaMask, synchronizedObjectData.Z);
		ReadRotation(ref reader, ref record, in reference, deltaMask);
		record.Ax = ReadComponent(ref reader, in AngularVelocityX, changeMask, deltaMask, reference.Ax);
		record.Ay = ReadComponent(ref reader, in AngularVelocityY, changeMask, deltaMask, reference.Ay);
		record.Az = ReadComponent(ref reader, in AngularVelocityZ, changeMask, deltaMask, reference.Az);
		if ((changeMask & 0x800) != 0)
		{
			record.TickRateDivisor = (byte)ReadBits(ref reader, 8);
		}
		return record;
	}

	private static void WriteId(ref BitWriter writer, ushort networkObjectId, ref SynchronizedObjectRecordCursor cursor)
	{
		WriteTiered(ref writer, networkObjectId - cursor.PreviousId, in IdGapTiers);
		cursor.PreviousId = networkObjectId;
	}

	private static ushort ReadId(ref BitReader reader, ref SynchronizedObjectRecordCursor cursor)
	{
		return (ushort)(cursor.PreviousId += (int)ReadTiered(ref reader, in IdGapTiers));
	}

	private static void WriteReferenceAge(ref BitWriter writer, int referenceAge, ref SynchronizedObjectRecordCursor cursor)
	{
		bool flag = referenceAge == cursor.PreviousReferenceAge;
		WriteBool(ref writer, flag);
		if (!flag)
		{
			WriteBits(ref writer, (ulong)referenceAge, 5);
		}
		cursor.PreviousReferenceAge = referenceAge;
	}

	private static int ReadReferenceAge(ref BitReader reader, ref SynchronizedObjectRecordCursor cursor)
	{
		return cursor.PreviousReferenceAge = (ReadBool(ref reader) ? cursor.PreviousReferenceAge : ((int)ReadBits(ref reader, 5)));
	}

	private static SynchronizedObjectData GetReference(SynchronizedObjectRecordHistory history, ushort networkObjectId, ushort sequence, int referenceAge)
	{
		if (history == null)
		{
			throw new InvalidOperationException($"Object {networkObjectId} references a tick in a message that cannot carry references");
		}
		if (!history.TryGet(networkObjectId, (ushort)(sequence - referenceAge), out var record))
		{
			throw new InvalidOperationException($"Missing reference {referenceAge} ticks before {sequence} for object {networkObjectId}");
		}
		return record;
	}

	private static void WriteChangeMask(ref BitWriter writer, ushort mask, bool hasReference, ushort referenceMask)
	{
		ushort num = (ushort)(mask & 0x3FF);
		bool flag = hasReference && num == (referenceMask & 0x3FF);
		if (hasReference)
		{
			WriteBool(ref writer, flag);
		}
		if (!flag)
		{
			bool flag2 = num == 1023;
			WriteBool(ref writer, flag2);
			if (!flag2)
			{
				WriteBits(ref writer, num, 10);
			}
		}
		WriteBool(ref writer, (mask & 0x400) != 0);
		WriteBool(ref writer, (mask & 0x800) != 0);
		WriteBool(ref writer, (mask & 0x1000) != 0);
	}

	private static ushort ReadChangeMask(ref BitReader reader, bool hasReference, ushort referenceMask)
	{
		ushort num = (ushort)((!hasReference || !ReadBool(ref reader)) ? (ReadBool(ref reader) ? 1023 : ((ushort)ReadBits(ref reader, 10))) : ((ushort)(referenceMask & 0x3FF)));
		if (ReadBool(ref reader))
		{
			num |= 0x400;
		}
		if (ReadBool(ref reader))
		{
			num |= 0x800;
		}
		if (ReadBool(ref reader))
		{
			num |= 0x1000;
		}
		return num;
	}

	private static ushort GetDeltaMask(ushort mask, ushort referenceMask)
	{
		ushort num = (ushort)(mask & referenceMask & 0x3FF);
		if ((mask & referenceMask & 0x400) == 0)
		{
			num &= 0xFFF7;
		}
		return num;
	}

	private static void WriteComponent(ref BitWriter writer, in ComponentEncoding encoding, ushort mask, ushort deltaMask, short value, short referenceValue)
	{
		if ((mask & encoding.Mask) != 0)
		{
			if ((deltaMask & encoding.Mask) != 0)
			{
				WriteTiered(ref writer, value - referenceValue, in encoding.DeltaTiers);
			}
			else
			{
				WriteTiered(ref writer, value, in encoding.Tiers);
			}
		}
	}

	private static short ReadComponent(ref BitReader reader, in ComponentEncoding encoding, ushort mask, ushort deltaMask, short referenceValue)
	{
		if ((mask & encoding.Mask) == 0)
		{
			return 0;
		}
		if ((deltaMask & encoding.Mask) != 0)
		{
			return ReadDelta(ref reader, referenceValue, in encoding.DeltaTiers);
		}
		return (short)ReadTiered(ref reader, in encoding.Tiers);
	}

	private static short ReadDelta(ref BitReader reader, short referenceValue, in BitTiers tiers)
	{
		return (short)(referenceValue + ReadTiered(ref reader, in tiers));
	}

	private static SynchronizedObjectData PredictPositions(in SynchronizedObjectData record, in SynchronizedObjectData reference, int referenceAge)
	{
		SynchronizedObjectData result = reference;
		result.X = PredictPosition(record.ChangeMask, reference.ChangeMask, 16, record.Vx, reference.Vx, reference.X, referenceAge, 50L);
		result.Y = PredictPosition(record.ChangeMask, reference.ChangeMask, 32, record.Vy, reference.Vy, reference.Y, referenceAge, 100L);
		result.Z = PredictPosition(record.ChangeMask, reference.ChangeMask, 64, record.Vz, reference.Vz, reference.Z, referenceAge, 100L);
		return result;
	}

	private static short PredictPosition(ushort mask, ushort referenceMask, ushort velocityComponent, short velocity, short referenceVelocity, short referencePosition, int referenceAge, long divisor)
	{
		if (referenceAge <= 0 || (referenceMask & velocityComponent) == 0)
		{
			return referencePosition;
		}
		short num = (((mask & velocityComponent) != 0) ? velocity : referenceVelocity);
		long num2 = (long)referenceVelocity + (long)num + 1;
		long val = referencePosition + DivideRounded(num2 * referenceAge, divisor);
		return (short)Math.Max(-32768L, Math.Min(32767L, val));
	}

	private static long DivideRounded(long numerator, long denominator)
	{
		if (numerator < 0)
		{
			return -((-numerator + denominator / 2) / denominator);
		}
		return (numerator + denominator / 2) / denominator;
	}

	private static void WriteRotation(ref BitWriter writer, in SynchronizedObjectData record, in SynchronizedObjectData reference, ushort deltaMask)
	{
		ushort changeMask = record.ChangeMask;
		if ((changeMask & 8) != 0)
		{
			if ((deltaMask & 8) != 0)
			{
				WriteTiered(ref writer, record.Rx - reference.Rx, in RotationDeltaTiers);
				WriteTiered(ref writer, record.Ry - reference.Ry, in RotationDeltaTiers);
				WriteTiered(ref writer, record.Rz - reference.Rz, in RotationDeltaTiers);
				WriteTiered(ref writer, record.Rw - reference.Rw, in RotationDeltaTiers);
			}
			else if ((changeMask & 0x400) != 0)
			{
				WriteHighPrecisionRotation(ref writer, in record);
			}
			else
			{
				WriteBits(ref writer, record.CompressedRotation, 32);
			}
		}
	}

	private static void ReadRotation(ref BitReader reader, ref SynchronizedObjectData record, in SynchronizedObjectData reference, ushort deltaMask)
	{
		ushort changeMask = record.ChangeMask;
		if ((changeMask & 8) != 0)
		{
			if ((deltaMask & 8) != 0)
			{
				record.Rx = ReadDelta(ref reader, reference.Rx, in RotationDeltaTiers);
				record.Ry = ReadDelta(ref reader, reference.Ry, in RotationDeltaTiers);
				record.Rz = ReadDelta(ref reader, reference.Rz, in RotationDeltaTiers);
				record.Rw = ReadDelta(ref reader, reference.Rw, in RotationDeltaTiers);
			}
			else if ((changeMask & 0x400) != 0)
			{
				ReadHighPrecisionRotation(ref reader, ref record);
			}
			else
			{
				record.CompressedRotation = (uint)ReadBits(ref reader, 32);
			}
		}
	}

	private static void WriteHighPrecisionRotation(ref BitWriter writer, in SynchronizedObjectData record)
	{
		Span<long> span = stackalloc long[4];
		span[0] = ToRotationUnit(record.Rx);
		span[1] = ToRotationUnit(record.Ry);
		span[2] = ToRotationUnit(record.Rz);
		span[3] = ToRotationUnit(record.Rw);
		int num = 0;
		for (int i = 1; i < 4; i++)
		{
			if (Math.Abs(span[i]) > Math.Abs(span[num]))
			{
				num = i;
			}
		}
		WriteBits(ref writer, (ulong)num, 2);
		WriteBool(ref writer, span[num] < 0);
		long num2 = 0L;
		for (int j = 0; j < 4; j++)
		{
			if (j != num)
			{
				WriteShort(ref writer, FromRotationUnit(span[j]));
				num2 += span[j] * span[j];
			}
		}
		long value = Math.Abs(span[num]) - PredictLargestRotationUnit(num2);
		WriteTiered(ref writer, value, in RotationResidualTiers);
	}

	private static void ReadHighPrecisionRotation(ref BitReader reader, ref SynchronizedObjectData record)
	{
		Span<long> span = stackalloc long[4];
		int num = (int)ReadBits(ref reader, 2);
		bool flag = ReadBool(ref reader);
		long num2 = 0L;
		for (int i = 0; i < 4; i++)
		{
			if (i != num)
			{
				span[i] = ToRotationUnit(ReadShort(ref reader));
				num2 += span[i] * span[i];
			}
		}
		long num3 = ReadTiered(ref reader, in RotationResidualTiers);
		long num4 = PredictLargestRotationUnit(num2) + num3;
		span[num] = (flag ? (-num4) : num4);
		record.Rx = FromRotationUnit(span[0]);
		record.Ry = FromRotationUnit(span[1]);
		record.Rz = FromRotationUnit(span[2]);
		record.Rw = FromRotationUnit(span[3]);
	}

	private static long ToRotationUnit(short value)
	{
		return 2L * (long)value + 1;
	}

	private static short FromRotationUnit(long unit)
	{
		return (short)((unit - 1) / 2);
	}

	private static long PredictLargestRotationUnit(long sumOfSquares)
	{
		long num = 4294836225u - sumOfSquares;
		if (num <= 0)
		{
			return 0L;
		}
		long num2 = (long)Math.Sqrt(num);
		while (num2 * num2 > num)
		{
			num2--;
		}
		for (; (num2 + 1) * (num2 + 1) <= num; num2++)
		{
		}
		return num2;
	}

	private static void WriteShort(ref BitWriter writer, short value)
	{
		WriteBits(ref writer, (ushort)value, 16);
	}

	private static short ReadShort(ref BitReader reader)
	{
		return (short)(ushort)ReadBits(ref reader, 16);
	}

	private static void WriteTiered(ref BitWriter writer, long value, in BitTiers tiers)
	{
		if (FitsSigned(value, tiers.NarrowBits))
		{
			WriteBool(ref writer, value: false);
			WriteSigned(ref writer, value, tiers.NarrowBits);
			return;
		}
		WriteBool(ref writer, value: true);
		if (FitsSigned(value, tiers.MediumBits))
		{
			WriteBool(ref writer, value: false);
			WriteSigned(ref writer, value, tiers.MediumBits);
			return;
		}
		if (!FitsSigned(value, tiers.FullBits))
		{
			throw new ArgumentOutOfRangeException("value", $"{value} does not fit in {tiers.FullBits} bits");
		}
		WriteBool(ref writer, value: true);
		WriteSigned(ref writer, value, tiers.FullBits);
	}

	private static long ReadTiered(ref BitReader reader, in BitTiers tiers)
	{
		if (!ReadBool(ref reader))
		{
			return ReadSigned(ref reader, tiers.NarrowBits);
		}
		if (!ReadBool(ref reader))
		{
			return ReadSigned(ref reader, tiers.MediumBits);
		}
		return ReadSigned(ref reader, tiers.FullBits);
	}

	private static bool FitsSigned(long value, int bitCount)
	{
		long num = 1L << bitCount - 1;
		if (value >= -num)
		{
			return value < num;
		}
		return false;
	}

	private static void WriteSigned(ref BitWriter writer, long value, int bitCount)
	{
		WriteBits(ref writer, (ulong)(value & ((1L << bitCount) - 1)), bitCount);
	}

	private static long ReadSigned(ref BitReader reader, int bitCount)
	{
		int num = 64 - bitCount;
		return (long)(ReadBits(ref reader, bitCount) << num) >> num;
	}

	private static void WriteBool(ref BitWriter writer, bool value)
	{
		WriteBits(ref writer, (ulong)(value ? 1 : 0), 1);
	}

	private static bool ReadBool(ref BitReader reader)
	{
		return ReadBits(ref reader, 1) != 0;
	}

	private static void WriteBits(ref BitWriter writer, ulong value, int bitCount)
	{
		if (!writer.TryBeginWriteBits(bitCount))
		{
			throw new OverflowException($"Failed to reserve {bitCount} bits for a synchronization record");
		}
		writer.WriteBits(value, (uint)bitCount);
	}

	private static ulong ReadBits(ref BitReader reader, int bitCount)
	{
		if (!reader.TryBeginReadBits((uint)bitCount))
		{
			throw new OverflowException($"Failed to read {bitCount} bits of a synchronization record");
		}
		reader.ReadBits(out ulong value, (uint)bitCount);
		return value;
	}
}
