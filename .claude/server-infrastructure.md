# Puck Server Infrastructure

## Host
- **Provider**: Linode/Akamai (~$30/month)
- **IP**: 172.233.221.208
- **OS**: Linux (Ubuntu)
- **Resources**: 2 CPU cores, ~4GB RAM
- **Uptime**: persistent (259+ days as of Apr 2026)
- **Access**: SSH via MCP tool (mcp__ssh-mcp__exec / mcp__ssh-mcp__sudo-exec)

## Server Instances

All servers run as the `puckd` system user under a systemd template service `puck@.service`.

| Instance | Directory | Game Port | Ping Port | CPU Affinity | Password | Notes |
|----------|-----------|-----------|-----------|--------------|----------|-------|
| server1 | /srv/puck/server1 | 7777 | 7778 | Core 0 | none | Primary |
| server2 | /srv/puck/server2 | 7779 | 7780 | Core 1 | none | Primary |
| server3 | /srv/puck/server3 | 7781 | 7782 | Both cores | none (since 2026-12-05) | Was private/on-demand; opened to the public for the B1551 beta and left public after the B1572.4 release — relock with a password in server_config.json when wanted |

## Service Management

```bash
# Start/stop/restart specific servers
systemctl start puck@server1 puck@server2
systemctl stop puck@server3
systemctl restart puck@server1

# Check status
systemctl status puck@server1 puck@server2 puck@server3 --no-pager

# View logs
journalctl -u puck@server1 --no-pager -n 50
```

All three services are `enabled` (auto-start on boot). Consider disabling server3 if it shouldn't start automatically:
```bash
systemctl disable puck@server3
```

## Systemd Setup

- **Template**: `/etc/systemd/system/puck@.service` — uses `%i` substitution for instance name
- **Overrides**: `/etc/systemd/system/puck@<instance>.service.d/override.conf` — sets CPUAffinity per instance
- **User**: `puckd` (dedicated system user)

## Server Config

Each server has a `config.json` in its directory. Key settings:
- Ports, name, password, maxPlayers, tick rates (all at 360Hz)
- Mods list (Workshop IDs)
- Admin Steam IDs
- Phase durations (warmup, playing, etc.)

## Firewall (ufw)

Ports 7777-7782 UDP are open. If adding more servers, remember to open both the game port and ping port.

## Resource Usage (3 servers running)

- Each Puck process uses ~350MB RAM and ~15-25% CPU even idle (360Hz tick loop)
- With all 3 running: 0% CPU idle, ~1GB RAM for game processes
- 2 servers is the comfortable limit for this box; server3 should only run when needed
- **Memory grows with player traffic** — a busy public server climbs to 1.5–2.2GB over 3–5 days, at which point the kernel OOM-kills it (16 kills Jul–Oct 2026, roughly twice a week by October; `journalctl -k | grep "Out of memory"`). systemd restarts it, players see a mid-match crash.

## Nightly Restart (installed 2026-10-20)

`puck-nightly-restart.timer` fires daily at **11:00 UTC** (~7am ET, the traffic low: ~7 joins/day across both servers in that hour) and runs `/usr/local/bin/puck-nightly-restart.sh`, which restarts `puck@server1`, `puck@server2` and (since 2026-12-05) `puck@server3` in turn, waiting 10 minutes between servers. It skips any server that is not active, so a stopped server3 is simply ignored.

```bash
systemctl list-timers puck-nightly-restart.timer     # next/last run
journalctl -t puck-nightly-restart                   # what it did (logs RSS at restart)
systemctl disable --now puck-nightly-restart.timer   # turn it off
```

server3 was stopped on 2026-10-20 and re-enabled on 2026-12-05 as the public beta-branch server (B1551 dedicated build, no password, `systemctl enable`d); stop it again with `systemctl stop puck@server3` when the beta is over.

## Game Binary

- Downloaded via SteamCMD (anonymous login, App ID 3481440). All three servers on build 27500815 = Puck B1692 since 2026-12-18 (clients went B1692 at 11:27 UTC, the server build was published ~10:17 UTC, servers updated 15:55 UTC). Update: `steamcmd +force_install_dir /srv/puck/serverN +login anonymous +app_update 3481440 -beta public validate +quit`, then `chown -R puckd:puckd`. If it ends with "state is 0x6", delete `steamapps/appmanifest_3481440.acf` and `steamapps/{downloading,temp,shadercache}` and rerun.
- Binary: `Puck.x86_64`
- Launcher: `start_server.sh`
- Mods: workshop items listed in `server_config.json` are downloaded to `<server>/steamapps/workshop/content/2994020/<id>/` at start (to force a refresh, delete everything in an item folder except `*.local.json`); hand-deployed mods go in `<server>/Plugins/<ModName>/B<version>/` (BanIdiots is the only one).

## Master Server Registration

- Servers register via WebSocket to `wss://puck1.nasejevs.com`
- Authentication response includes `isAuthenticated` flag (shows `False` but servers still appear in browser — this seems normal)

## Setup Guide Reference

Original setup guide: https://codionca.github.io/PuckGuide/
