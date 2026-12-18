public readonly record struct ModelPreviewPose(float Yaw, float Pitch, float Zoom = 1f)
{
	public static readonly ModelPreviewPose Default = new ModelPreviewPose(210f, 20f);
}
