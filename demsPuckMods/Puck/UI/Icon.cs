using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x02000245 RID: 581
	[UxmlElement]
	public class Icon : VisualElement
	{
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x000486B5 File Offset: 0x000468B5
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x000486BD File Offset: 0x000468BD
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

		// Token: 0x0600108D RID: 4237 RVA: 0x000486DB File Offset: 0x000468DB
		public Icon()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.TrickleDown);
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x000486F6 File Offset: 0x000468F6
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.Update();
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x000486FE File Offset: 0x000468FE
		private void Update()
		{
			base.style.backgroundImage = this.Texture;
		}

		// Token: 0x040009C6 RID: 2502
		private StyleBackground texture;

		// Token: 0x02000246 RID: 582
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x06001090 RID: 4240 RVA: 0x00048711 File Offset: 0x00046911
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(Icon.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("Texture", "texture", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x06001091 RID: 4241 RVA: 0x00048745 File Offset: 0x00046945
			public override object CreateInstance()
			{
				return new Icon();
			}

			// Token: 0x06001092 RID: 4242 RVA: 0x0004874C File Offset: 0x0004694C
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				Icon icon = (Icon)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Texture_UxmlAttributeFlags))
				{
					icon.Texture = this.Texture;
				}
			}

			// Token: 0x040009C7 RID: 2503
			[SerializeField]
			private StyleBackground Texture;

			// Token: 0x040009C8 RID: 2504
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Texture_UxmlAttributeFlags;
		}
	}
}
