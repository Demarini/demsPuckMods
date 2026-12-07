using Unity.Netcode;

public class PuckPosition : NetworkBehaviour
{
	public GamePhase Phase;

	protected override void OnNetworkPostSpawn()
	{
		PuckRegistry.AddPosition(this);
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		PuckRegistry.RemovePosition(this);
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
		return "PuckPosition";
	}
}
