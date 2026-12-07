using System;

[Serializable]
public struct PropMotorSettings(PIDGains positionGains, PIDGains rotationGains, float maxAcceleration, float maxTurnAcceleration)
{
	public static readonly PropMotorSettings Default = new PropMotorSettings(new PIDGains(36f, 0f, 12f), new PIDGains(40f, 0f, 12f), 40f, 40f);

	public PIDGains PositionGains = positionGains;

	public PIDGains RotationGains = rotationGains;

	public float MaxAcceleration = maxAcceleration;

	public float MaxTurnAcceleration = maxTurnAcceleration;
}
