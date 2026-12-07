public readonly record struct SlowMotionStarted(float Scale, float RampInSeconds, float HoldSeconds, float RampOutSeconds, float AudioPitchFloor, float CameraFovPunch) : IEveryoneEvent;
