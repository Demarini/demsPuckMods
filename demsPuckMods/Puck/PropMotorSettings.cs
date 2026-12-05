using System;

// Token: 0x02000395 RID: 917
[Serializable]
public struct PropMotorSettings
{
	// Token: 0x0600202B RID: 8235 RVA: 0x00056B38 File Offset: 0x00054D38
	public PropMotorSettings(PIDGains positionGains, PIDGains rotationGains, float maxAcceleration, float maxTurnAcceleration)
	{
		this.PositionGains = positionGains;
		this.RotationGains = rotationGains;
		this.MaxAcceleration = maxAcceleration;
		this.MaxTurnAcceleration = maxTurnAcceleration;
	}

	// Token: 0x04000C50 RID: 3152
	public static readonly PropMotorSettings Default = new PropMotorSettings(new PIDGains(36f, 0f, 12f), new PIDGains(40f, 0f, 12f), 40f, 40f);

	// Token: 0x04000C51 RID: 3153
	public PIDGains PositionGains;

	// Token: 0x04000C52 RID: 3154
	public PIDGains RotationGains;

	// Token: 0x04000C53 RID: 3155
	public float MaxAcceleration;

	// Token: 0x04000C54 RID: 3156
	public float MaxTurnAcceleration;
}
