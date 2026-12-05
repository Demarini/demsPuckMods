using System;
using UnityEngine;

// Token: 0x0200053F RID: 1343
public class VoiceLevelMeter
{
	// Token: 0x17000761 RID: 1889
	// (get) Token: 0x06003070 RID: 12400 RVA: 0x0007E67E File Offset: 0x0007C87E
	public float Level
	{
		get
		{
			return this.level;
		}
	}

	// Token: 0x06003071 RID: 12401 RVA: 0x0007E686 File Offset: 0x0007C886
	public void Reset()
	{
		this.level = 0f;
		this.target = 0f;
		this.timeSinceVoice = 0f;
	}

	// Token: 0x06003072 RID: 12402 RVA: 0x0007E6AC File Offset: 0x0007C8AC
	public float Update(float rawLevel, bool hasVoice, float deltaTime)
	{
		if (hasVoice)
		{
			this.target = rawLevel;
			this.timeSinceVoice = 0f;
		}
		else
		{
			this.timeSinceVoice += deltaTime;
			if (this.timeSinceVoice >= 0.1f)
			{
				this.target = 0f;
			}
		}
		float t = 1f - Mathf.Exp(-15f * deltaTime);
		this.level = Mathf.Lerp(this.level, this.target, t);
		return this.level;
	}

	// Token: 0x04001260 RID: 4704
	private float level;

	// Token: 0x04001261 RID: 4705
	private float target;

	// Token: 0x04001262 RID: 4706
	private float timeSinceVoice;
}
