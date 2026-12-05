using System;
using System.Collections.Generic;

// Token: 0x020003BF RID: 959
public class SpawnedPucks
{
	// Token: 0x060021C8 RID: 8648 RVA: 0x0005BA80 File Offset: 0x00059C80
	public SpawnedPucks() : this(int.MaxValue)
	{
	}

	// Token: 0x060021C9 RID: 8649 RVA: 0x0005BA8D File Offset: 0x00059C8D
	public SpawnedPucks(int maxCount)
	{
		this.maxCount = maxCount;
	}

	// Token: 0x060021CA RID: 8650 RVA: 0x0005BAA8 File Offset: 0x00059CA8
	public void Server_Add(Puck puck)
	{
		this.pucks.RemoveAll((Puck spawnedPuck) => spawnedPuck == null || !spawnedPuck.IsSpawned);
		this.pucks.Add(puck);
		while (this.pucks.Count > this.maxCount)
		{
			Puck puck2 = this.pucks[0];
			this.pucks.RemoveAt(0);
			SpawnedPucks.Server_RequestDespawn(puck2);
		}
	}

	// Token: 0x060021CB RID: 8651 RVA: 0x0005BB1E File Offset: 0x00059D1E
	public void Server_Despawn(Puck puck)
	{
		this.pucks.Remove(puck);
		SpawnedPucks.Server_RequestDespawn(puck);
	}

	// Token: 0x060021CC RID: 8652 RVA: 0x0005BB34 File Offset: 0x00059D34
	public void Server_DespawnAll()
	{
		for (int i = this.pucks.Count - 1; i >= 0; i--)
		{
			SpawnedPucks.Server_RequestDespawn(this.pucks[i]);
		}
		this.pucks.Clear();
	}

	// Token: 0x060021CD RID: 8653 RVA: 0x0005BB75 File Offset: 0x00059D75
	private static void Server_RequestDespawn(Puck puck)
	{
		if (puck != null && puck.IsSpawned)
		{
			EventManager.Trigger<PuckDespawnRequested>(new PuckDespawnRequested(puck));
		}
	}

	// Token: 0x04000D42 RID: 3394
	private readonly List<Puck> pucks = new List<Puck>();

	// Token: 0x04000D43 RID: 3395
	private readonly int maxCount;
}
