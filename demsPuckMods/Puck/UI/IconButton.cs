using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x02000247 RID: 583
	[UxmlElement]
	public class IconButton : Button
	{
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x00048780 File Offset: 0x00046980
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x00048788 File Offset: 0x00046988
		[UxmlAttribute]
		public StyleBackground Texture
		{
			get
			{
				return this.texture;
			}
			set
			{
				if (this.texture == value)
				{
					return;
				}
				this.texture = value;
				this.Update();
			}
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x000487A6 File Offset: 0x000469A6
		public IconButton()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.TrickleDown);
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x000487C1 File Offset: 0x000469C1
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.icon = this.Query(null, null);
			this.Update();
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x000487DC File Offset: 0x000469DC
		private void Update()
		{
			if (this.icon != null)
			{
				this.icon.Texture = this.Texture;
			}
		}

		// Token: 0x040009C9 RID: 2505
		private StyleBackground texture;

		// Token: 0x040009CA RID: 2506
		private Icon icon;

		// Token: 0x02000248 RID: 584
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : Button.UxmlSerializedData
		{
			// Token: 0x06001099 RID: 4249 RVA: 0x000487F7 File Offset: 0x000469F7
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(IconButton.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("Texture", "texture", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x0600109A RID: 4250 RVA: 0x0004882B File Offset: 0x00046A2B
			public override object CreateInstance()
			{
				return new IconButton();
			}

			// Token: 0x0600109B RID: 4251 RVA: 0x00048834 File Offset: 0x00046A34
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				IconButton iconButton = (IconButton)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Texture_UxmlAttributeFlags))
				{
					iconButton.Texture = this.Texture;
				}
			}

			// Token: 0x040009CB RID: 2507
			[SerializeField]
			private StyleBackground Texture;

			// Token: 0x040009CC RID: 2508
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Texture_UxmlAttributeFlags;
		}
	}
}
