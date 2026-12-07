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

	[Header("Settings")]
	[SerializeField]
	private float temporaryVisibilityDuration = 10f;

	private Icon coverIcon;

	private Label nameLabel;

	private Crossfade subtitleCrossfade;

	private Label artistLabel;

	private UniversalButton linkUniversalButton;

	private UniversalButton nextUniversalButton;

	private double visibleUntil;

	private bool isPointerOverMusicPlayer;

	protected override UITransition ShowTransition => FadeTransition.Default;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.MusicPlaybackState.HasSongs && GlobalStateManager.MusicPlaybackState.IsPlaying)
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
		visibleUntil = TimeManager.AppTime + (double)temporaryVisibilityDuration;
	}

	protected override void Initialize()
	{
		base.Initialize();
		VisualElement visualElement = base.View.Query<VisualElement>("MusicPlayer");
		visualElement.RegisterCallback<PointerEnterEvent>(OnPointerEnterMusicPlayer);
		visualElement.RegisterCallback<PointerLeaveEvent>(OnPointerLeaveMusicPlayer);
		coverIcon = visualElement.Q("CoverIconContainer").Q<Icon>();
		VisualElement e = visualElement.Query<VisualElement>("Details");
		nameLabel = e.Query<Label>("NameLabel");
		subtitleCrossfade = e.Query<Crossfade>("SubtitleCrossfade");
		subtitleCrossfade.RegisterCallback<PointerEnterEvent>(OnPointerEnterSubtitle);
		subtitleCrossfade.RegisterCallback<PointerLeaveEvent>(OnPointerLeaveSubtitle);
		artistLabel = subtitleCrossfade.Query<Label>("ArtistLabel");
		linkUniversalButton = QueryUniversalButton(subtitleCrossfade, "LinkUniversalButtonContainer");
		linkUniversalButton.clicked += OnClickLink;
		VisualElement parent = visualElement.Query<VisualElement>("Controls");
		nextUniversalButton = QueryUniversalButton(parent, "NextUniversalButtonContainer");
		nextUniversalButton.clicked += OnClickNext;
		ShowTemporarily();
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
		nameLabel.text = ((song != null) ? song.Name.ToUpper() : "NO MUSIC");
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
	}

	private void OnMusicSongChanged(MusicSongChanged message)
	{
		MarkDirty();
	}

	private void OnUIPhaseChanged(UIPhaseChanged message)
	{
		if (message.NewUIPhase == UIPhase.LockerRoom)
		{
			ShowTemporarily();
		}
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

	protected override void Render()
	{
		MusicPlaybackState musicPlaybackState = GlobalStateManager.MusicPlaybackState;
		SetSong(musicPlaybackState.Song);
		SetCover(musicPlaybackState.Song?.CoverTexture);
		UpdateLinkUniversalButton(musicPlaybackState.Song?.Link);
		SetCanSkip(!musicPlaybackState.IsServerDriven);
	}
}
