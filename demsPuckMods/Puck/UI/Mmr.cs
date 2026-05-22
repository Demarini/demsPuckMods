using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x0200024D RID: 589
	[UxmlElement]
	public class Mmr : VisualElement
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x00048E20 File Offset: 0x00047020
		// (set) Token: 0x060010BD RID: 4285 RVA: 0x00048E28 File Offset: 0x00047028
		public int? CurrentValue
		{
			get
			{
				return this.currentValue;
			}
			set
			{
				int? num = this.currentValue;
				int? num2 = value;
				if (num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null))
				{
					return;
				}
				this.currentValue = value;
				this.Update();
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x00048E6F File Offset: 0x0004706F
		// (set) Token: 0x060010BF RID: 4287 RVA: 0x00048E78 File Offset: 0x00047078
		public int? TargetValue
		{
			get
			{
				return this.targetValue;
			}
			set
			{
				int? num = this.targetValue;
				int? num2 = value;
				if (num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null))
				{
					return;
				}
				this.targetValue = value;
				this.StartCurrentValueTransition();
			}
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x00048EBF File Offset: 0x000470BF
		public Mmr()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.TrickleDown);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x00048EDA File Offset: 0x000470DA
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.valueLabel = this.Query("ValueLabel", null);
			this.remainderLabel = this.Query("RemainderLabel", null);
			this.Update();
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x00048F10 File Offset: 0x00047110
		private static Color HexColor(string hex)
		{
			Color result;
			ColorUtility.TryParseHtmlString(hex, out result);
			return result;
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x00048F28 File Offset: 0x00047128
		private void StartCurrentValueTransition()
		{
			if (this.TargetValue == null)
			{
				return;
			}
			if (this.CurrentValue == null)
			{
				this.CurrentValue = this.TargetValue;
				return;
			}
			Tween tween = this.transitionTween;
			if (tween != null)
			{
				tween.Kill(false);
			}
			this.transitionTween = DOVirtual.Int(this.CurrentValue.Value, this.TargetValue.Value, 3f, delegate(int value)
			{
				this.CurrentValue = new int?(value);
			}).SetEase(Ease.OutCubic);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00048FB4 File Offset: 0x000471B4
		private void Update()
		{
			if (this.CurrentValue == null)
			{
				base.style.display = DisplayStyle.None;
				return;
			}
			base.style.display = DisplayStyle.Flex;
			IStyle style = base.style;
			int? num = this.CurrentValue;
			Color v;
			if (num != null)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault < 1500)
				{
					if (valueOrDefault < 1000)
					{
						v = Mmr.HexColor("#444751");
						goto IL_E3;
					}
					if (valueOrDefault >= 1250)
					{
						v = Mmr.HexColor("#112061");
						goto IL_E3;
					}
					v = Mmr.HexColor("#2b425a");
					goto IL_E3;
				}
				else if (valueOrDefault < 2000)
				{
					if (valueOrDefault >= 1750)
					{
						v = Mmr.HexColor("#5a005e");
						goto IL_E3;
					}
					v = Mmr.HexColor("#481a60");
					goto IL_E3;
				}
				else if (valueOrDefault < 2250)
				{
					v = Mmr.HexColor("#610809");
					goto IL_E3;
				}
			}
			v = Mmr.HexColor("#625000");
			IL_E3:
			style.unityBackgroundImageTintColor = v;
			if (this.valueLabel != null)
			{
				this.valueLabel.text = this.CurrentValue.ToString();
				IStyle style2 = this.valueLabel.style;
				num = this.CurrentValue;
				if (num != null)
				{
					int valueOrDefault = num.GetValueOrDefault();
					if (valueOrDefault < 1500)
					{
						if (valueOrDefault < 1000)
						{
							v = Mmr.HexColor("#cbd2e2");
							goto IL_1CD;
						}
						if (valueOrDefault >= 1250)
						{
							v = Mmr.HexColor("#4364ff");
							goto IL_1CD;
						}
						v = Mmr.HexColor("#81b6eb");
						goto IL_1CD;
					}
					else if (valueOrDefault < 2000)
					{
						if (valueOrDefault >= 1750)
						{
							v = Mmr.HexColor("#ea02fb");
							goto IL_1CD;
						}
						v = Mmr.HexColor("#c16bff");
						goto IL_1CD;
					}
					else if (valueOrDefault < 2250)
					{
						v = Mmr.HexColor("#f93034");
						goto IL_1CD;
					}
				}
				v = Mmr.HexColor("#f5dc0c");
				IL_1CD:
				style2.color = v;
			}
			if (this.remainderLabel != null)
			{
				num = this.TargetValue;
				int? num2 = this.CurrentValue;
				bool flag = num.GetValueOrDefault() > num2.GetValueOrDefault() & (num != null & num2 != null);
				num2 = this.CurrentValue;
				num = this.TargetValue;
				bool flag2 = !(num2.GetValueOrDefault() == num.GetValueOrDefault() & num2 != null == (num != null));
				this.remainderLabel.style.display = (flag2 ? DisplayStyle.Flex : DisplayStyle.None);
				this.remainderLabel.text = (flag ? string.Format("+{0}", this.TargetValue - this.CurrentValue) : string.Format("{0}", this.TargetValue - this.CurrentValue));
			}
		}

		// Token: 0x040009E2 RID: 2530
		private int? currentValue;

		// Token: 0x040009E3 RID: 2531
		private int? targetValue;

		// Token: 0x040009E4 RID: 2532
		private Tween transitionTween;

		// Token: 0x040009E5 RID: 2533
		private Label valueLabel;

		// Token: 0x040009E6 RID: 2534
		private Label remainderLabel;

		// Token: 0x0200024E RID: 590
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x060010C6 RID: 4294 RVA: 0x000492E2 File Offset: 0x000474E2
			public override object CreateInstance()
			{
				return new Mmr();
			}
		}
	}
}
