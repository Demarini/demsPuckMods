using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x02000249 RID: 585
	[UxmlElement]
	public class KeyBindField : VisualElement
	{
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x00048870 File Offset: 0x00046A70
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x00048878 File Offset: 0x00046A78
		[UxmlAttribute]
		public KeyBindInteractionType InteractionType
		{
			get
			{
				return this.interactionType;
			}
			set
			{
				if (this.interactionType == value)
				{
					return;
				}
				this.interactionType = value;
				this.OnInteractionTypeChanged();
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x00048891 File Offset: 0x00046A91
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x00048899 File Offset: 0x00046A99
		[UxmlAttribute]
		public string Label
		{
			get
			{
				return this.label;
			}
			set
			{
				if (this.label == value)
				{
					return;
				}
				this.label = value;
				this.OnLabelChanged();
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x000488B7 File Offset: 0x00046AB7
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x000488BF File Offset: 0x00046ABF
		[UxmlAttribute]
		public string Path
		{
			get
			{
				return this.path;
			}
			set
			{
				if (this.path == value)
				{
					return;
				}
				this.path = value;
				this.OnPathChanged();
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x000488DD File Offset: 0x00046ADD
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x000488E5 File Offset: 0x00046AE5
		public KeyBindInteraction Interaction
		{
			get
			{
				return this.interaction;
			}
			set
			{
				if (this.interaction == value)
				{
					return;
				}
				this.interaction = value;
				this.OnInteractionChanged();
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x000488FE File Offset: 0x00046AFE
		public KeyBindField()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.TrickleDown);
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0004891C File Offset: 0x00046B1C
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.nameLabel = this.Query("NameLabel", null).First();
			this.pathTextField = this.Query("PathTextField", null).First();
			this.pathTextField.RegisterCallback<ClickEvent>(new EventCallback<ClickEvent>(this.OnPathTextFieldClicked), TrickleDown.NoTrickleDown);
			this.interactionDropdownField = this.Query("InteractionDropdownField", null).First();
			this.interactionDropdownField.RegisterValueChangedCallback(new EventCallback<ChangeEvent<string>>(this.OnInteractionDropdownFieldValueChanged));
			this.OnLabelChanged();
			this.OnPathChanged();
			this.OnInteractionTypeChanged();
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x000489BC File Offset: 0x00046BBC
		private void OnInteractionTypeChanged()
		{
			if (this.interactionDropdownField == null)
			{
				return;
			}
			KeyBindInteractionType keyBindInteractionType = this.InteractionType;
			if (keyBindInteractionType == KeyBindInteractionType.Press)
			{
				this.interactionDropdownField.choices = new List<string>
				{
					"PRESS",
					"RELEASE",
					"DOUBLE PRESS",
					"HOLD"
				};
				this.interactionDropdownField.index = 0;
				return;
			}
			if (keyBindInteractionType != KeyBindInteractionType.Hold)
			{
				return;
			}
			this.interactionDropdownField.choices = new List<string>
			{
				"CONTINUOUS",
				"TOGGLE"
			};
			this.interactionDropdownField.index = 0;
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x00048A5C File Offset: 0x00046C5C
		private void OnLabelChanged()
		{
			if (this.nameLabel == null)
			{
				return;
			}
			this.nameLabel.text = this.label;
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00048A78 File Offset: 0x00046C78
		private void OnPathChanged()
		{
			if (this.pathTextField == null)
			{
				return;
			}
			this.pathTextField.value = this.path;
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x00048A94 File Offset: 0x00046C94
		private void OnInteractionChanged()
		{
			if (this.interactionDropdownField == null)
			{
				return;
			}
			string value;
			switch (this.interaction)
			{
			case KeyBindInteraction.Release:
				value = "RELEASE";
				goto IL_63;
			case KeyBindInteraction.DoublePress:
				value = "DOUBLE PRESS";
				goto IL_63;
			case KeyBindInteraction.Hold:
				value = "HOLD";
				goto IL_63;
			case KeyBindInteraction.Toggle:
				value = "TOGGLE";
				goto IL_63;
			}
			value = ((this.InteractionType == KeyBindInteractionType.Press) ? "PRESS" : "CONTINUOUS");
			IL_63:
			this.interactionDropdownField.value = value;
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x00048B10 File Offset: 0x00046D10
		private void OnPathTextFieldClicked(ClickEvent clickEvent)
		{
			Action click = this.Click;
			if (click == null)
			{
				return;
			}
			click();
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x00048B24 File Offset: 0x00046D24
		private void OnInteractionDropdownFieldValueChanged(ChangeEvent<string> changeEvent)
		{
			string newValue = changeEvent.newValue;
			if (!(newValue == "RELEASE"))
			{
				if (!(newValue == "DOUBLE PRESS"))
				{
					if (!(newValue == "HOLD"))
					{
						if (!(newValue == "TOGGLE"))
						{
							this.interaction = ((this.InteractionType == KeyBindInteractionType.Press) ? KeyBindInteraction.Press : KeyBindInteraction.Continuous);
						}
						else
						{
							this.interaction = KeyBindInteraction.Toggle;
						}
					}
					else
					{
						this.interaction = KeyBindInteraction.Hold;
					}
				}
				else
				{
					this.interaction = KeyBindInteraction.DoublePress;
				}
			}
			else
			{
				this.interaction = KeyBindInteraction.Release;
			}
			Action<KeyBindInteraction> interactionChange = this.InteractionChange;
			if (interactionChange == null)
			{
				return;
			}
			interactionChange(this.interaction);
		}

		// Token: 0x040009CD RID: 2509
		private KeyBindInteractionType interactionType;

		// Token: 0x040009CE RID: 2510
		private string label;

		// Token: 0x040009CF RID: 2511
		private string path;

		// Token: 0x040009D0 RID: 2512
		private KeyBindInteraction interaction;

		// Token: 0x040009D1 RID: 2513
		public Action Click;

		// Token: 0x040009D2 RID: 2514
		public Action<KeyBindInteraction> InteractionChange;

		// Token: 0x040009D3 RID: 2515
		private Label nameLabel;

		// Token: 0x040009D4 RID: 2516
		private TextField pathTextField;

		// Token: 0x040009D5 RID: 2517
		private DropdownField interactionDropdownField;

		// Token: 0x0200024A RID: 586
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x060010AD RID: 4269 RVA: 0x00048BBC File Offset: 0x00046DBC
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(KeyBindField.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("InteractionType", "interaction-type", null, Array.Empty<string>()),
					new UxmlAttributeNames("Label", "label", null, Array.Empty<string>()),
					new UxmlAttributeNames("Path", "path", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x060010AE RID: 4270 RVA: 0x00048C33 File Offset: 0x00046E33
			public override object CreateInstance()
			{
				return new KeyBindField();
			}

			// Token: 0x060010AF RID: 4271 RVA: 0x00048C3C File Offset: 0x00046E3C
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				KeyBindField keyBindField = (KeyBindField)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.InteractionType_UxmlAttributeFlags))
				{
					keyBindField.InteractionType = this.InteractionType;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Label_UxmlAttributeFlags))
				{
					keyBindField.Label = this.Label;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.Path_UxmlAttributeFlags))
				{
					keyBindField.Path = this.Path;
				}
			}

			// Token: 0x040009D6 RID: 2518
			[SerializeField]
			private KeyBindInteractionType InteractionType;

			// Token: 0x040009D7 RID: 2519
			[SerializeField]
			private string Label;

			// Token: 0x040009D8 RID: 2520
			[SerializeField]
			private string Path;

			// Token: 0x040009D9 RID: 2521
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags InteractionType_UxmlAttributeFlags;

			// Token: 0x040009DA RID: 2522
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Label_UxmlAttributeFlags;

			// Token: 0x040009DB RID: 2523
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags Path_UxmlAttributeFlags;
		}
	}
}
