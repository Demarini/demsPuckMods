using Unity.Netcode;

public class PlayerPingHeartbeat : NetworkBehaviour
{
	private readonly SecondTicker ticker = new SecondTicker(Clock.Real);

	private Player player;

	private void Awake()
	{
		player = GetComponent<Player>();
	}

	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();
		if (NetworkManager.Singleton.IsServer)
		{
			ticker.Start(player.Server_UpdatePing);
		}
	}

	public override void OnNetworkDespawn()
	{
		ticker.Stop();
		base.OnNetworkDespawn();
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "PlayerPingHeartbeat";
	}
}
