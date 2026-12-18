using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;

public abstract class BasePlugin<T> where T : BasePluginState, new()
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BasePlugin");

	protected T state;

	private string contentPath;

	private ushort? contentVersion;

	private string assemblyPath;

	private Assembly assembly;

	private object instance;

	private MethodInfo onEnableMethod;

	private MethodInfo onDisableMethod;

	public T State
	{
		get
		{
			return state;
		}
		set
		{
			if (!state.Equals(value))
			{
				T oldState = state;
				state = value;
				OnStateChanged(oldState, state);
			}
		}
	}

	public abstract string Id { get; }

	public virtual string Title => Id;

	public string Path => state.Path;

	public bool IsReady => state.IsReady;

	public bool IsEnabled => state.IsEnabled;

	public string EnableError => state.EnableError;

	public bool HasEnableFailed => state.EnableError != null;

	public bool HasAssembly => assemblyPath != null;

	public string ContentPath => contentPath;

	public bool IsCompatible => contentVersion == ApplicationManager.Version;

	public BasePlugin(T state)
	{
		this.state = state;
	}

	public virtual void Initialize()
	{
		ResolveContent();
	}

	public virtual void Dispose()
	{
		if (IsEnabled)
		{
			Disable();
		}
	}

	public virtual void SetState(Dictionary<string, object> updates)
	{
		T val = new T
		{
			Path = (updates.ContainsKey("path") ? ((string)updates["path"]) : state.Path),
			IsReady = (updates.ContainsKey("isReady") ? ((bool)updates["isReady"]) : state.IsReady),
			IsEnabled = (updates.ContainsKey("isEnabled") ? ((bool)updates["isEnabled"]) : state.IsEnabled),
			EnableError = (updates.ContainsKey("enableError") ? ((string)updates["enableError"]) : state.EnableError)
		};
		State = val;
	}

	private void ResolveContent()
	{
		contentPath = Path;
		contentVersion = null;
		foreach (string contentDirectoryPath in GetContentDirectoryPaths())
		{
			ushort? num = ParseVersionDirectoryPath(contentDirectoryPath);
			if (num.HasValue && !(num > ApplicationManager.Version) && (!contentVersion.HasValue || !(num < contentVersion)))
			{
				contentPath = contentDirectoryPath;
				contentVersion = num;
			}
		}
		assemblyPath = GetAssemblyPath();
	}

	private IEnumerable<string> GetContentDirectoryPaths()
	{
		if (Path == null || !Directory.Exists(Path))
		{
			return Enumerable.Empty<string>();
		}
		return Directory.EnumerateDirectories(Path);
	}

	private static ushort? ParseVersionDirectoryPath(string directoryPath)
	{
		string fileName = System.IO.Path.GetFileName(directoryPath);
		if (!fileName.StartsWith("B", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		if (!ushort.TryParse(fileName.Substring("B".Length), out var result))
		{
			return null;
		}
		return result;
	}

	private string GetAssemblyPath()
	{
		if (contentPath == null || !Directory.Exists(contentPath))
		{
			return null;
		}
		return Directory.EnumerateFiles(contentPath, "*.dll", SearchOption.TopDirectoryOnly).FirstOrDefault();
	}

	private void LoadAssembly(string path)
	{
		if (instance == null)
		{
			assembly = Assembly.LoadFile(path);
			Type type = assembly.GetTypes().FirstOrDefault((Type type2) => type2.IsClass && !type2.IsAbstract && typeof(IPuckPlugin).IsAssignableFrom(type2));
			if (type == null)
			{
				throw new Exception("IPuckPlugin missing from assembly");
			}
			instance = Activator.CreateInstance(type);
			onEnableMethod = type.GetMethod("OnEnable");
			onDisableMethod = type.GetMethod("OnDisable");
		}
	}

	private void UnloadAssembly()
	{
		instance = null;
		assembly = null;
		onEnableMethod = null;
		onDisableMethod = null;
	}

	public bool Enable(bool force = false)
	{
		if (IsEnabled)
		{
			return false;
		}
		if (!IsReady)
		{
			return false;
		}
		if (!IsCompatible && !force)
		{
			OnEnableBlocked();
			return false;
		}
		try
		{
			if (HasAssembly)
			{
				LoadAssembly(assemblyPath);
				if (!(bool)onEnableMethod.Invoke(instance, null))
				{
					throw new Exception("OnEnable returned false");
				}
			}
			SetState(new Dictionary<string, object>
			{
				{ "isEnabled", true },
				{ "enableError", null }
			});
		}
		catch (Exception exception)
		{
			UnpatchAssembly();
			UnloadAssembly();
			SetState(new Dictionary<string, object> { 
			{
				"enableError",
				DescribeFailure(exception)
			} });
			OnEnableFailed(exception);
			return false;
		}
		return true;
	}

	private void UnpatchAssembly()
	{
		if (!(assembly == null))
		{
			int num = HarmonyUtils.UnpatchAssembly(assembly);
			if (num > 0)
			{
				Logger.Warning($"Removed {num} Harmony patches {Id} left behind after failing to enable");
			}
		}
	}

	public bool Disable()
	{
		if (!IsEnabled)
		{
			SetState(new Dictionary<string, object> { { "enableError", null } });
			return false;
		}
		try
		{
			if (instance != null)
			{
				if (!(bool)onDisableMethod.Invoke(instance, null))
				{
					throw new Exception("OnDisable returned false");
				}
				UnloadAssembly();
			}
			SetState(new Dictionary<string, object> { { "isEnabled", false } });
		}
		catch (Exception exception)
		{
			OnDisableFailed(exception);
			return false;
		}
		return true;
	}

	protected static string DescribeFailure(Exception exception)
	{
		Exception ex = ((exception is TargetInvocationException && exception.InnerException != null) ? exception.InnerException : exception);
		if (ex is ReflectionTypeLoadException ex2)
		{
			return string.Join("; ", (from loaderException in ex2.LoaderExceptions
				where loaderException != null
				select loaderException.Message).Distinct());
		}
		return ex.GetType().Name + ": " + ex.Message;
	}

	public virtual void OnEnableBlocked()
	{
	}

	public virtual void OnEnableFailed(Exception exception)
	{
	}

	public virtual void OnDisableFailed(Exception exception)
	{
	}

	protected virtual void OnStateChanged(T oldState, T newState)
	{
		if (oldState.Path != newState.Path || (!oldState.IsReady && newState.IsReady))
		{
			ResolveContent();
		}
	}
}
