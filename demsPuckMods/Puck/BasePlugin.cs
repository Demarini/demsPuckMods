using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020002D4 RID: 724
public abstract class BasePlugin<T> where T : BasePluginState, new()
{
	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x06001792 RID: 6034 RVA: 0x0003A053 File Offset: 0x00038253
	// (set) Token: 0x06001793 RID: 6035 RVA: 0x0003A05C File Offset: 0x0003825C
	public T State
	{
		get
		{
			return this.state;
		}
		set
		{
			if (this.state.Equals(value))
			{
				return;
			}
			T oldState = this.state;
			this.state = value;
			this.OnStateChanged(oldState, this.state);
		}
	}

	// Token: 0x170003C5 RID: 965
	// (get) Token: 0x06001794 RID: 6036
	public abstract string Id { get; }

	// Token: 0x170003C6 RID: 966
	// (get) Token: 0x06001795 RID: 6037 RVA: 0x0003A09D File Offset: 0x0003829D
	public virtual string Title
	{
		get
		{
			return this.Id;
		}
	}

	// Token: 0x170003C7 RID: 967
	// (get) Token: 0x06001796 RID: 6038 RVA: 0x0003A0A5 File Offset: 0x000382A5
	public string Path
	{
		get
		{
			return this.state.Path;
		}
	}

	// Token: 0x170003C8 RID: 968
	// (get) Token: 0x06001797 RID: 6039 RVA: 0x0003A0B7 File Offset: 0x000382B7
	public bool IsReady
	{
		get
		{
			return this.state.IsReady;
		}
	}

	// Token: 0x170003C9 RID: 969
	// (get) Token: 0x06001798 RID: 6040 RVA: 0x0003A0C9 File Offset: 0x000382C9
	public bool IsEnabled
	{
		get
		{
			return this.state.IsEnabled;
		}
	}

	// Token: 0x170003CA RID: 970
	// (get) Token: 0x06001799 RID: 6041 RVA: 0x0003A0DB File Offset: 0x000382DB
	public bool HasAssembly
	{
		get
		{
			return this.assemblyPath != null;
		}
	}

	// Token: 0x170003CB RID: 971
	// (get) Token: 0x0600179A RID: 6042 RVA: 0x0003A0E6 File Offset: 0x000382E6
	public string ContentPath
	{
		get
		{
			return this.contentPath;
		}
	}

	// Token: 0x170003CC RID: 972
	// (get) Token: 0x0600179B RID: 6043 RVA: 0x0003A0F0 File Offset: 0x000382F0
	public bool IsCompatible
	{
		get
		{
			ushort? num = this.contentVersion;
			int? num2 = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
			int version = (int)ApplicationManager.Version;
			return num2.GetValueOrDefault() == version & num2 != null;
		}
	}

	// Token: 0x0600179C RID: 6044 RVA: 0x0003A13D File Offset: 0x0003833D
	public BasePlugin(T state)
	{
		this.state = state;
	}

	// Token: 0x0600179D RID: 6045 RVA: 0x0003A14C File Offset: 0x0003834C
	public virtual void Initialize()
	{
		this.ResolveContent();
	}

	// Token: 0x0600179E RID: 6046 RVA: 0x0003A154 File Offset: 0x00038354
	public virtual void Dispose()
	{
		if (this.IsEnabled)
		{
			this.Disable();
		}
	}

	// Token: 0x0600179F RID: 6047 RVA: 0x0003A168 File Offset: 0x00038368
	public virtual void SetState(Dictionary<string, object> updates)
	{
		T t = Activator.CreateInstance<T>();
		t.Path = (updates.ContainsKey("path") ? ((string)updates["path"]) : this.state.Path);
		t.IsReady = (updates.ContainsKey("isReady") ? ((bool)updates["isReady"]) : this.state.IsReady);
		t.IsEnabled = (updates.ContainsKey("isEnabled") ? ((bool)updates["isEnabled"]) : this.state.IsEnabled);
		T t2 = t;
		this.State = t2;
	}

