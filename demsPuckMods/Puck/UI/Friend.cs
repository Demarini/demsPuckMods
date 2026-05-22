using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x02000243 RID: 579
	[UxmlElement]
	public class Friend : VisualElement
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x000484E2 File Offset: 0x000466E2
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x000484EA File Offset: 0x000466EA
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

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x00048508 File Offset: 0x00046708
		// (set) Token: 0x06001080 RID: 4224 RVA: 0x00048510 File Offset: 0x00046710
		[UxmlAttribute]
		public Texture2D Texture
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

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x0004852E File Offset: 0x0004672E
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x00048536 File Offset: 0x00046736
		public User User { get; private set; }

		// Token: 0x06001083 RID: 4227 RVA: 0x0004853F File Offset: 0x0004673F
		public Friend()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.TrickleDown);
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0004855C File Offset: 0x0004675C
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.User = this.Query("User", null);
			this.inviteIconButton = this.Query("InviteIconButtonContainer", null).First().Query(null, null);
			this.inviteIconButton.clicked += this.OnClickInviteButton;
			this.Update();
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x000485C3 File Offset: 0x000467C3
		private void OnClickInviteButton()
		{
			Action inviteButtonClicked = this.InviteButtonClicked;
			if (inviteButtonClicked == null)
			{
				return;
			}
			inviteButtonClicked();
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x000485D5 File Offset: 0x000467D5
		private void Update()
		{
			if (this.User != null)
			{
				this.User.AvatarTexture = this.Texture;
				this.User.Username = this.Username;
			}
		}

		// Token: 0x040009BD RID: 2493
		private string username;

		// Token: 0x040009BE RID: 2494
		private Texture2D texture;

		// Token: 0x040009C0 RID: 2496
		public Action InviteButtonClicked;

		// Token: 0x040009C1 RID: 2497
		private IconButton inviteIconButton;

		// Token: 0x02000244 RID: 580
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x06001087 RID: 4231 RVA: 0x00048604 File Offset: 0x00046804
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(Friend.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("Username", "username", null, Array.Empty<string>()),
					new UxmlAttributeNames("Texture", "texture", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x06001088 RID: 4232 RVA: 0x0004865F File Offset: 0x0004685F
			public override object CreateInstance()
			{
				return new Friend();
			}

			// Token: 0x06001089 RID: 4233 RVA: 0x00048668 File Offset: 0x00046868
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				Friend friend = (Friend)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Username_UxmlAttributeFlags))
				{
					friend.Username = this.Username;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Texture_UxmlAttributeFlags))
				{
					friend.Texture = this.Texture;
				}
			}

			// Token: 0x040009C2 RID: 2498
			[SerializeField]
			private Texture2D Texture;

			// Token: 0x040009C3 RID: 2499
			[SerializeField]
			private string Username;

			// Token: 0x040009C4 RID: 2500
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Texture_UxmlAttributeFlags;

			// Token: 0x040009C5 RID: 2501
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Username_UxmlAttributeFlags;
		}
	}
}
