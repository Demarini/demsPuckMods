using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x0200024F RID: 591
	[UxmlElement]
	public class Mod : VisualElement
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x000492E9 File Offset: 0x000474E9
		// (set) Token: 0x060010C9 RID: 4297 RVA: 0x000492F1 File Offset: 0x000474F1
		[UxmlAttribute]
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				if (this.description == value)
				{
					return;
				}
				this.description = value;
				this.Update();
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0004930F File Offset: 0x0004750F
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x00049317 File Offset: 0x00047517
		[UxmlAttribute]
		public StyleBackground PreviewTexture
		{
			get
			{
				return this.previewTexture;
			}
			set
			{
				if (this.previewTexture == value)
				{
					return;
				}
				this.previewTexture = value;
				this.Update();
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x00049335 File Offset: 0x00047535
		public Toggle Toggle
		{
			get
			{
				return this.toggle;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0004933D File Offset: 0x0004753D
		public ModPreview ModPreview
		{
			get
			{
				return this.modPreview;
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x00049345 File Offset: 0x00047545
		public Mod()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			base.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnDetachFromPanel), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x00049374 File Offset: 0x00047574
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.descriptionLabel = this.Query("DescriptionLabel", null);
			this.previewVisualElement = this.Query("Preview", null);
			this.toggle = this.Query(null, null);
			this.modPreview = this.Query("ModPreviewContainer", null).First().Query(null, null);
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
					ModPreview modPreview = this.modPreview;
					modPreview.Ready = (Action)Delegate.Combine(modPreview.Ready, a);
				}
			});
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x00002111 File Offset: 0x00000311
		private void OnDetachFromPanel(DetachFromPanelEvent e)
		{
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x00049414 File Offset: 0x00047614
		private void Update()
		{
			if (this.descriptionLabel != null)
			{
				this.descriptionLabel.text = this.Description;
			}
			if (this.previewVisualElement != null)
			{
				this.previewVisualElement.style.backgroundImage = this.PreviewTexture;
			}
		}

		// Token: 0x040009E7 RID: 2535
		private string description;

		// Token: 0x040009E8 RID: 2536
		private StyleBackground previewTexture;

		// Token: 0x040009E9 RID: 2537
		public Action Ready;

		// Token: 0x040009EA RID: 2538
		private VisualElement previewVisualElement;

		// Token: 0x040009EB RID: 2539
		private Label descriptionLabel;

		// Token: 0x040009EC RID: 2540
		private Toggle toggle;

		// Token: 0x040009ED RID: 2541
		private ModPreview modPreview;

		// Token: 0x02000250 RID: 592
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x060010D4 RID: 4308 RVA: 0x00049480 File Offset: 0x00047680
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(Mod.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("Description", "description", null, Array.Empty<string>()),
					new UxmlAttributeNames("PreviewTexture", "preview-texture", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x060010D5 RID: 4309 RVA: 0x000494DB File Offset: 0x000476DB
			public override object CreateInstance()
			{
				return new Mod();
			}

			// Token: 0x060010D6 RID: 4310 RVA: 0x000494E4 File Offset: 0x000476E4
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				Mod mod = (Mod)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Description_UxmlAttributeFlags))
				{
					mod.Description = this.Description;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.PreviewTexture_UxmlAttributeFlags))
				{
					mod.PreviewTexture = this.PreviewTexture;
				}
			}

			// Token: 0x040009EE RID: 2542
			[SerializeField]
			private string Description;

			// Token: 0x040009EF RID: 2543
			[SerializeField]
			private StyleBackground PreviewTexture;

			// Token: 0x040009F0 RID: 2544
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Description_UxmlAttributeFlags;

			// Token: 0x040009F1 RID: 2545
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags PreviewTexture_UxmlAttributeFlags;
		}
	}
}
