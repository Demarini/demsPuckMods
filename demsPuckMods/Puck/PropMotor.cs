using System;
using UnityEngine;

// Token: 0x02000394 RID: 916
public class PropMotor
{
	// Token: 0x06002028 RID: 8232 RVA: 0x000569F8 File Offset: 0x00054BF8
	public PropMotor(Rigidbody body, PropMotorSettings settings)
	{
		this.body = body;
		this.maxAcceleration = settings.MaxAcceleration;
		this.maxTurnAcceleration = settings.MaxTurnAcceleration;
		this.positionController = new Vector3PIDController(settings.PositionGains)
		{
			derivativeMeasurement = DerivativeMeasurement.ErrorRateOfChange
		};
		this.rotationController = new Vector3PIDController(settings.RotationGains)
		{
			derivativeMeasurement = DerivativeMeasurement.ErrorRateOfChange
		};
	}

	// Token: 0x06002029 RID: 8233 RVA: 0x00056A5A File Offset: 0x00054C5A
	public void Reset()
	{
		this.positionController.Reset();
		this.rotationController.Reset();
	}

	// Token: 0x0600202A RID: 8234 RVA: 0x00056A74 File Offset: 0x00054C74
	public void Server_Step(Vector3 position, Quaternion rotation, bool isLifted, float deltaTime)
	{
		if (!isLifted)
		{
			position.y = this.body.position.y;
		}
		Vector3 vector = this.positionController.Update(deltaTime, this.body.position, position);
		if (!isLifted)
		{
			vector.y = 0f;
		}
		vector = Vector3.ClampMagnitude(vector, this.maxAcceleration);
		if (isLifted && this.body.useGravity)
		{
			vector -= Physics.gravity;
		}
		this.body.AddForce(vector, ForceMode.Acceleration);
		Vector3 rotationError = VectorMath.GetRotationError(this.body.rotation, rotation);
		Vector3 vector2 = this.rotationController.Update(deltaTime, Vector3.zero, rotationError);
		this.body.AddTorque(Vector3.ClampMagnitude(vector2, this.maxTurnAcceleration), ForceMode.Acceleration);
	}

	// Token: 0x04000C4B RID: 3147
	private readonly Rigidbody body;

	// Token: 0x04000C4C RID: 3148
	private readonly float maxAcceleration;

	// Token: 0x04000C4D RID: 3149
	private readonly float maxTurnAcceleration;

	// Token: 0x04000C4E RID: 3150
	private readonly Vector3PIDController positionController;

	// Token: 0x04000C4F RID: 3151
	private readonly Vector3PIDController rotationController;
}
