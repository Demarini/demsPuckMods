public readonly struct SleevePosition(int corner, int nextCorner, float cornerShare)
{
	public readonly int Corner = corner;

	public readonly int NextCorner = nextCorner;

	public readonly float CornerShare = cornerShare;
}
