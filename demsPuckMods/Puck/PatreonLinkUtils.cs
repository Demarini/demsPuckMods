public static class PatreonLinkUtils
{
	public static bool IsLinking(PatreonLinkPhase phase)
	{
		if ((uint)(phase - 1) <= 1u)
		{
			return true;
		}
		return false;
	}
}
