using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x02000253 RID: 595
	[UxmlElement]
	public class PlayButton : Button
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x000498C3 File Offset: 0x00047AC3
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x000498CB File Offset: 0x00047ACB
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
				base.text = null;
				this.text = value;
				this.Update();
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x000498F0 File Offset: 0x00047AF0
		// (set) Token: 0x060010EE RID: 4334 RVA: 0x000498F8 File Offset: 0x00047AF8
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

		// Token: 0x060010EF RID: 4335 RVA: 0x00049916 File Offset: 0x00047B16
		public PlayButton()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.TrickleDown);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x00049931 File Offset: 0x00047B31
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.textLabel = this.Query("TextLabel", null);
			this.descriptionLabel = this.Query("DescriptionLabel", null);
			this.Update();
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x00049967 File Offset: 0x00047B67
		private void Update()
		{
			if (this.textLabel != null)
			{
				this.textLabel.text = this.Text;
			}
			if (this.descriptionLabel != null)
			{
				this.descriptionLabel.text = this.Description;
			}
		}

		// Token: 0x04000A04 RID: 2564
		private new string text;

		// Token: 0x04000A05 RID: 2565
		private string description;

		// Token: 0x04000A06 RID: 2566
		private Label textLabel;

		// Token: 0x04000A07 RID: 2567
		private Label descriptionLabel;

		// Token: 0x02000254 RID: 596
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : Button.UxmlSerializedData
		{
			// Token: 0x060010F2 RID: 4338 RVA: 0x0004999C File Offset: 0x00047B9C
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(PlayButton.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("Text", "text", null, Array.Empty<string>()),
					new UxmlAttributeNames("Description", "description", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x060010F3 RID: 4339 RVA: 0x000499F7 File Offset: 0x00047BF7
			public override object CreateInstance()
			{
				return new PlayButton();
			}

			// Token: 0x060010F4 RID: 4340 RVA: 0x00049A00 File Offset: 0x00047C00
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				PlayButton playButton = (PlayButton)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Text_UxmlAttributeFlags))
				{
					playButton.Text = this.Text;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Description_UxmlAttributeFlags))
				{
					playButton.Description = this.Description;
				}
			}

			// Token: 0x04000A08 RID: 2568
			[SerializeField]
			private string Text;

			// Token: 0x04000A09 RID: 2569
			[SerializeField]
			private string Description;

			// Token: 0x04000A0A RID: 2570
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Text_UxmlAttributeFlags;

			// Token: 0x04000A0B RID: 2571
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Description_UxmlAttributeFlags;
		}
	}
}
