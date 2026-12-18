using Unity.Scripting.LifecycleManagement;

public readonly record struct ModSettings(bool IsEnabled, ushort? ForceEnabledVersion)
{
	[NoAutoStaticsCleanup]
	public static readonly ModSettings Default = new ModSettings(IsEnabled: false, null);
}
