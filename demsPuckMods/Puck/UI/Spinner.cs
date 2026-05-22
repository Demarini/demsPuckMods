using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x02000256 RID: 598
	[UxmlElement]
	public class Spinner : VisualElement
	{
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x00049A4D File Offset: 0x00047C4D
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x00049A55 File Offset: 0x00047C55
		[UxmlAttribute]
		public float speed { get; set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x00049A5E File Offset: 0x00047C5E
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x00049A66 File Offset: 0x00047C66
		[UxmlAttribute]
		public SpinnerDirection direction { get; set; }

		// Token: 0x060010FA RID: 4346 RVA: 0x00049A6F File Offset: 0x00047C6F
		public Spinner()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			base.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnDetachFromPanel), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x00049A9D File Offset: 0x00047C9D
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.scheduledItem = base.schedule.Execute(new Action(this.OnScheduleUpdate)).Every(16L);
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x00049AC4 File Offset: 0x00047CC4
		private void OnDetachFromPanel(DetachFromPanelEvent e)
		{
			this.scheduledItem.Pause();
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x00049AD4 File Offset: 0x00047CD4
		private void OnScheduleUpdate()
		{
			base.style.rotate = new Rotate(base.style.rotate.value.angle.value + this.speed * (float)((this.direction == SpinnerDirection.Clockwise) ? 1 : -1));
		}

		// Token: 0x04000A11 RID: 2577
		private IVisualElementScheduledItem scheduledItem;

		// Token: 0x02000257 RID: 599
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x060010FE RID: 4350 RVA: 0x00049B34 File Offset: 0x00047D34
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
				UxmlDescriptionCache.RegisterType(typeof(Spinner.UxmlSerializedData), new UxmlAttributeNames[]
				{
					new UxmlAttributeNames("speed", "speed", null, Array.Empty<string>()),
					new UxmlAttributeNames("direction", "direction", null, Array.Empty<string>())
				}, false);
			}

			// Token: 0x060010FF RID: 4351 RVA: 0x00049B8F File Offset: 0x00047D8F
			public override object CreateInstance()
			{
				return new Spinner();
			}

			// Token: 0x06001100 RID: 4352 RVA: 0x00049B98 File Offset: 0x00047D98
			public override void Deserialize(object obj)
			{
				base.Deserialize(obj);
				Spinner spinner = (Spinner)obj;
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.speed_UxmlAttributeFlags))
				{
					spinner.speed = this.speed;
				}
				if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(this.direction_UxmlAttributeFlags))
				{
					spinner.direction = this.direction;
				}
			}

			// Token: 0x04000A12 RID: 2578
			[SerializeField]
			private float speed;

			// Token: 0x04000A13 RID: 2579
			[SerializeField]
			private SpinnerDirection direction;

			// Token: 0x04000A14 RID: 2580
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags speed_UxmlAttributeFlags;

			// Token: 0x04000A15 RID: 2581
			[SerializeField]
			[UxmlIgnore]
			[HideInInspector]
			private UnityEngine.UIElements.UxmlSerializedData.UxmlAttributeFlags direction_UxmlAttributeFlags;
		}
	}
}
