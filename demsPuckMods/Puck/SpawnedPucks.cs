using System.Collections.Generic;

public class SpawnedPucks
{
	private readonly List<Puck> pucks = new List<Puck>();

	private readonly int maxCount;

	public SpawnedPucks()
		: this(int.MaxValue)
	{
	}

	public SpawnedPucks(int maxCount)
	{
		this.maxCount = maxCount;
	}

	public void Server_Add(Puck puck)
	{
		pucks.RemoveAll((Puck spawnedPuck) => spawnedPuck == null || !spawnedPuck.IsSpawned);
		pucks.Add(puck);
		while (pucks.Count > maxCount)
		{
			Puck puck2 = pucks[0];
			pucks.RemoveAt(0);
			Server_RequestDespawn(puck2);
		}
	}

	public void Server_Despawn(Puck puck)
	{
		pucks.Remove(puck);
		Server_RequestDespawn(puck);
	}

	public void Server_DespawnAll()
	{
		for (int num = pucks.Count - 1; num >= 0; num--)
		{
			Server_RequestDespawn(pucks[num]);
		}
		pucks.Clear();
	}

	private static void Server_RequestDespawn(Puck puck)
	{
		if (puck != null && puck.IsSpawned)
		{
			EventManager.Trigger(new PuckDespawnRequested(puck));
		}
	}
}
