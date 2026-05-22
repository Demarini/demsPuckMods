using System;
using System.Collections.Generic;
using System.ComponentModel;

// Token: 0x020001ED RID: 493
internal class ObservableList<T> : List<T> where T : INotifyPropertyChanged
{
	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000EA6 RID: 3750 RVA: 0x00044830 File Offset: 0x00042A30
	// (remove) Token: 0x06000EA7 RID: 3751 RVA: 0x00044868 File Offset: 0x00042A68
	public event ObservableList<T>.OnAdd onAdd;

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000EA8 RID: 3752 RVA: 0x000448A0 File Offset: 0x00042AA0
	// (remove) Token: 0x06000EA9 RID: 3753 RVA: 0x000448D8 File Offset: 0x00042AD8
	public event ObservableList<T>.OnRemove onRemove;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x06000EAA RID: 3754 RVA: 0x00044910 File Offset: 0x00042B10
	// (remove) Token: 0x06000EAB RID: 3755 RVA: 0x00044948 File Offset: 0x00042B48
	public event ObservableList<T>.OnClear onClear;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06000EAC RID: 3756 RVA: 0x00044980 File Offset: 0x00042B80
	// (remove) Token: 0x06000EAD RID: 3757 RVA: 0x000449B8 File Offset: 0x00042BB8
	public event ObservableList<T>.OnModify onModify;

	// Token: 0x06000EAE RID: 3758 RVA: 0x000449F0 File Offset: 0x00042BF0
	public new void Add(T item)
	{
		base.Add(item);
		ObservableList<T>.OnAdd onAdd = this.onAdd;
		if (onAdd != null)
		{
			onAdd(item);
		}
		item.PropertyChanged += delegate(object sender, PropertyChangedEventArgs e)
		{
			ObservableList<T>.OnModify onModify = this.onModify;
			if (onModify == null)
			{
				return;
			}
			onModify(item, e);
		};
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x00044A51 File Offset: 0x00042C51
	public new void Remove(T item)
	{
		base.Remove(item);
		ObservableList<T>.OnRemove onRemove = this.onRemove;
		if (onRemove == null)
		{
			return;
		}
		onRemove(item);
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x00044A6C File Offset: 0x00042C6C
	public new void Clear()
	{
		base.Clear();
		ObservableList<T>.OnClear onClear = this.onClear;
		if (onClear == null)
		{
			return;
		}
		onClear();
	}

	// Token: 0x020001EE RID: 494
	// (Invoke) Token: 0x06000EB3 RID: 3763
	public delegate void OnAdd(T item);

	// Token: 0x020001EF RID: 495
	// (Invoke) Token: 0x06000EB7 RID: 3767
	public delegate void OnRemove(T item);

	// Token: 0x020001F0 RID: 496
	// (Invoke) Token: 0x06000EBB RID: 3771
	public delegate void OnClear();

	// Token: 0x020001F1 RID: 497
	// (Invoke) Token: 0x06000EBF RID: 3775
	public delegate void OnModify(T item, PropertyChangedEventArgs e);
}
