using System;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public struct SynchronizedObjectRecords : INetworkSerializable
{
	private const int InitialReceiveCapacity = 1024;

	[AutoStaticsCleanup]
	private static byte[] receivedBytes = new byte[1024];

	public byte[] Bytes;

	public int Length;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		receivedBytes = new byte[1024];
	}, "SynchronizedObjectRecords");

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			FastBufferReader fastBufferReader = serializer.GetFastBufferReader();
			ByteUnpacker.ReadValueBitPacked(fastBufferReader, out uint value);
			Length = (int)value;
			if (receivedBytes.Length < Length)
			{
				receivedBytes = new byte[Math.Max(Length, receivedBytes.Length * 2)];
			}
			Bytes = receivedBytes;
			fastBufferReader.ReadBytesSafe(ref Bytes, Length);
		}
		else
		{
			FastBufferWriter fastBufferWriter = serializer.GetFastBufferWriter();
			BytePacker.WriteValueBitPacked(fastBufferWriter, (uint)Length);
			fastBufferWriter.WriteBytesSafe(Bytes, Length);
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		receivedBytes = new byte[1024];
	}
}
