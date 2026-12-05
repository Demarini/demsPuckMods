public readonly record struct ModelPreviewPose(float Yaw, float Pitch)
{
	public static readonly ModelPreviewPose Default = new ModelPreviewPose(210f, 20f);
}
