using System;

public static class CommandLineUtils
{
	public static string GetCommandLineArgument(string name, string[] args = null)
	{
		if (args == null)
		{
			args = Environment.GetCommandLineArgs();
		}
		for (int i = 0; i < args.Length; i++)
		{
			if (args[i] == name)
			{
				if (i + 1 >= args.Length)
				{
					return null;
				}
				return args[i + 1];
			}
		}
		return null;
	}

	public static string GetEnvironmentVariableOrCommandLineArgument(string envVariable, string cliArgument, string[] args = null)
	{
		string text = Environment.GetEnvironmentVariable(envVariable);
		if (string.IsNullOrWhiteSpace(text))
		{
			text = GetCommandLineArgument(cliArgument, args);
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text.Trim();
		}
		return null;
	}
}
