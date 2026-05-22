using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x02000258 RID: 600
	[UxmlElement]
	public class User : VisualElement
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x00049BE5 File Offset: 0x00047DE5
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x00049BED File Offset: 0x00047DED
		[UxmlAttribute]
		public string Username
		{
			get
			{
				return this.username;
			}
			set
			{
				if (this.username == value)
				{
					return;
				}
				this.username = value;
				this.Update();
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x00049C0B File Offset: 0x00047E0B
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x00049C13 File Offset: 0x00047E13
		[UxmlAttribute]
		public Texture2D AvatarTexture
		{
			get
			{
				return this.avatarTexture;
			}
			set
			{
				if (this.avatarTexture == value)
				{
					return;
				}
				this.avatarTexture = value;
				this.Update();
			}
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00049C31 File Offset: 0x00047E31
		public User()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.TrickleDown);
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00049C4C File Offset: 0x00047E4C
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.avatarIcon = this.Query("AvatarIconContainer", null).First().Query(null, null);
			this.usernameLabel = this.Query("UsernameLabel", null);
			this.Update();
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x00049C9C File Offset: 0x00047E9C
		private void Update()
		{
			if (this.usernameLabel != null)
			{
				this.usernameLabel.text = this.Username;
			}
			if (this.avatarIcon != null)
			{
				this.avatarIcon.Texture = this.AvatarTexture;
			}
		}

		// Token: 0x04000A16 RID: 2582
		private string username;

		// Token: 0x04000A17 RID: 2583
		private Texture2D avatarTexture;

		// Token: 0x04000A18 RID: 2584
		private Icon avatarIcon;

		// Token: 0x04000A19 RID: 2585
		private Label usernameLabel;

		// Token: 0x02000259 RID: 601
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x06001109 RID: 4361 RVA: 0x00049CD8 File Offset: 0x00047ED8
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(User.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("Username", "username", null, Array.Empty<string>()),
					new UxmlAttributeNames("AvatarTexture", "avatar-texture", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x0600110A RID: 4362 RVA: 0x00049D33 File Offset: 0x00047F33
			public override object CreateInstance()
			{
				return new User();
			}

			// Token: 0x0600110B RID: 4363 RVA: 0x00049D3C File Offset: 0x00047F3C
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				User user = (User)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Username_UxmlAttributeFlags))
				{
					user.Username = this.Username;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.AvatarTexture_UxmlAttributeFlags))
				{
					user.AvatarTexture = this.AvatarTexture;
				}
			}

			// Token: 0x04000A1A RID: 2586
			[SerializeField]
			private Texture2D AvatarTexture;

			// Token: 0x04000A1B RID: 2587
			[SerializeField]
			private string Username;

			// Token: 0x04000A1C RID: 2588
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags AvatarTexture_UxmlAttributeFlags;

			// Token: 0x04000A1D RID: 2589
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Username_UxmlAttributeFlags;
		}
	}
}
