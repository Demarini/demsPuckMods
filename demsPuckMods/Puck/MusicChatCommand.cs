using System.Collections.Generic;

public class MusicChatCommand
{
	private readonly AudioManager audioManager;

	private readonly ChatManager chatManager;

	public MusicChatCommand(AudioManager audioManager, ChatManager chatManager)
	{
		this.audioManager = audioManager;
		this.chatManager = chatManager;
	}

	public void Run(Player player, string[] args)
	{
		if (!audioManager.Library.HasSongs)
		{
			chatManager.Server_SendErrorMessage("The server has no music loaded", player.OwnerClientId);
			return;
		}
		switch ((args.Length != 0) ? args[0].ToLower() : string.Empty)
		{
		case "list":
			SendMusicTrackList(player);
			break;
		case "play":
			PlayMusicTrackByNeedle(player, string.Join(" ", args, 1, args.Length - 1));
			break;
		case "seek":
			SeekMusicTrack(player, (args.Length > 1) ? args[1] : string.Empty);
			break;
		case "pause":
			SetMusicPlaying(player, isPlaying: false, "paused the music");
			break;
		case "resume":
			SetMusicPlaying(player, isPlaying: true, "resumed the music");
			break;
		case "next":
			audioManager.Session.Server_PlayNextTrack();
			BroadcastMusicChange(player, "changed the music to " + audioManager.Session.TrackId);
			break;
		default:
			chatManager.Server_SendErrorMessage("Usage: /music list | play <track> | seek <seconds|m:ss> | pause | resume | next", player.OwnerClientId);
			break;
		}
	}

	private void SendMusicTrackList(Player player)
	{
		List<string> list = new List<string>();
		foreach (Song song in audioManager.Library.Songs)
		{
			list.Add(song.Id);
		}
		chatManager.Server_SendChunkedChatMessage(list, "#b8b8b8", player.OwnerClientId);
	}

	private void PlayMusicTrackByNeedle(Player player, string needle)
	{
		if (string.IsNullOrWhiteSpace(needle))
		{
			chatManager.Server_SendErrorMessage("Usage: /music play <track>", player.OwnerClientId);
			return;
		}
		List<Song> list = audioManager.Library.FindByNeedle(needle);
		if (list.Count == 0)
		{
			chatManager.Server_SendErrorMessage("Track not found", player.OwnerClientId);
			return;
		}
		if (list.Count > 1)
		{
			chatManager.Server_SendErrorMessage("More than one track matches " + needle, player.OwnerClientId);
			return;
		}
		audioManager.Session.Server_PlayTrack(list[0].Id);
		BroadcastMusicChange(player, "changed the music to " + list[0].Id);
	}

	private void SeekMusicTrack(Player player, string positionArgument)
	{
		if (!TimeUtils.TryParseDuration(positionArgument, out var seconds))
		{
			chatManager.Server_SendErrorMessage("Usage: /music seek <seconds|m:ss>", player.OwnerClientId);
		}
		else if (HasMusicTrack(player))
		{
			audioManager.Session.Server_Seek(seconds);
			BroadcastMusicChange(player, "moved the music to " + TimeUtils.FormatDuration(seconds));
		}
	}

	private void SetMusicPlaying(Player player, bool isPlaying, string description)
	{
		if (HasMusicTrack(player))
		{
			audioManager.Session.Server_SetPlaying(isPlaying);
			BroadcastMusicChange(player, description);
		}
	}

	private bool HasMusicTrack(Player player)
	{
		if (!string.IsNullOrEmpty(audioManager.Session.TrackId))
		{
			return true;
		}
		chatManager.Server_SendErrorMessage("No track is playing", player.OwnerClientId);
		return false;
	}

	private void BroadcastMusicChange(Player player, string description)
	{
		chatManager.Server_BroadcastChatMessage(PlayerUtils.GetColoredUsername(player) + " " + description, "#b8b8b8");
	}
}
