public readonly record struct MousePollingRateWindow(int Reports, double Seconds)
{
	public double PollingRate => (double)Reports / Seconds;
}
