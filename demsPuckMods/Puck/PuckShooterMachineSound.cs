public class PuckShooterMachineSound
{
	private readonly SynchronizedAudio sound;

	private readonly float volume;

	private readonly AudioFade fadeIn;

	private readonly AudioFade fadeOut;

	private readonly AudioFade spinUp;

	private readonly AudioFade spinDown;

	private readonly AudioFade speedChange;

	private float targetPitch;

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

	public void Server_SetPitch(float pitch)
	{
		targetPitch = pitch;
		sound.Server_SetPitch(pitch);
	}

	public void Server_Start(float pitch)
	{
		sound.Server_FadeVolume(volume, fadeIn);
		Server_FadePitch(pitch, spinUp);
	}

	public void Server_Stop(float restPitch)
	{
		sound.Server_FadeVolume(0f, fadeOut);
		Server_FadePitch(restPitch, spinDown);
	}

	public void Server_Tune(float pitch)
	{
		Server_FadePitch(pitch, speedChange);
	}

	private void Server_FadePitch(float pitch, AudioFade fade)
	{
		if (pitch != targetPitch)
		{
			targetPitch = pitch;
			sound.Server_FadePitch(pitch, fade);
		}
	}
}
