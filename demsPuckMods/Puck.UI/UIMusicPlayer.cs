using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIMusicPlayer : UIView
{
	[Header("References")]
	[SerializeField]
	private StyleBackground defaultCoverTexture;

	[SerializeField]
	private StyleBackground soundCloudTexture;

	[SerializeField]
	private StyleBackground spotifyTexture;

	private SlideFadeTransition slideTransition;

	private VisualElement musicPlayer;

	private Icon coverIcon;

	private Marquee nameMarquee;

	private Crossfade subtitleCrossfade;

	private Label artistLabel;

	private UniversalButton linkUniversalButton;

	private UniversalButton nextUniversalButton;

	private double visibleUntil;

	private bool isPointerOverMusicPlayer;

	protected override UITransition ShowTransition => slideTransition;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (SettingsManager.MusicVolume > 0f && GlobalStateManager.MusicPlaybackState.HasSongs && GlobalStateManager.MusicPlaybackState.IsPlaying)
			{
				if (!(TimeManager.AppTime < visibleUntil))
				{
					return isPointerOverMusicPlayer;
				}
				return true;
			}
			return false;
		}
	}

	private static string SongLink => GlobalStateManager.MusicPlaybackState.Song?.Link;

	private void ShowTemporarily()
	{
		visibleUntil = TimeManager.AppTime + (double)MusicPlayerTimings.Current.ShowSeconds;
	}

	protected override void Initialize()
	{
		base.Initialize();
		slideTransition = new SlideFadeTransition(GetHiddenOffset);
		musicPlayer = base.View.Query<VisualElement>("MusicPlayer");
		musicPlayer.RegisterCallback<PointerEnterEvent>(OnPointerEnterMusicPlayer);
		musicPlayer.RegisterCallback<PointerLeaveEvent>(OnPointerLeaveMusicPlayer);
		coverIcon = musicPlayer.Q("CoverIconContainer").Q<Icon>();
		VisualElement e = musicPlayer.Query<VisualElement>("Details");
		nameMarquee = e.Query<Marquee>("NameMarquee");
		subtitleCrossfade = e.Query<Crossfade>("SubtitleCrossfade");
		subtitleCrossfade.RegisterCallback<PointerEnterEvent>(OnPointerEnterSubtitle);
		subtitleCrossfade.RegisterCallback<PointerLeaveEvent>(OnPointerLeaveSubtitle);
		artistLabel = subtitleCrossfade.Query<Label>("ArtistLabel");
		linkUniversalButton = QueryUniversalButton(subtitleCrossfade, "LinkUniversalButtonContainer");
		linkUniversalButton.clicked += OnClickLink;
		VisualElement parent = musicPlayer.Query<VisualElement>("Controls");
		nextUniversalButton = QueryUniversalButton(parent, "NextUniversalButtonContainer");
		nextUniversalButton.clicked += OnClickNext;
		ShowTemporarily();
	}

	private Vector2 GetHiddenOffset()
	{
		return new Vector2(base.View.layout.width - musicPlayer.layout.xMin, 0f);
	}

	private UniversalButton QueryUniversalButton(VisualElement parent, string containerName)
	{
		return parent.Q(containerName).Q<UniversalButton>();
	}

	protected override void HandleShown()
	{
		RestartSubtitle();
	}

	protected override void HandleHidden()
	{
		subtitleCrossfade.SetCycling(value: false);
		isPointerOverMusicPlayer = false;
	}

	private void SetSong(Song song)
	{
		artistLabel.text = ((song != null) ? song.Artist.ToUpper() : string.Empty);
		nameMarquee.Text = ((song != null) ? song.Name.ToUpper() : "NO MUSIC");
	}

	private void SetCover(Texture2D coverTexture)
	{
		coverIcon.Texture = ((coverTexture != null) ? new StyleBackground(coverTexture) : defaultCoverTexture);
	}

	private void SetCanSkip(bool value)
	{
		UIUtils.SetShown(nextUniversalButton, value);
	}

	private void RestartSubtitle()
	{
		subtitleCrossfade.SetCycling(!string.IsNullOrEmpty(SongLink));
		subtitleCrossfade.Show(0);
	}

	private void UpdateLinkUniversalButton(string link)
	{
		UIUtils.SetShown(linkUniversalButton, !string.IsNullOrEmpty(link));
		var (texture, labelText) = MusicLinkUtils.GetMusicLinkService(link) switch
		{
			MusicLinkService.SoundCloud => (soundCloudTexture, "LISTEN ON SOUNDCLOUD"), 
			MusicLinkService.Spotify => (spotifyTexture, "LISTEN ON SPOTIFY"), 
			_ => (default(StyleBackground), "LISTEN EXTERNALLY"), 
		};
		linkUniversalButton.Texture = texture;
		linkUniversalButton.LabelText = labelText;
	}

	private void OnPointerEnterMusicPlayer(PointerEnterEvent e)
	{
		isPointerOverMusicPlayer = true;
	}

	private void OnPointerLeaveMusicPlayer(PointerLeaveEvent e)
	{
		isPointerOverMusicPlayer = false;
		ShowTemporarily();
	}

	private void OnPointerEnterSubtitle(PointerEnterEvent e)
	{
		if (!string.IsNullOrEmpty(SongLink))
		{
			subtitleCrossfade.SetCycling(value: false);
			subtitleCrossfade.Show(1);
		}
	}

	private void OnPointerLeaveSubtitle(PointerLeaveEvent e)
	{
		if (!string.IsNullOrEmpty(SongLink))
		{
			subtitleCrossfade.SetCycling(value: true);
			subtitleCrossfade.Show(0);
		}
	}

	private void OnClickNext()
	{
		EventManager.Trigger<MusicSkipRequested>();
	}

	private void OnClickLink()
	{
		if (!string.IsNullOrEmpty(SongLink))
		{
			EventManager.Trigger(new ExternalLinkOpenRequested(SongLink));
		}
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<MusicPlaybackStateChanged>(OnMusicPlaybackStateChanged);
		Subscribe<MusicSongChanged>(OnMusicSongChanged);
		Subscribe<UIPhaseChanged>(OnUIPhaseChanged);
		Subscribe<MusicVolumeChanged>(OnMusicVolumeChanged);
		Subscribe<MusicSeeked>(OnMusicSeeked);
	}

	private void OnMusicSongChanged(MusicSongChanged message)
	{
		MarkDirty();
	}

	private void OnUIPhaseChanged(UIPhaseChanged message)
	{
		ShowTemporarily();
	}

	private void OnMusicPlaybackStateChanged(MusicPlaybackStateChanged message)
	{
		MarkDirty();
		MusicPlaybackState oldMusicPlaybackState = message.OldMusicPlaybackState;
		MusicPlaybackState newMusicPlaybackState = message.NewMusicPlaybackState;
		if (oldMusicPlaybackState.HasSongs != newMusicPlaybackState.HasSongs || oldMusicPlaybackState.IsPlaying != newMusicPlaybackState.IsPlaying)
		{
			ShowTemporarily();
		}
		if (oldMusicPlaybackState.Song != newMusicPlaybackState.Song)
		{
			if (newMusicPlaybackState.Song != null)
			{
				ShowTemporarily();
			}
			if (base.IsVisible)
			{
				RestartSubtitle();
			}
		}
	}

	private void OnMusicVolumeChanged(MusicVolumeChanged message)
	{
		if (message.OldValue <= 0f && message.NewValue > 0f)
		{
			ShowTemporarily();
		}
	}

	private void OnMusicSeeked(MusicSeeked message)
	{
		ShowTemporarily();
	}

	protected override void Render()
	{
		MusicPlaybackState musicPlaybackState = GlobalStateManager.MusicPlaybackState;
		SetSong(musicPlaybackState.Song);
		SetCover(musicPlaybackState.Song?.CoverTexture);
		UpdateLinkUniversalButton(musicPlaybackState.Song?.Link);
		SetCanSkip(!musicPlaybackState.IsServerDriven);
	}
}
