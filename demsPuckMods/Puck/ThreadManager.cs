using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200014D RID: 333
public class ThreadManager : MonoBehaviourSingleton<ThreadManager>
{
	// Token: 0x06000A0B RID: 2571 RVA: 0x0002FF90 File Offset: 0x0002E190
	private void Update()
	{
		Queue<Action> obj = this.executionQueue;
		lock (obj)
		{
			while (this.executionQueue.Count > 0)
			{
				this.executionQueue.Dequeue()();
			}
		}
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x0002FFEC File Offset: 0x0002E1EC
	public void Enqueue(IEnumerator action)
	{
		Queue<Action> obj = this.executionQueue;
		lock (obj)
		{
			this.executionQueue.Enqueue(delegate
			{
				this.StartCoroutine(action);
			});
		}
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x00030054 File Offset: 0x0002E254
	public void Enqueue(Action action)
	{
		this.Enqueue(this.ActionWrapper(action));
	}

	// Token: 0x06000A0E RID: 2574 RVA: 0x00030063 File Offset: 0x0002E263
	private IEnumerator ActionWrapper(Action action)
	{
		action();
		yield return null;
		yield break;
	}

	// Token: 0x040005D7 RID: 1495
	private Queue<Action> executionQueue = new Queue<Action>();
}
