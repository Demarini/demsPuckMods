using System;
using System.Text.Json.Serialization;
using UnityEngine.InputSystem;

// Token: 0x020002A2 RID: 674
public class KeyBind
{
	// Token: 0x17000375 RID: 885
	// (get) Token: 0x060015B8 RID: 5560 RVA: 0x00034A90 File Offset: 0x00032C90
	[JsonIgnore]
	public bool IsComposite
	{
		get
		{
			return this.InputAction.bindings[0].isComposite;
		}
	}

	// Token: 0x17000376 RID: 886
	// (get) Token: 0x060015B9 RID: 5561 RVA: 0x00034AB9 File Offset: 0x00032CB9
	// (set) Token: 0x060015BA RID: 5562 RVA: 0x00034AC1 File Offset: 0x00032CC1
	public string ModifierPath { get; set; }

	// Token: 0x17000377 RID: 887
	// (get) Token: 0x060015BB RID: 5563 RVA: 0x00034ACA File Offset: 0x00032CCA
	// (set) Token: 0x060015BC RID: 5564 RVA: 0x00034AD2 File Offset: 0x00032CD2
	public string Path { get; set; }

	// Token: 0x17000378 RID: 888
	// (get) Token: 0x060015BD RID: 5565 RVA: 0x00034ADB File Offset: 0x00032CDB
	// (set) Token: 0x060015BE RID: 5566 RVA: 0x00034AE3 File Offset: 0x00032CE3
	public string Interactions { get; set; }

	// Token: 0x060015BF RID: 5567 RVA: 0x000037A8 File Offset: 0x000019A8
	[JsonConstructor]
	public KeyBind()
	{
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x00034AEC File Offset: 0x00032CEC
	public KeyBind(InputAction inputAction)
	{
		this.InputAction = inputAction;
		this.Update(this.InputAction);
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x00034B08 File Offset: 0x00032D08
	public void Update(InputAction inputAction)
	{
		this.InputAction = inputAction;
		this.ModifierPath = (this.IsComposite ? inputAction.bindings[1].effectivePath : null);
		this.Path = (this.IsComposite ? inputAction.bindings[2].effectivePath : inputAction.bindings[0].effectivePath);
		this.Interactions = inputAction.bindings[0].effectiveInteractions;
	}

	// Token: 0x04000808 RID: 2056
	[JsonIgnore]
	public InputAction InputAction;
}
