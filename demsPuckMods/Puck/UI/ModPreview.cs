using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x02000251 RID: 593
	[UxmlElement]
	public class ModPreview : VisualElement
	{
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060010D8 RID: 4312 RVA: 0x00049531 File Offset: 0x00047731
		// (set) Token: 0x060010D9 RID: 4313 RVA: 0x00049539 File Offset: 0x00047739
		[UxmlAttribute]
		public bool IsStatisticsVisible
		{
			get
			{
				return this.isStatisticsVisible;
			}
			set
			{
				if (this.isStatisticsVisible == value)
				{
					return;
				}
				this.isStatisticsVisible = value;
				this.Update();
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x00049552 File Offset: 0x00047752
		// (set) Token: 0x060010DB RID: 4315 RVA: 0x0004955A File Offset: 0x0004775A
		[UxmlAttribute]
		public int Subscriptions
		{
			get
			{
				return this.subscriptions;
			}
			set
			{
				if (this.subscriptions == value)
				{
					return;
				}
				this.subscriptions = value;
				this.Update();
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x00049573 File Offset: 0x00047773
		// (set) Token: 0x060010DD RID: 4317 RVA: 0x0004957B File Offset: 0x0004777B
		[UxmlAttribute]
		public int Upvotes
		{
			get
			{
				return this.upvotes;
			}
			set
			{
				if (this.upvotes == value)
				{
					return;
				}
				this.upvotes = value;
				this.Update();
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x00049594 File Offset: 0x00047794
		// (set) Token: 0x060010DF RID: 4319 RVA: 0x0004959C File Offset: 0x0004779C
		[UxmlAttribute]
		public int Downvotes
		{
			get
			{
				return this.downvotes;
			}
			set
			{
				if (this.downvotes == value)
				{
					return;
				}
				this.downvotes = value;
				this.Update();
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x000495B5 File Offset: 0x000477B5
		public Link Link
		{
			get
			{
				return this.link;
			}
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x000495BD File Offset: 0x000477BD
		public ModPreview()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			base.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnDetachFromPanel), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x000495F4 File Offset: 0x000477F4
		private void Update()
		{
			if (this.statistics != null)
			{
				this.statistics.style.display = (this.IsStatisticsVisible ? DisplayStyle.Flex : DisplayStyle.None);
			}
			if (this.subscriptionsLabel != null)
			{
				this.subscriptionsLabel.text = this.Subscriptions.ToString();
			}
			if (this.upvotesLabel != null)
			{
				this.upvotesLabel.text = this.Upvotes.ToString();
			}
			if (this.downvotesLabel != null)
			{
				this.downvotesLabel.text = this.Downvotes.ToString();
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x00049690 File Offset: 0x00047890
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.link = this.Query("Link", null);
			this.statistics = this.Query("Statistics", null);
			this.subscriptionsLabel = this.statistics.Query("Subscriptions", null).First().Query(null, null);
			this.upvotesLabel = this.statistics.Query("Upvotes", null).First().Query(null, null);
			this.downvotesLabel = this.statistics.Query("Downvotes", null).First().Query(null, null);
			this.Update();
			Utils.WhenAllActions(delegate
			{
				Action ready = this.Ready;
				if (ready == null)
				{
					return;
				}
				ready();
			}, new Action<Action>[]
			{
				delegate(Action a)
				{
					Link link = this.link;
					link.Ready = (Action)Delegate.Combine(link.Ready, a);
				}
			});
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x00002111 File Offset: 0x00000311
		private void OnDetachFromPanel(DetachFromPanelEvent e)
		{
		}

		// Token: 0x040009F2 RID: 2546
		private bool isStatisticsVisible = true;

		// Token: 0x040009F3 RID: 2547
		private int subscriptions;

		// Token: 0x040009F4 RID: 2548
		private int upvotes;

		// Token: 0x040009F5 RID: 2549
		private int downvotes;

		// Token: 0x040009F6 RID: 2550
		public Action Ready;

		// Token: 0x040009F7 RID: 2551
		private Link link;

		// Token: 0x040009F8 RID: 2552
		private VisualElement statistics;

		// Token: 0x040009F9 RID: 2553
		private Label subscriptionsLabel;

		// Token: 0x040009FA RID: 2554
		private Label upvotesLabel;

		// Token: 0x040009FB RID: 2555
		private Label downvotesLabel;

		// Token: 0x02000252 RID: 594
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x060010E7 RID: 4327 RVA: 0x000497A8 File Offset: 0x000479A8
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(ModPreview.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("IsStatisticsVisible", "is-statistics-visible", null, Array.Empty<string>()),
					new UxmlAttributeNames("Subscriptions", "subscriptions", null, Array.Empty<string>()),
					new UxmlAttributeNames("Upvotes", "upvotes", null, Array.Empty<string>()),
					new UxmlAttributeNames("Downvotes", "downvotes", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x060010E8 RID: 4328 RVA: 0x0004983B File Offset: 0x00047A3B
			public override object CreateInstance()
			{
				return new ModPreview();
			}

			// Token: 0x060010E9 RID: 4329 RVA: 0x00049844 File Offset: 0x00047A44
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				ModPreview modPreview = (ModPreview)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.IsStatisticsVisible_UxmlAttributeFlags))
				{
					modPreview.IsStatisticsVisible = this.IsStatisticsVisible;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Subscriptions_UxmlAttributeFlags))
				{
					modPreview.Subscriptions = this.Subscriptions;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Upvotes_UxmlAttributeFlags))
				{
					modPreview.Upvotes = this.Upvotes;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Downvotes_UxmlAttributeFlags))
				{
					modPreview.Downvotes = this.Downvotes;
				}
			}

			// Token: 0x040009FC RID: 2556
			[SerializeField]
			private bool IsStatisticsVisible;

			// Token: 0x040009FD RID: 2557
			[SerializeField]
			private int Subscriptions;

			// Token: 0x040009FE RID: 2558
			[SerializeField]
			private int Upvotes;

			// Token: 0x040009FF RID: 2559
			[SerializeField]
			private int Downvotes;

			// Token: 0x04000A00 RID: 2560
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags IsStatisticsVisible_UxmlAttributeFlags;

			// Token: 0x04000A01 RID: 2561
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Subscriptions_UxmlAttributeFlags;

			// Token: 0x04000A02 RID: 2562
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Upvotes_UxmlAttributeFlags;

			// Token: 0x04000A03 RID: 2563
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Downvotes_UxmlAttributeFlags;
		}
	}
}
