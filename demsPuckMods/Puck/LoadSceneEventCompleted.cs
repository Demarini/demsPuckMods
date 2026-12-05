using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200001D RID: 29
public readonly struct LoadSceneEventCompleted : IServerEvent, IEquatable<LoadSceneEventCompleted>
{
	// Token: 0x06000107 RID: 263 RVA: 0x00004767 File Offset: 0x00002967
	public LoadSceneEventCompleted(List<ulong> ClientsThatCompleted, List<ulong> ClientsThatTimedOut, bool IsInitialScene)
	{
		this.ClientsThatCompleted = ClientsThatCompleted;
		this.ClientsThatTimedOut = ClientsThatTimedOut;
		this.IsInitialScene = IsInitialScene;
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000108 RID: 264 RVA: 0x0000477E File Offset: 0x0000297E
	// (set) Token: 0x06000109 RID: 265 RVA: 0x00004786 File Offset: 0x00002986
	public List<ulong> ClientsThatCompleted { get; set; }

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x0600010A RID: 266 RVA: 0x0000478F File Offset: 0x0000298F
	// (set) Token: 0x0600010B RID: 267 RVA: 0x00004797 File Offset: 0x00002997
	public List<ulong> ClientsThatTimedOut { get; set; }

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600010C RID: 268 RVA: 0x000047A0 File Offset: 0x000029A0
	// (set) Token: 0x0600010D RID: 269 RVA: 0x000047A8 File Offset: 0x000029A8
	public bool IsInitialScene { get; set; }

	// Token: 0x0600010E RID: 270 RVA: 0x000047B4 File Offset: 0x000029B4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LoadSceneEventCompleted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00004800 File Offset: 0x00002A00
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientsThatCompleted = ");
		builder.Append(this.ClientsThatCompleted);
		builder.Append(", ClientsThatTimedOut = ");
		builder.Append(this.ClientsThatTimedOut);
		builder.Append(", IsInitialScene = ");
		builder.Append(this.IsInitialScene.ToString());
		return true;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00004867 File Offset: 0x00002A67
	[CompilerGenerated]
	public static bool operator !=(LoadSceneEventCompleted left, LoadSceneEventCompleted right)
	{
		return !(left == right);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00004873 File Offset: 0x00002A73
	[CompilerGenerated]
	public static bool operator ==(LoadSceneEventCompleted left, LoadSceneEventCompleted right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x0000487D File Offset: 0x00002A7D
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<List<ulong>>.Default.GetHashCode(this.<ClientsThatCompleted>k__BackingField) * -1521134295 + EqualityComparer<List<ulong>>.Default.GetHashCode(this.<ClientsThatTimedOut>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsInitialScene>k__BackingField);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x000048BD File Offset: 0x00002ABD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LoadSceneEventCompleted && this.Equals((LoadSceneEventCompleted)obj);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x000048D8 File Offset: 0x00002AD8
	[CompilerGenerated]
	public bool Equals(LoadSceneEventCompleted other)
	{
		return EqualityComparer<List<ulong>>.Default.Equals(this.<ClientsThatCompleted>k__BackingField, other.<ClientsThatCompleted>k__BackingField) && EqualityComparer<List<ulong>>.Default.Equals(this.<ClientsThatTimedOut>k__BackingField, other.<ClientsThatTimedOut>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsInitialScene>k__BackingField, other.<IsInitialScene>k__BackingField);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0000492D File Offset: 0x00002B2D
	[CompilerGenerated]
	public void Deconstruct(out List<ulong> ClientsThatCompleted, out List<ulong> ClientsThatTimedOut, out bool IsInitialScene)
	{
		ClientsThatCompleted = this.ClientsThatCompleted;
		ClientsThatTimedOut = this.ClientsThatTimedOut;
		IsInitialScene = this.IsInitialScene;
	}
}
