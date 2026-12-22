using System;
using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    public enum MultiplayerSessionState
    {
        Offline, Connecting, Lobby, Hosting, Joining, InRoom, StartingRace, Racing, Results, Disconnecting, Error
    }

    [Serializable]
    public sealed class MultiplayerRoomSettings
    {
        public string roomCode;
        public string trackId;
        [Range(2, 8)] public int maxPlayers = 4;
        public int laps = 3;
        public bool isPrivate = true;

        public static bool IsValidRoomCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            string code = value.Trim();
            if (code.Length < 4 || code.Length > 12) return false;
            for (int i = 0; i < code.Length; i++)
                if (!char.IsLetterOrDigit(code[i]) && code[i] != '-') return false;
            return true;
        }

        public bool IsValid(out string error)
        {
            if (!IsValidRoomCode(roomCode))
            { error = "Room code must be 4 to 12 letters, digits or hyphens."; return false; }
            if (string.IsNullOrWhiteSpace(trackId) || trackId.Trim().Length > 64)
            { error = "A valid track ID of 64 characters or fewer is required."; return false; }
            if (maxPlayers < 2 || maxPlayers > 8)
            { error = "Room size must be between 2 and 8 players."; return false; }
            if (laps < 1 || laps > 20)
            { error = "Lap count must be between 1 and 20."; return false; }
            error = null;
            return true;
        }
    }

    [Serializable]
    public sealed class MultiplayerPlayerRecord
    {
        public string playerId;
        public string displayName;
        public string vehicleId;
        public int paintIndex;
        public bool isReady;
        public int pingMilliseconds;
    }

    [Serializable]
    public sealed class MultiplayerMatchResult
    {
        public string matchId;
        public string playerId;
        public int finishingPosition;
        public float finishTimeSeconds;
        public bool serverVerified;
        public string verificationToken;
        
        public bool IsEligibleForOnlineReward()
        {
            return serverVerified && !string.IsNullOrWhiteSpace(matchId) &&
                   !string.IsNullOrWhiteSpace(playerId) &&
                   !string.IsNullOrWhiteSpace(verificationToken) &&
                   finishingPosition > 0 && finishingPosition <= 8 &&
                   !float.IsNaN(finishTimeSeconds) && !float.IsInfinity(finishTimeSeconds) && finishTimeSeconds > 0f;
        }
    }

    // A provider adapter must implement real authenticated networking before a session can go live.
    public interface IMultiplayerTransport
    {
        bool IsConnected { get; }
        bool Connect(out string error);
        bool CreateRoom(MultiplayerRoomSettings settings, out string error);
        bool JoinRoom(string roomCode, out string error);
        bool SetReady(bool ready, out string error);
        bool StartRace(out string error);
        bool LeaveRoom(out string error);
    }

    public sealed class MultiplayerSessionCoordinator : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour transportComponent;
        [SerializeField] private string localPlayerId;
        [SerializeField] private string localDisplayName = "Player";
        [SerializeField] private string localVehicleId = "pk-061";
        [SerializeField, Range(0, 19)] private int localPaintIndex;
        private IMultiplayerTransport transport;
        private MultiplayerRoomSettings currentRoom;
        private readonly List<MultiplayerPlayerRecord> players = new List<MultiplayerPlayerRecord>();

        public MultiplayerSessionState State { get; private set; } = MultiplayerSessionState.Offline;
        public string LastError { get; private set; }
        // Return a copy so callers cannot mutate the authoritative local room limits.
        public MultiplayerRoomSettings CurrentRoom => CloneRoomSettings(currentRoom);
        // Expose detached player records so UI code cannot mutate authoritative ready state,
        // identity, or roster data through a cast or a retained record reference.
        public IReadOnlyList<MultiplayerPlayerRecord> Players
        {
            get
            {
                List<MultiplayerPlayerRecord> snapshot = new List<MultiplayerPlayerRecord>(players.Count);
                for (int i = 0; i < players.Count; i++)
                {
                    MultiplayerPlayerRecord player = players[i];
                    if (player == null) continue;
                    snapshot.Add(new MultiplayerPlayerRecord
                    {
                        playerId = player.playerId,
                        displayName = player.displayName,
                        vehicleId = player.vehicleId,
                        paintIndex = player.paintIndex,
                        isReady = player.isReady,
                        pingMilliseconds = player.pingMilliseconds
                    });
                }
                return snapshot;
            }
        }
        public bool IsHost { get; private set; }

        private void Awake()
        {
            transport = transportComponent as IMultiplayerTransport;
            if (string.IsNullOrWhiteSpace(localPlayerId) || localPlayerId.Trim().Length > 64)
                localPlayerId = Guid.NewGuid().ToString("N");
            else
                localPlayerId = localPlayerId.Trim();
            if (transportComponent != null && transport == null)
                SetError("Transport component does not implement IMultiplayerTransport.");
        }

        public bool ConfigureTransport(MonoBehaviour provider)
        {
            IMultiplayerTransport candidate = provider as IMultiplayerTransport;
            if (candidate == null)
            {
                SetError("A valid multiplayer transport adapter is required.");
                return false;
            }
            if (State != MultiplayerSessionState.Offline && State != MultiplayerSessionState.Error)
                return false;
            transportComponent = provider;
            transport = candidate;
            ClearError();
            return true;
        }

        public bool CreatePrivateRoom(MultiplayerRoomSettings settings)
        {
            if (!CanBeginSession() || transport == null)
                return Fail("Online service is not configured. Offline play remains available.");
            if (settings == null) return Fail("Room settings are missing.");
            // Keep an immutable-by-caller snapshot: the UI or another component may
            // reuse its input object after creation, but must not mutate live room limits.
            MultiplayerRoomSettings roomSnapshot = new MultiplayerRoomSettings
            {
                roomCode = settings.roomCode,
                trackId = settings.trackId,
                maxPlayers = settings.maxPlayers,
                laps = settings.laps,
                isPrivate = settings.isPrivate
            };
            string error;
            if (!roomSnapshot.IsValid(out error)) return Fail(error);
            roomSnapshot.roomCode = roomSnapshot.roomCode.Trim().ToUpperInvariant();
            roomSnapshot.trackId = roomSnapshot.trackId.Trim();
            State = MultiplayerSessionState.Hosting;
            if ((!transport.IsConnected && !transport.Connect(out error)) || !transport.CreateRoom(roomSnapshot, out error))
                return Fail(string.IsNullOrEmpty(error) ? "Could not create room." : error);
            currentRoom = roomSnapshot;
            IsHost = true;
            players.Clear();
            AddLocalPlayer();
            State = MultiplayerSessionState.InRoom;
            return true;
        }

        public bool JoinRoom(string roomCode)
        {
            if (!CanBeginSession() || transport == null)
                return Fail("Online service is not configured. Offline play remains available.");
            string code = (roomCode ?? string.Empty).Trim().ToUpperInvariant();
            if (!MultiplayerRoomSettings.IsValidRoomCode(code))
                return Fail("Enter a 4 to 12 character room code using letters, digits or hyphens.");
            State = MultiplayerSessionState.Joining;
            string error = null;
            if ((!transport.IsConnected && !transport.Connect(out error)) || !transport.JoinRoom(code, out error))
                return Fail(string.IsNullOrEmpty(error) ? "Could not join room." : error);
            IsHost = false;
            players.Clear();
            // Seed the local identity so ready-state updates have a concrete
            // local record even before the first authoritative roster arrives.
            AddLocalPlayer();
            State = MultiplayerSessionState.InRoom;
            ClearError();
            return true;
        }

        public bool SetLocalReady(bool ready)
        {
            if (State != MultiplayerSessionState.InRoom || transport == null) return false;
            MultiplayerPlayerRecord local = FindLocalPlayer();
            if (local == null) return RecoverableError("Local player is not present in the room roster yet.");
            string error;
            if (!transport.SetReady(ready, out error)) return RecoverableError(error);
            local.isReady = ready;
            ClearError();
            return true;
        }

        public bool TryStartRace()
        {
            if (State != MultiplayerSessionState.InRoom || transport == null)
                return Fail("No active multiplayer room is available.");
            if (!IsHost) return RecoverableError("Only the room host can start a multiplayer race.");
            if (players.Count < 2) return RecoverableError("At least two confirmed players are required.");
            for (int i = 0; i < players.Count; i++)
                if (!players[i].isReady) return RecoverableError("Every player must be ready before the race starts.");
            State = MultiplayerSessionState.StartingRace;
            string error;
            if (!transport.StartRace(out error))
            {
                State = MultiplayerSessionState.InRoom;
                return RecoverableError(string.IsNullOrEmpty(error) ? "Server rejected race start." : error);
            }
            ClearError();
            State = MultiplayerSessionState.Racing;
            return true;
        }

        public bool ApplyServerRoster(IList<MultiplayerPlayerRecord> roster)
        {
            if (State != MultiplayerSessionState.InRoom || roster == null) return false;
            int maximumPlayers = currentRoom != null ? currentRoom.maxPlayers : 8;
            if (roster.Count < 1 || roster.Count > maximumPlayers) return Fail("Server roster size is invalid.");
            HashSet<string> ids = new HashSet<string>();
            for (int i = 0; i < roster.Count; i++)
            {
                if (roster[i] == null || string.IsNullOrWhiteSpace(roster[i].playerId) ||
                    roster[i].playerId.Trim().Length > 64 ||
                    string.IsNullOrWhiteSpace(roster[i].displayName) || roster[i].displayName.Trim().Length > 24 ||
                    string.IsNullOrWhiteSpace(roster[i].vehicleId) || roster[i].vehicleId.Trim().Length > 64 ||
                    roster[i].paintIndex < 0 || roster[i].paintIndex > 19 ||
                    roster[i].pingMilliseconds < 0 || roster[i].pingMilliseconds > 9999 ||
                    !ids.Add(roster[i].playerId.Trim()))
                    return Fail("Server roster contains an invalid, duplicate or out-of-range player record.");
            }
            if (!ids.Contains(localPlayerId)) return Fail("Server roster does not contain the local player.");
            players.Clear();
            for (int i = 0; i < roster.Count; i++)
                players.Add(new MultiplayerPlayerRecord
                {
                    playerId = roster[i].playerId.Trim(),
                    displayName = roster[i].displayName.Trim(),
                    vehicleId = roster[i].vehicleId.Trim(),
                    paintIndex = roster[i].paintIndex,
                    isReady = roster[i].isReady,
                    pingMilliseconds = roster[i].pingMilliseconds
                });
            return true;
        }

        public bool AcceptServerResult(MultiplayerMatchResult result)
        {
            if (State != MultiplayerSessionState.Racing || result == null || !result.IsEligibleForOnlineReward())
                return Fail("Online result rejected: server verification is missing or invalid.");
            if (result.playerId != localPlayerId)
                return Fail("Online result belongs to a different player.");
            State = MultiplayerSessionState.Results;
            return true;
        }

        public bool LeaveRoom()
        {
            if (State == MultiplayerSessionState.Offline) return true;
            if (transport == null) { ResetSession(); return true; }
            State = MultiplayerSessionState.Disconnecting;
            string error;
            if (!transport.LeaveRoom(out error)) return Fail(string.IsNullOrEmpty(error) ? "Could not leave room cleanly." : error);
            ResetSession();
            return true;
        }

        private bool CanBeginSession()
        {
            return State == MultiplayerSessionState.Offline || State == MultiplayerSessionState.Error;
        }

        private void AddLocalPlayer()
        {
            string safeName = string.IsNullOrWhiteSpace(localDisplayName) ? "Player" : localDisplayName.Trim();
            if (safeName.Length > 24) safeName = safeName.Substring(0, 24);
            string safeVehicleId = string.IsNullOrWhiteSpace(localVehicleId) ? "pk-061" : localVehicleId.Trim();
            if (safeVehicleId.Length > 64) safeVehicleId = safeVehicleId.Substring(0, 64);
            players.Add(new MultiplayerPlayerRecord
            {
                playerId = localPlayerId,
                displayName = safeName,
                vehicleId = safeVehicleId,
                paintIndex = Mathf.Clamp(localPaintIndex, 0, 19),
                isReady = false,
                pingMilliseconds = 0
            });
        }

        private static MultiplayerRoomSettings CloneRoomSettings(MultiplayerRoomSettings source)
        {
            if (source == null) return null;
            return new MultiplayerRoomSettings
            {
                roomCode = source.roomCode,
                trackId = source.trackId,
                maxPlayers = source.maxPlayers,
                laps = source.laps,
                isPrivate = source.isPrivate
            };
        }

        private MultiplayerPlayerRecord FindLocalPlayer()
        {
            for (int i = 0; i < players.Count; i++)
                if (players[i].playerId == localPlayerId) return players[i];
            return null;
        }

        private bool RecoverableError(string message)
        {
            LastError = string.IsNullOrEmpty(message) ? "Multiplayer operation could not be completed." : message;
            return false;
        }

        private bool Fail(string message)
        {
            SetError(message);
            return false;
        }

        private void SetError(string message)
        {
            LastError = string.IsNullOrEmpty(message) ? "Multiplayer operation failed." : message;
            State = MultiplayerSessionState.Error;
        }

        private void ClearError() { LastError = null; }

        private void ResetSession()
        {
            players.Clear();
            currentRoom = null;
            IsHost = false;
            ClearError();
            State = MultiplayerSessionState.Offline;
        }
    }
}
