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
			SendSongList(player);
			break;
		case "play":
			PlaySongByNeedle(player, string.Join(" ", args, 1, args.Length - 1));
			break;
		case "seek":
			SeekSong(player, (args.Length > 1) ? args[1] : string.Empty);
			break;
		case "pause":
			PauseMusic(player);
			break;
		case "resume":
			ResumeMusic(player);
			break;
		case "next":
			audioManager.Session.Server_PlayNextSong();
			BroadcastMusicChange(player, "changed the music to " + audioManager.Session.SongId);
			break;
		default:
			chatManager.Server_SendErrorMessage("Usage: /music list | play <track> | seek <seconds|m:ss> | pause | resume | next", player.OwnerClientId);
			break;
		}
	}

	private void SendSongList(Player player)
	{
		List<string> list = new List<string>();
		foreach (Song song in audioManager.Library.Songs)
		{
			list.Add(song.Id);
		}
		chatManager.Server_SendChunkedChatMessage(list, "#b8b8b8", player.OwnerClientId);
	}

	private void PlaySongByNeedle(Player player, string needle)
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
		audioManager.Session.Server_PlaySong(list[0]);
		BroadcastMusicChange(player, "changed the music to " + list[0].Id);
	}

	private void SeekSong(Player player, string positionArgument)
	{
		if (!TimeUtils.TryParseDuration(positionArgument, out var seconds))
		{
			chatManager.Server_SendErrorMessage("Usage: /music seek <seconds|m:ss>", player.OwnerClientId);
		}
		else if (RequireSong(player))
		{
			audioManager.Session.Server_Seek(seconds);
			BroadcastMusicChange(player, "moved the music to " + TimeUtils.FormatDuration(seconds));
		}
	}

	private void PauseMusic(Player player)
	{
		if (RequireSong(player))
		{
			audioManager.Session.Server_Hold();
			BroadcastMusicChange(player, "paused the music");
		}
	}

	private void ResumeMusic(Player player)
	{
		if (RequireSong(player))
		{
			audioManager.Session.Server_SetPlaying(isPlaying: true);
			BroadcastMusicChange(player, "resumed the music");
		}
	}

	private bool RequireSong(Player player)
	{
		if (audioManager.Session.HasSong)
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
