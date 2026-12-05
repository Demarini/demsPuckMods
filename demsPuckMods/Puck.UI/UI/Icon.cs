using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Icon : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private StyleBackground Texture;

		[SerializeField]
		private bool PreserveAspect;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Texture_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags PreserveAspect_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("Texture", "texture", null),
				new UxmlAttributeNames("PreserveAspect", "preserve-aspect", null)
			});
		}

		public override object CreateInstance()
		{
			return new Icon();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Icon icon = (Icon)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Texture_UxmlAttributeFlags))
			{
				icon.Texture = Texture;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(PreserveAspect_UxmlAttributeFlags))
			{
				icon.PreserveAspect = PreserveAspect;
			}
		}
	}

	private StyleBackground texture;

	private bool preserveAspect;

	[UxmlAttribute]
	public StyleBackground Texture
	{
		get
		{
			return texture;
		}
		set
		{
			SetAndUpdate(ref texture, value);
		}
	}

	[UxmlAttribute]
	public bool PreserveAspect
	{
		get
		{
			return preserveAspect;
		}
		set
		{
			SetAndUpdate(ref preserveAspect, value);
		}
	}

	public Icon()
	{
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel, TrickleDown.TrickleDown);
	}

	private void OnAttachToPanel(AttachToPanelEvent e)
	{
		Update();
	}

	private void SetAndUpdate<T>(ref T field, T value)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			Update();
		}
	}

	private void Update()
	{
		base.style.backgroundImage = Texture;
		UpdateAspectRatio();
	}

	private void UpdateAspectRatio()
	{
		float num = (PreserveAspect ? CalculateTextureAspect() : 0f);
		if (num <= 0f)
		{
			base.style.aspectRatio = StyleKeyword.Null;
		}
		else
		{
			base.style.aspectRatio = new Ratio(num);
		}
	}

	private float CalculateTextureAspect()
	{
		Background value = Texture.value;
		if (value.vectorImage != null)
		{
			return value.vectorImage.width / value.vectorImage.height;
		}
		if (value.sprite != null)
		{
			return value.sprite.rect.width / value.sprite.rect.height;
		}
		if (value.texture != null)
		{
			return (float)value.texture.width / (float)value.texture.height;
		}
		if (value.renderTexture != null)
		{
			return (float)value.renderTexture.width / (float)value.renderTexture.height;
		}
		return 0f;
	}
}
