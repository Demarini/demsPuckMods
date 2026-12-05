using System;

// Token: 0x020003A2 RID: 930
public class PuckShooterMachineSound
{
	// Token: 0x0600209E RID: 8350 RVA: 0x00058958 File Offset: 0x00056B58
	public PuckShooterMachineSound(SynchronizedAudio sound, float volume, AudioFade fadeIn, AudioFade fadeOut, AudioFade spinUp, AudioFade spinDown, AudioFade speedChange)
	{
		this.sound = sound;
		this.volume = volume;
		this.fadeIn = fadeIn;
		this.fadeOut = fadeOut;
		this.spinUp = spinUp;
		this.spinDown = spinDown;
		this.speedChange = speedChange;
	}

	// Token: 0x0600209F RID: 8351 RVA: 0x00058995 File Offset: 0x00056B95
	public void Server_SetPitch(float pitch)
	{
		this.targetPitch = pitch;
		this.sound.Server_SetPitch(pitch);
	}

	// Token: 0x060020A0 RID: 8352 RVA: 0x000589AA File Offset: 0x00056BAA
	public void Server_Start(float pitch)
	{
		this.sound.Server_FadeVolume(this.volume, this.fadeIn);
		this.Server_FadePitch(pitch, this.spinUp);
	}

	// Token: 0x060020A1 RID: 8353 RVA: 0x000589D0 File Offset: 0x00056BD0
	public void Server_Stop(float restPitch)
	{
		this.sound.Server_FadeVolume(0f, this.fadeOut);
		this.Server_FadePitch(restPitch, this.spinDown);
	}

	// Token: 0x060020A2 RID: 8354 RVA: 0x000589F5 File Offset: 0x00056BF5
	public void Server_Tune(float pitch)
	{
		this.Server_FadePitch(pitch, this.speedChange);
	}

	// Token: 0x060020A3 RID: 8355 RVA: 0x00058A04 File Offset: 0x00056C04
	private void Server_FadePitch(float pitch, AudioFade fade)
	{
		if (pitch == this.targetPitch)
		{
			return;
		}
		this.targetPitch = pitch;
		this.sound.Server_FadePitch(pitch, fade);
	}

	// Token: 0x04000CAF RID: 3247
	private readonly SynchronizedAudio sound;

	// Token: 0x04000CB0 RID: 3248
	private readonly float volume;

	// Token: 0x04000CB1 RID: 3249
	private readonly AudioFade fadeIn;

	// Token: 0x04000CB2 RID: 3250
	private readonly AudioFade fadeOut;

	// Token: 0x04000CB3 RID: 3251
	private readonly AudioFade spinUp;

	// Token: 0x04000CB4 RID: 3252
	private readonly AudioFade spinDown;

	// Token: 0x04000CB5 RID: 3253
	private readonly AudioFade speedChange;

	// Token: 0x04000CB6 RID: 3254
	private float targetPitch;
}
