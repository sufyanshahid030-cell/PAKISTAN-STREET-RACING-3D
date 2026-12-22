#!/usr/bin/env python3
"""Static Phase 8 multiplayer contract checks; does not provide or test a network backend."""
from pathlib import Path
import sys

root = Path(__file__).resolve().parents[1]
files = {
    "session": root / "Assets/Scripts/Multiplayer/MultiplayerSessionCoordinator.cs",
    "rules": root / "Assets/Scripts/Modes/RaceModeRules.cs",
    "modes": root / "Assets/Scripts/Modes/GameModeCatalog.cs",
}
errors = []
src = {}
for key, path in files.items():
    if not path.is_file():
        errors.append(f"missing {key}: {path.relative_to(root)}")
    else:
        src[key] = path.read_text(encoding="utf-8")

checks = {
    "session": (
        "MultiplayerSessionState", "MultiplayerRoomSettings", "IMultiplayerTransport", "bool Connect(out string error)",
        "CreatePrivateRoom", "JoinRoom", "SetLocalReady", "TryStartRace",
        "ApplyServerRoster", "AcceptServerResult", "serverVerified",
        "verificationToken", "Only the room host", "Offline play remains available",
        "State = MultiplayerSessionState.Racing", "int maximumPlayers = currentRoom != null ? currentRoom.maxPlayers : 8",
        "ids.Contains(localPlayerId)", "roster[i].displayName.Trim().Length > 24",
        "roster[i].vehicleId.Trim().Length > 64", "roster[i].paintIndex > 19",
        "roster[i].pingMilliseconds > 9999", "finishingPosition <= 8",
        "!float.IsNaN(finishTimeSeconds)", "!float.IsInfinity(finishTimeSeconds)",
        "roomSnapshot.roomCode = roomSnapshot.roomCode.Trim()", "roomSnapshot.trackId = roomSnapshot.trackId.Trim()", "public static bool IsValidRoomCode", "private bool RecoverableError", "At least two confirmed players are required.", "Every player must be ready before the race starts.", "char.IsLetterOrDigit(code[i])", "roomSnapshot.roomCode = roomSnapshot.roomCode.Trim().ToUpperInvariant()", "!MultiplayerRoomSettings.IsValidRoomCode(code)",
        'localVehicleId = "pk-061"', 'Mathf.Clamp(localPaintIndex, 0, 19)', 'safeName.Substring(0, 24)', 'safeVehicleId.Substring(0, 64)', 'vehicleId = safeVehicleId', 'paintIndex = Mathf.Clamp(localPaintIndex, 0, 19)',
        'localPlayerId = localPlayerId.Trim()', 'players.Clear();', 'AddLocalPlayer();',
        'Local player is not present in the room roster yet.', 'local.isReady = ready;'
    ),
    "rules": ("Network modes must not award offline career progress", "IsPlayableOffline"),
    "modes": ("OnlineRace", "PrivateFriendMatch", "requiresNetwork")
}
for key, tokens in checks.items():
    if key in src:
        for token in tokens:
            if token not in src[key]:
                errors.append(f"{key} missing contract: {token}")

if "session" in src:
    session = src["session"]
    for token in ("MultiplayerRoomSettings roomSnapshot = new MultiplayerRoomSettings",
                  "roomCode = settings.roomCode", "trackId = settings.trackId",
                  "maxPlayers = settings.maxPlayers", "laps = settings.laps",
                  "isPrivate = settings.isPrivate", "transport.CreateRoom(roomSnapshot, out error)",
                  "currentRoom = roomSnapshot", "public MultiplayerRoomSettings CurrentRoom => CloneRoomSettings(currentRoom)",
                  "private static MultiplayerRoomSettings CloneRoomSettings(MultiplayerRoomSettings source)",
                  "currentRoom = null", "int maximumPlayers = currentRoom != null ? currentRoom.maxPlayers : 8"):
        if token not in session:
            errors.append(f"room settings snapshot missing protection: {token}")
        for token in ("public IReadOnlyList<MultiplayerPlayerRecord> Players",
                  "new List<MultiplayerPlayerRecord>(players.Count)",
                  "playerId = player.playerId", "isReady = player.isReady"):
        if token not in session:
            errors.append(f"roster snapshot protection missing: {token}")
    if "players.Count < 2" not in src["session"]:
        errors.append("race start must require at least two players")
    if "if (!players[i].isReady)" not in src["session"]:
        errors.append("race start must require all players ready")
    if "result.playerId != localPlayerId" not in src["session"]:
        errors.append("server result must belong to local player")

if errors:
    print("\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 8 static checks passed: backend adapter contract, private room flow, ready/host gates, roster validation and verified-result guard.")
print("Note: no networking provider is installed or connected; live multiplayer and Unity/Android tests remain outstanding.")
