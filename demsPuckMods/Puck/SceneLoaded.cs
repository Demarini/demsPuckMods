using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.SceneManagement;

// Token: 0x0200001B RID: 27
public readonly struct SceneLoaded : IEquatable<SceneLoaded>
{
	// Token: 0x060000F1 RID: 241 RVA: 0x0000457A File Offset: 0x0000277A
	public SceneLoaded(Scene Scene)
	{
		this.Scene = Scene;
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x060000F2 RID: 242 RVA: 0x00004583 File Offset: 0x00002783
	// (set) Token: 0x060000F3 RID: 243 RVA: 0x0000457A File Offset: 0x0000277A
	public Scene Scene { get; set; }

	// Token: 0x060000F4 RID: 244 RVA: 0x0000458C File Offset: 0x0000278C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SceneLoaded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000045D8 File Offset: 0x000027D8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Scene = ");
		builder.Append(this.Scene.ToString());
		return true;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x0000460D File Offset: 0x0000280D
	[CompilerGenerated]
	public static bool operator !=(SceneLoaded left, SceneLoaded right)
	{
		return !(left == right);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00004619 File Offset: 0x00002819
	[CompilerGenerated]
	public static bool operator ==(SceneLoaded left, SceneLoaded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00004623 File Offset: 0x00002823
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Scene>.Default.GetHashCode(this.<Scene>k__BackingField);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00004635 File Offset: 0x00002835
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SceneLoaded && this.Equals((SceneLoaded)obj);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x0000464D File Offset: 0x0000284D
	[CompilerGenerated]
	public bool Equals(SceneLoaded other)
	{
		return EqualityComparer<Scene>.Default.Equals(this.<Scene>k__BackingField, other.<Scene>k__BackingField);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00004665 File Offset: 0x00002865
	[CompilerGenerated]
	public void Deconstruct(out Scene Scene)
	{
		Scene = this.Scene;
	}
}
