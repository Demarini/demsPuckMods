using System;

// Token: 0x020002D6 RID: 726
public class BasePluginState
{
	// Token: 0x060017B4 RID: 6068 RVA: 0x0003A750 File Offset: 0x00038950
	public bool Equals(BasePluginState other)
	{
		return this.Path == other.Path && this.IsReady == other.IsReady && this.IsEnabled == other.IsEnabled;
	}

	// Token: 0x060017B5 RID: 6069 RVA: 0x0003A784 File Offset: 0x00038984
	public override bool Equals(object obj)
	{
		BasePluginState basePluginState = obj as BasePluginState;
		return basePluginState != null && this.Equals(basePluginState);
	}

	// Token: 0x060017B6 RID: 6070 RVA: 0x0003A7A4 File Offset: 0x000389A4
	public override int GetHashCode()
	{
		return HashCode.Combine<string, bool, bool>(this.Path, this.IsReady, this.IsEnabled);
	}

	// Token: 0x060017B7 RID: 6071 RVA: 0x0003A7BD File Offset: 0x000389BD
	public override string ToString()
	{
		return string.Format("Path={0}, IsReady={1}, IsEnabled={2}", this.Path, this.IsReady, this.IsEnabled);
	}

	// Token: 0x040008E5 RID: 2277
	public string Path;

	// Token: 0x040008E6 RID: 2278
	public bool IsReady;

	// Token: 0x040008E7 RID: 2279
	public bool IsEnabled;
}
