using System;
using System.Collections.Generic;
using Unity.Netcode;

// Token: 0x02000054 RID: 84
public class StickController : NetworkBehaviour
{
	// Token: 0x060002BF RID: 703 RVA: 0x0001179A File Offset: 0x0000F99A
	private void Awake()
	{
		this.stick = base.GetComponent<Stick>();
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x000117A8 File Offset: 0x0000F9A8
	public override void OnNetworkSpawn()
	{
		EventManager.AddEventListener("Event_Everyone_OnPlayerGameStateChanged", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPlayerGameStateChanged));
		EventManager.AddEventListener("Event_Everyone_OnPlayerCustomizationStateChanged", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPlayerCustomizationStateChanged));
		base.OnNetworkSpawn();
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x000117DC File Offset: 0x0000F9DC
	public override void OnNetworkDespawn()
	{
		EventManager.RemoveEventListener("Event_Everyone_OnPlayerGameStateChanged", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPlayerGameStateChanged));
		EventManager.RemoveEventListener("Event_Everyone_OnPlayerCustomizationStateChanged", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPlayerCustomizationStateChanged));
		base.OnNetworkDespawn();
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x00011810 File Offset: 0x0000FA10
	private void Event_Everyone_OnPlayerGameStateChanged(Dictionary<string, object> message)
	{
		Player player = (Player)message["player"];
		PlayerGameState playerGameState = (PlayerGameState)message["oldGameState"];
		PlayerGameState playerGameState2 = (PlayerGameState)message["newGameState"];
		if (base.OwnerClientId != player.OwnerClientId)
		{
			return;
		}
		if (playerGameState.Team == playerGameState2.Team && playerGameState.Role == playerGameState2.Role)
		{
			return;
		}
		this.stick.ApplyCustomizations();
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00011888 File Offset: 0x0000FA88
	private void Event_Everyone_OnPlayerCustomizationStateChanged(Dictionary<string, object> message)
	{
		Player player = (Player)message["player"];
		if (base.OwnerClientId == player.OwnerClientId)
		{
			this.stick.ApplyCustomizations();
		}
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x000118C0 File Offset: 0x0000FAC0
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x000021FA File Offset: 0x000003FA
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x000118D6 File Offset: 0x0000FAD6
	protected internal override string __getTypeName()
	{
		return "StickController";
	}

	// Token: 0x040001E8 RID: 488
	private Stick stick;
}