	// Token: 0x060017A0 RID: 6048 RVA: 0x0003A230 File Offset: 0x00038430
	private void ResolveContent()
	{
		this.contentPath = this.Path;
		this.contentVersion = null;
		foreach (string directoryPath in this.GetContentDirectoryPaths())
		{
			ushort? num = BasePlugin<!0>.ParseVersionDirectoryPath(directoryPath);
			if (num != null)
			{
				ushort? num2 = num;
				int? num3 = (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null;
				int version = (int)ApplicationManager.Version;
				if (!(num3.GetValueOrDefault() > version & num3 != null))
				{
					if (this.contentVersion != null)
					{
						num2 = num;
						num3 = ((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null);
						num2 = this.contentVersion;
						int? num4 = (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null;
						if (num3.GetValueOrDefault() < num4.GetValueOrDefault() & (num3 != null & num4 != null))
						{
							continue;
						}
					}
					this.contentPath = directoryPath;
					this.contentVersion = num;
				}
			}
		}
		this.assemblyPath = this.GetAssemblyPath();
	}

	// Token: 0x060017A1 RID: 6049 RVA: 0x0003A384 File Offset: 0x00038584
	private IEnumerable<string> GetContentDirectoryPaths()
	{
		if (this.Path == null || !Directory.Exists(this.Path))
		{
			return Enumerable.Empty<string>();
		}
		return Directory.EnumerateDirectories(this.Path);
	}

	// Token: 0x060017A2 RID: 6050 RVA: 0x0003A3AC File Offset: 0x000385AC
	private static ushort? ParseVersionDirectoryPath(string directoryPath)
	{
		string fileName = System.IO.Path.GetFileName(directoryPath);
		if (!fileName.StartsWith("B", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		ushort value;
		if (!ushort.TryParse(fileName.Substring("B".Length), out value))
		{
			return null;
		}
		return new ushort?(value);
	}

	// Token: 0x060017A3 RID: 6051 RVA: 0x0003A401 File Offset: 0x00038601
	private string GetAssemblyPath()
	{
		if (this.contentPath == null || !Directory.Exists(this.contentPath))
		{
			return null;
		}
		return Directory.EnumerateFiles(this.contentPath, "*.dll", SearchOption.TopDirectoryOnly).FirstOrDefault<string>();
	}

	// Token: 0x060017A4 RID: 6052 RVA: 0x0003A430 File Offset: 0x00038630
	private void LoadAssembly(string path)
	{
		if (this.instance != null)
		{
			return;
		}
		this.assembly = Assembly.LoadFile(path);
		Type type2 = this.assembly.GetTypes().FirstOrDefault((Type type) => type.IsClass && !type.IsAbstract && typeof(IPuckPlugin).IsAssignableFrom(type));
		if (type2 == null)
		{
			throw new Exception("IPuckPlugin missing from assembly");
		}
		this.instance = Activator.CreateInstance(type2);
		this.onEnableMethod = type2.GetMethod("OnEnable");
		this.onDisableMethod = type2.GetMethod("OnDisable");
	}

	// Token: 0x060017A5 RID: 6053 RVA: 0x0003A4C4 File Offset: 0x000386C4
	private void UnloadAssembly()
	{
		this.instance = null;
		this.assembly = null;
		this.onEnableMethod = null;
		this.onDisableMethod = null;
	}

	// Token: 0x060017A6 RID: 6054 RVA: 0x0003A4E4 File Offset: 0x000386E4
	public bool Enable(bool force = false)
	{
		if (this.IsEnabled)
		{
			return false;
		}
		if (!this.IsReady)
		{
			return false;
		}
		if (!this.IsCompatible && !force)
		{
			this.OnEnableBlocked();
			return false;
		}
		try
		{
			if (this.HasAssembly)
			{
				this.LoadAssembly(this.assemblyPath);
				if (!(bool)this.onEnableMethod.Invoke(this.instance, null))
				{
					throw new Exception("OnEnable returned false");
				}
			}
			this.SetState(new Dictionary<string, object>
			{
				{
					"isEnabled",
					true
				}
			});
		}
		catch (Exception exception)
		{
			this.OnEnableFailed(exception);
			return false;
		}
		return true;
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x0003A590 File Offset: 0x00038790
	public bool Disable()
	{
		if (!this.IsEnabled)
		{
			return false;
		}
		try
		{
			if (this.instance != null)
			{
				if (!(bool)this.onDisableMethod.Invoke(this.instance, null))
				{
					throw new Exception("OnDisable returned false");
				}
				this.UnloadAssembly();
			}
			this.SetState(new Dictionary<string, object>
			{
				{
					"isEnabled",
					false
				}
			});
		}
		catch (Exception exception)
		{
			this.OnDisableFailed(exception);
			return false;
		}
		return true;
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x0003A618 File Offset: 0x00038818
	protected static string DescribeFailure(Exception exception)
	{
		Exception ex = (exception is TargetInvocationException && exception.InnerException != null) ? exception.InnerException : exception;
		ReflectionTypeLoadException ex2 = ex as ReflectionTypeLoadException;
		if (ex2 != null)
		{
			return string.Join("; ", (from loaderException in ex2.LoaderExceptions
			where loaderException != null
			select loaderException.Message).Distinct<string>());
		}
		return ex.GetType().Name + ": " + ex.Message;
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void OnEnableBlocked()
	{
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void OnEnableFailed(Exception exception)
	{
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void OnDisableFailed(Exception exception)
	{
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x0003A6C2 File Offset: 0x000388C2
	protected virtual void OnStateChanged(T oldState, T newState)
	{
		if (oldState.Path != newState.Path || (!oldState.IsReady && newState.IsReady))
		{
			this.ResolveContent();
		}
	}

	// Token: 0x040008D8 RID: 2264
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BasePlugin");

	// Token: 0x040008D9 RID: 2265
	protected T state;

	// Token: 0x040008DA RID: 2266
	private string contentPath;

	// Token: 0x040008DB RID: 2267
	private ushort? contentVersion;

	// Token: 0x040008DC RID: 2268
	private string assemblyPath;

	// Token: 0x040008DD RID: 2269
	private Assembly assembly;

	// Token: 0x040008DE RID: 2270
	private object instance;

	// Token: 0x040008DF RID: 2271
	private MethodInfo onEnableMethod;

	// Token: 0x040008E0 RID: 2272
	private MethodInfo onDisableMethod;
}
