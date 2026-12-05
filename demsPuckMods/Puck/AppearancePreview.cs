using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Scripting.LifecycleManagement;

// Token: 0x0200002D RID: 45
public readonly struct AppearancePreview : IEquatable<AppearancePreview>
{
	// Token: 0x1700003F RID: 63
	// (get) Token: 0x0600015F RID: 351 RVA: 0x000052FD File Offset: 0x000034FD
	// (set) Token: 0x06000160 RID: 352 RVA: 0x00005305 File Offset: 0x00003505
	public IReadOnlyDictionary<AppearanceSubcategory, int> ItemIds { get; set; }

	// Token: 0x06000161 RID: 353 RVA: 0x0000530E File Offset: 0x0000350E
	public AppearancePreview()
	{
		this.ItemIds = AppearancePreview.NoItemIds;
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0000531B File Offset: 0x0000351B
	public bool TryGetItemId(AppearanceSubcategory subcategory, out int itemId)
	{
		return this.ItemIds.TryGetValue(subcategory, out itemId);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0000532C File Offset: 0x0000352C
	public AppearancePreview WithItemId(AppearanceSubcategory subcategory, int itemId)
	{
		Dictionary<AppearanceSubcategory, int> dictionary = this.CopyItemIds();
		dictionary[subcategory] = itemId;
		AppearancePreview result = this;
		result.ItemIds = dictionary;
		return result;
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00005358 File Offset: 0x00003558
	public AppearancePreview WithoutItemId(AppearanceSubcategory subcategory)
	{
		Dictionary<AppearanceSubcategory, int> dictionary = this.CopyItemIds();
		dictionary.Remove(subcategory);
		AppearancePreview result = this;
		result.ItemIds = dictionary;
		return result;
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00005384 File Offset: 0x00003584
	private Dictionary<AppearanceSubcategory, int> CopyItemIds()
	{
		return this.ItemIds.ToDictionary((KeyValuePair<AppearanceSubcategory, int> pair) => pair.Key, (KeyValuePair<AppearanceSubcategory, int> pair) => pair.Value);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x000053DC File Offset: 0x000035DC
	public bool Equals(AppearancePreview other)
	{
		return this.ItemIds.Count == other.ItemIds.Count && this.ItemIds.All(delegate(KeyValuePair<AppearanceSubcategory, int> pair)
		{
			int num;
			return other.ItemIds.TryGetValue(pair.Key, out num) && num == pair.Value;
		});
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000542C File Offset: 0x0000362C
	public override int GetHashCode()
	{
		return this.ItemIds.Count;
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000543C File Offset: 0x0000363C
	public override string ToString()
	{
		return "ItemIds: [" + string.Join(", ", from pair in this.ItemIds
		select string.Format("{0}: {1}", pair.Key, pair.Value)) + "]";
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000548C File Offset: 0x0000368C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ItemIds = ");
		builder.Append(this.ItemIds);
		return true;
	}

	// Token: 0x0600016A RID: 362 RVA: 0x000054A8 File Offset: 0x000036A8
	[CompilerGenerated]
	public static bool operator !=(AppearancePreview left, AppearancePreview right)
	{
		return !(left == right);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x000054B4 File Offset: 0x000036B4
	[CompilerGenerated]
	public static bool operator ==(AppearancePreview left, AppearancePreview right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x000054BE File Offset: 0x000036BE
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AppearancePreview && this.Equals((AppearancePreview)obj);
	}

	// Token: 0x040000BE RID: 190
	[NoAutoStaticsCleanup]
	private static readonly IReadOnlyDictionary<AppearanceSubcategory, int> NoItemIds = new Dictionary<AppearanceSubcategory, int>();
}
