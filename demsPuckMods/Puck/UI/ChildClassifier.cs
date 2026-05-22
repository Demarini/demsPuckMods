using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

namespace UI
{
	// Token: 0x0200023F RID: 575
	[UxmlElement]
	public class ChildClassifier : VisualElement
	{
		// Token: 0x06001067 RID: 4199 RVA: 0x000481CC File Offset: 0x000463CC
		public ChildClassifier()
		{
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			base.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnDetachFromPanel), TrickleDown.NoTrickleDown);
			base.RegisterCallback<ChildAddedEvent>(new EventCallback<ChildAddedEvent>(this.OnChildAdded), TrickleDown.NoTrickleDown);
			base.RegisterCallback<BeforeChildRemovedEvent>(new EventCallback<BeforeChildRemovedEvent>(this.OnBeforeChildRemoved), TrickleDown.NoTrickleDown);
			base.RegisterCallback<HierarchyChangedEvent>(new EventCallback<HierarchyChangedEvent>(this.OnHierarchyChanged), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0004823E File Offset: 0x0004643E
		private List<VisualElement> GetChildren()
		{
			return base.Children().ToList<VisualElement>();
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0004824B File Offset: 0x0004644B
		private List<VisualElement> GetVisibleChildren()
		{
			return base.Children().ToList<VisualElement>().FindAll((VisualElement child) => child.resolvedStyle.display == DisplayStyle.Flex);
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0004827C File Offset: 0x0004647C
		private void SetFirstChild(VisualElement child)
		{
			if (this.firstChild != null)
			{
				this.DisposeChild(this.firstChild);
			}
			this.firstChild = child;
			this.firstChild.EnableInClassList("firstChild", true);
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x000482AA File Offset: 0x000464AA
		private void SetLastChild(VisualElement child)
		{
			if (this.lastChild != null)
			{
				this.DisposeChild(this.lastChild);
			}
			this.lastChild = child;
			this.lastChild.EnableInClassList("lastChild", true);
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x000482D8 File Offset: 0x000464D8
		private void SetChildClasses(List<VisualElement> children)
		{
			if (children.Count == 0)
			{
				return;
			}
			if (children.Count == 1)
			{
				this.SetLastChild(children[0]);
				return;
			}
			this.SetFirstChild(children[0]);
			this.SetLastChild(children[children.Count - 1]);
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x00048326 File Offset: 0x00046526
		private void DisposeChild(VisualElement child)
		{
			child.EnableInClassList("firstChild", false);
			child.EnableInClassList("lastChild", false);
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x00048340 File Offset: 0x00046540
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.GetChildren().ForEach(delegate(VisualElement child)
			{
				child.RegisterCallback<RenderingToggledEvent>(new EventCallback<RenderingToggledEvent>(this.OnChildRenderingToggled), TrickleDown.NoTrickleDown);
			});
			List<VisualElement> visibleChildren = this.GetVisibleChildren();
			this.SetChildClasses(visibleChildren);
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00048372 File Offset: 0x00046572
		private void OnDetachFromPanel(DetachFromPanelEvent e)
		{
			this.GetChildren().ForEach(delegate(VisualElement child)
			{
				child.UnregisterCallback<RenderingToggledEvent>(new EventCallback<RenderingToggledEvent>(this.OnChildRenderingToggled), TrickleDown.NoTrickleDown);
			});
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x0004838C File Offset: 0x0004658C
		private void OnChildAdded(ChildAddedEvent e)
		{
			int index = e.index;
			e.child.RegisterCallback<RenderingToggledEvent>(new EventCallback<RenderingToggledEvent>(this.OnChildRenderingToggled), TrickleDown.NoTrickleDown);
			List<VisualElement> visibleChildren = this.GetVisibleChildren();
			if (index == 0 || index == visibleChildren.Count - 1)
			{
				this.SetChildClasses(visibleChildren);
			}
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x000483D4 File Offset: 0x000465D4
		private void OnBeforeChildRemoved(BeforeChildRemovedEvent e)
		{
			int index = e.index;
			VisualElement child = e.child;
			child.UnregisterCallback<RenderingToggledEvent>(new EventCallback<RenderingToggledEvent>(this.OnChildRenderingToggled), TrickleDown.NoTrickleDown);
			List<VisualElement> visibleChildren = this.GetVisibleChildren();
			if (index == 0 || index == visibleChildren.Count - 1)
			{
				List<VisualElement> childClasses = this.GetVisibleChildren().FindAll((VisualElement c) => c != child);
				this.SetChildClasses(childClasses);
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x00048448 File Offset: 0x00046648
		private void OnHierarchyChanged(HierarchyChangedEvent e)
		{
			List<VisualElement> visibleChildren = this.GetVisibleChildren();
			this.SetChildClasses(visibleChildren);
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x00048464 File Offset: 0x00046664
		private void OnChildRenderingToggled(RenderingToggledEvent e)
		{
			List<VisualElement> visibleChildren = this.GetVisibleChildren();
			this.SetChildClasses(visibleChildren);
		}

		// Token: 0x040009B8 RID: 2488
		private VisualElement firstChild;

		// Token: 0x040009B9 RID: 2489
		private VisualElement lastChild;

		// Token: 0x02000240 RID: 576
		[CompilerGenerated]
		[Serializable]
		public new class UxmlSerializedData : VisualElement.UxmlSerializedData
		{
			// Token: 0x06001076 RID: 4214 RVA: 0x000484A9 File Offset: 0x000466A9
			public override object CreateInstance()
			{
				return new ChildClassifier();
			}
		}
	}
}
