using System;

[Serializable]
public struct PIDGains(float proportional, float integral, float derivative)
{
	public float Proportional = proportional;

	public float Integral = integral;

	public float Derivative = derivative;
}
