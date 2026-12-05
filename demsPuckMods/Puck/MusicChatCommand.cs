using System;
using System.Collections.Generic;

// Token: 0x02000059 RID: 89
public class MusicChatCommand
{
	// Token: 0x060002A1 RID: 673 RVA: 0x000080E5 File Offset: 0x000062E5
	public MusicChatCommand(AudioManager audioManager, ChatManager chatManager)
	{
		this.audioManager = audioManager;
		this.chatManager = chatManager;
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x000080FC File Offset: 0x000062FC
	public void Run(Player player, string[] args)
	{
		if (!this.audioManager.Library.HasSongs)
		{
			this.chatManager.Server_SendErrorMessage("The server has no music loaded", player.OwnerClientId);
			return;
		}
		string a = (args.Length != 0) ? args[0].ToLower() : string.Empty;
		if (a == "list")
		{
			this.SendMusicTrackList(player);
			return;
		}
		if (a == "play")
		{
			this.PlayMusicTrackByNeedle(player, string.Join(" ", args, 1, args.Length - 1));
			return;
		}
		if (a == "seek")
		{
			this.SeekMusicTrack(player, (args.Length > 1) ? args[1] : string.Empty);
			return;
		}
		if (a == "pause")
		{
			this.SetMusicPlaying(player, false, "paused the music");
			return;
		}
		if (a == "resume")
		{
			this.SetMusicPlaying(player, true, "resumed the music");
			return;
		}
		if (!(a == "next"))
		{
			this.chatManager.Server_SendErrorMessage("Usage: /music list | play <track> | seek <seconds|m:ss> | pause | resume | next", player.OwnerClientId);
			return;
		}
		this.audioManager.Session.Server_PlayNextTrack();
		this.BroadcastMusicChange(player, "changed the music to " + this.audioManager.Session.TrackId);
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00008238 File Offset: 0x00006438
	private void SendMusicTrackList(Player player)
	{
		List<string> list = new List<string>();
		foreach (Song song in this.audioManager.Library.Songs)
		{
			list.Add(song.Id);
		}
		this.chatManager.Server_SendChunkedChatMessage(list, "#b8b8b8", player.OwnerClientId);
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x000082B4 File Offset: 0x000064B4
	private void PlayMusicTrackByNeedle(Player player, string needle)
	{
		if (string.IsNullOrWhiteSpace(needle))
		{
			this.chatManager.Server_SendErrorMessage("Usage: /music play <track>", player.OwnerClientId);
			return;
		}
		List<Song> list = this.audioManager.Library.FindByNeedle(needle);
		if (list.Count == 0)
		{
			this.chatManager.Server_SendErrorMessage("Track not found", player.OwnerClientId);
			return;
		}
		if (list.Count > 1)
		{
			this.chatManager.Server_SendErrorMessage("More than one track matches " + needle, player.OwnerClientId);
			return;
		}
		this.audioManager.Session.Server_PlayTrack(list[0].Id);
		this.BroadcastMusicChange(player, "changed the music to " + list[0].Id);
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00008370 File Offset: 0x00006570
	private void SeekMusicTrack(Player player, string positionArgument)
	{
		float num;
		if (!TimeUtils.TryParseDuration(positionArgument, out num))
		{
			this.chatManager.Server_SendErrorMessage("Usage: /music seek <seconds|m:ss>", player.OwnerClientId);
			return;
		}
		if (!this.HasMusicTrack(player))
		{
			return;
		}
		this.audioManager.Session.Server_Seek(num);
		this.BroadcastMusicChange(player, "moved the music to " + TimeUtils.FormatDuration(num));
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x000083D0 File Offset: 0x000065D0
	private void SetMusicPlaying(Player player, bool isPlaying, string description)
	{
		if (!this.HasMusicTrack(player))
		{
			return;
		}
		this.audioManager.Session.Server_SetPlaying(isPlaying);
		this.BroadcastMusicChange(player, description);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x000083F5 File Offset: 0x000065F5
	private bool HasMusicTrack(Player player)
	{
		if (!string.IsNullOrEmpty(this.audioManager.Session.TrackId))
		{
			return true;
		}
		this.chatManager.Server_SendErrorMessage("No track is playing", player.OwnerClientId);
		return false;
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00008427 File Offset: 0x00006627
	private void BroadcastMusicChange(Player player, string description)
	{
		this.chatManager.Server_BroadcastChatMessage(PlayerUtils.GetColoredUsername(player) + " " + description, "#b8b8b8");
	}

	// Token: 0x04000149 RID: 329
	private readonly AudioManager audioManager;

	// Token: 0x0400014A RID: 330
	private readonly ChatManager chatManager;
}
