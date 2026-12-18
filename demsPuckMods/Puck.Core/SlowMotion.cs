using DG.Tweening;
using Unity.Netcode;

public struct SlowMotion : INetworkSerializable
{
	public float Scale;

	public float RampInSeconds;

	public float HoldSeconds;

	public float RampOutSeconds;

	public float AudioPitchFloor;

	public float CameraFovPunch;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref Scale, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref RampInSeconds, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref HoldSeconds, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref RampOutSeconds, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref AudioPitchFloor, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref CameraFovPunch, default(FastBufferWriter.ForPrimitives));
	}

	public Sequence RampScale(float from, TweenCallback<float> onScale)
	{
		return TweenUtils.RampHoldRamp(from, Scale, 1f, RampInSeconds, HoldSeconds, RampOutSeconds, Ease.InQuad, Ease.OutQuad, onScale);
	}
}
