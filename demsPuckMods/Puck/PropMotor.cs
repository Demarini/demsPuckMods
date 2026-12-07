using UnityEngine;

public class PropMotor
{
	private readonly Rigidbody body;

	private readonly float maxAcceleration;

	private readonly float maxTurnAcceleration;

	private readonly Vector3PIDController positionController;

	private readonly Vector3PIDController rotationController;

	public PropMotor(Rigidbody body, PropMotorSettings settings)
	{
		this.body = body;
		maxAcceleration = settings.MaxAcceleration;
		maxTurnAcceleration = settings.MaxTurnAcceleration;
		positionController = new Vector3PIDController(settings.PositionGains)
		{
			derivativeMeasurement = DerivativeMeasurement.ErrorRateOfChange
		};
		rotationController = new Vector3PIDController(settings.RotationGains)
		{
			derivativeMeasurement = DerivativeMeasurement.ErrorRateOfChange
		};
	}

	public void Reset()
	{
		positionController.Reset();
		rotationController.Reset();
	}

	public void Server_Step(Vector3 position, Quaternion rotation, bool isLifted, float deltaTime)
	{
		if (!isLifted)
		{
			position.y = body.position.y;
		}
		Vector3 vector = positionController.Update(deltaTime, body.position, position);
		if (!isLifted)
		{
			vector.y = 0f;
		}
		vector = Vector3.ClampMagnitude(vector, maxAcceleration);
		if (isLifted && body.useGravity)
		{
			vector -= Physics.gravity;
		}
		body.AddForce(vector, ForceMode.Acceleration);
		Vector3 rotationError = VectorMath.GetRotationError(body.rotation, rotation);
		Vector3 vector2 = rotationController.Update(deltaTime, Vector3.zero, rotationError);
		body.AddTorque(Vector3.ClampMagnitude(vector2, maxTurnAcceleration), ForceMode.Acceleration);
	}
}
