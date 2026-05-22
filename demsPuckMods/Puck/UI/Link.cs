using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x0200024B RID: 587
	[UxmlElement]
	public class Link : VisualElement
	{
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x00048CA2 File Offset: 0x00046EA2
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x00048CAA File Offset: 0x00046EAA
		[UxmlAttribute]
		public string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				if (this.text == value)
				{
					return;
				}
				this.text = value;
				this.Update();
			}
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x00048CC8 File Offset: 0x00046EC8
		public Link()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			base.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnDetachFromPanel), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x00048CF6 File Offset: 0x00046EF6
		private void Update()
		{
			if (this.textLabel != null)
			{
				this.textLabel.text = "<a><u>" + this.Text + "</u></a>";
			}
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x00048D20 File Offset: 0x00046F20
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.textLabel = this.Query("TextLabel", null);
			if (this.textLabel != null)
			{
				this.textLabel.RegisterCallback<ClickEvent>(new EventCallback<ClickEvent>(this.OnTextLabelClicked), TrickleDown.NoTrickleDown);
			}
			this.Update();
			Action ready = this.Ready;
			if (ready == null)
			{
				return;
			}
			ready();
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x00048D7A File Offset: 0x00046F7A
		private void OnDetachFromPanel(DetachFromPanelEvent e)
		{
			if (this.textLabel != null)
			{
				this.textLabel.UnregisterCallback<ClickEvent>(new EventCallback<ClickEvent>(this.OnTextLabelClicked), TrickleDown.NoTrickleDown);
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x00048D9C File Offset: 0x00046F9C
		private void OnTextLabelClicked(ClickEvent e)
		{
			Action clicked = this.Clicked;
			if (clicked == null)
			{
				return;
			}
			clicked();
		}

		// Token: 0x040009DC RID: 2524
		private string text;

		// Token: 0x040009DD RID: 2525
		public Action Ready;

		// Token: 0x040009DE RID: 2526
		public Action Clicked;

		// Token: 0x040009DF RID: 2527
		private Label textLabel;

		// Token: 0x0200024C RID: 588
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x060010B8 RID: 4280 RVA: 0x00048DAE File Offset: 0x00046FAE
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(Link.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("Text", "text", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x060010B9 RID: 4281 RVA: 0x00048DE2 File Offset: 0x00046FE2
			public override object CreateInstance()
			{
				return new Link();
			}

			// Token: 0x060010BA RID: 4282 RVA: 0x00048DEC File Offset: 0x00046FEC
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				Link link = (Link)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Text_UxmlAttributeFlags))
				{
					link.Text = this.Text;
				}
			}

			// Token: 0x040009E0 RID: 2528
			[SerializeField]
			private string Text;

			// Token: 0x040009E1 RID: 2529
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Text_UxmlAttributeFlags;
		}
	}
}
