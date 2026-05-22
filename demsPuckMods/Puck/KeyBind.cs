using System;
using System.Text.Json.Serialization;
using UnityEngine.InputSystem;

// Token: 0x020000B6 RID: 182
public class KeyBind
{
	// Token: 0x17000088 RID: 136
	// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001F050 File Offset: 0x0001D250
	[JsonIgnore]
	public bool IsComposite
	{
		get
		{
			return this.InputAction.bindings[0].isComposite;
		}
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x060005BD RID: 1469 RVA: 0x0001F079 File Offset: 0x0001D279
	// (set) Token: 0x060005BE RID: 1470 RVA: 0x0001F081 File Offset: 0x0001D281
	public string ModifierPath { get; set; }

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x060005BF RID: 1471 RVA: 0x0001F08A File Offset: 0x0001D28A
	// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0001F092 File Offset: 0x0001D292
	public string Path { get; set; }

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0001F09B File Offset: 0x0001D29B
	// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0001F0A3 File Offset: 0x0001D2A3
	public string Interactions { get; set; }

	// Token: 0x060005C3 RID: 1475 RVA: 0x0000242A File Offset: 0x0000062A
	[JsonConstructor]
	public KeyBind()
	{
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x0001F0AC File Offset: 0x0001D2AC
	public KeyBind(InputAction inputAction)
	{
		this.InputAction = inputAction;
		this.Update(this.InputAction);
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x0001F0C8 File Offset: 0x0001D2C8
	public void Update(InputAction inputAction)
	{
		this.InputAction = inputAction;
		this.ModifierPath = (this.IsComposite ? inputAction.bindings[1].effectivePath : null);
		this.Path = (this.IsComposite ? inputAction.bindings[2].effectivePath : inputAction.bindings[0].effectivePath);
		this.Interactions = inputAction.bindings[0].effectiveInteractions;
	}

	// Token: 0x04000388 RID: 904
	[JsonIgnore]
	public InputAction InputAction;
}
