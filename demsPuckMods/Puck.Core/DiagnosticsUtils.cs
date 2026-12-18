using Unity.Scripting.LifecycleManagement;

public static class DiagnosticsUtils
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("DiagnosticsUtils");

	public static float ReadInterval(string environmentVariable, string argument)
	{
		string environmentVariableOrCommandLineArgument = CommandLineUtils.GetEnvironmentVariableOrCommandLineArgument(environmentVariable, argument);
		if (environmentVariableOrCommandLineArgument == null)
		{
			return 0f;
		}
		if (TimeUtils.TryParseDuration(environmentVariableOrCommandLineArgument, out var seconds))
		{
			return seconds;
		}
		Logger.Error("Failed to parse " + argument + " " + environmentVariableOrCommandLineArgument + ", leaving those diagnostics off");
		return 0f;
	}
}
