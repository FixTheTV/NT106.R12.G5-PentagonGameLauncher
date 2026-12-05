using PentagonLauncher.Shared.Models.Lobby;
using System;
using System.Collections.Generic;
using System.Text;
// Chuyển các nodel Lobby thành packet, phụ trách Opcode 1101-1104, 2101-2103.
namespace PentagonLauncher.Shared.Protocol.Serializers
{

    public static class LobbyPacketSerializer
    {
        public static byte[] CreateQuickPlayRequest(GameId game = GameId.TicTacToe) => GameRequest(Opcode.C2S_QuickPlayRequest, game);
        public static byte[] CreateCreateRequest(GameId game = GameId.TicTacToe) => GameRequest(Opcode.C2S_CreateLobbyRequest, game);
        private static byte[] GameRequest(Opcode opcode, GameId game)
        {
            var writer = new PacketWriter();
            if (game != GameId.TicTacToe) writer.WriteByte((byte)game);
            return writer.Build(opcode);
        }
        private static GameId ReadGame(byte value) => value switch
        {
            0 => GameId.TicTacToe, 1 => GameId.CrossFire,
            _ => throw new ProtocolException("Unknown game.")
        };
        public static GameId ReadGameRequest(Packet packet, Opcode opcode)
        {
            PacketGuard.EnsureOpcode(packet, opcode);
            return packet.Payload.Length switch
            {
                0 => GameId.TicTacToe, 1 => ReadGame(packet.Payload[0]),
                _ => throw new ProtocolException("Invalid game selection.")
            };
        }
        public static byte[] CreateGameReady(GameLaunchInfo info)
        {
            var w = new PacketWriter(); w.WriteInt32(info.LobbyId); w.WriteString(info.MatchId);
            w.WriteString(info.Host); w.WriteInt32(info.Port); w.WriteString(info.Ticket);
            if (info.Game != GameId.TicTacToe) w.WriteByte((byte)info.Game);
            return w.Build(Opcode.S2C_GameReady);
        }
        public static GameLaunchInfo ReadGameReady(Packet packet)
        {
            PacketGuard.EnsureOpcode(packet, Opcode.S2C_GameReady);
            var r = new PacketReader(packet.Payload);
            var info = new GameLaunchInfo(r.ReadInt32(), r.ReadString(64), r.ReadString(255), r.ReadInt32(), r.ReadString(128));
            if (r.RemainingBytes > 0) info = info with { Game = ReadGame(r.ReadByte()) };
            r.EnsureFullyRead();
            return info;
        }
        public static byte[] CreateJoinLobbyRequestPacket(
            JoinLobbyRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            PacketWriter writer = new();

            writer.WriteInt32(request.LobbyId);

            return writer.Build(Opcode.C2S_JoinLobbyRequest);
        }

        public static JoinLobbyRequest ReadJoinLobbyRequest(Packet packet)
        {
            PacketGuard.EnsureOpcode(packet, Opcode.C2S_JoinLobbyRequest);

            PacketReader reader = new(packet.Payload);

            int lobbyId = reader.ReadInt32();

            reader.EnsureFullyRead();

            return new JoinLobbyRequest
            {
                LobbyId = lobbyId
            };
        }

        public static byte[] CreateJoinLobbyResponsePacket(
            JoinLobbyResponse response)
        {
            ArgumentNullException.ThrowIfNull(response);

            PacketWriter writer = new();

            writer.WriteBoolean(response.Success);
            writer.WriteInt32(response.LobbyId);
            writer.WriteInt32(response.PlayerCount);
            writer.WriteString(response.Message);
            writer.WriteByte(response.LocalSlot);
            if (response.Game != GameId.TicTacToe) writer.WriteByte((byte)response.Game);

            return writer.Build(Opcode.S2C_JoinLobbyResponse);
        }

        public static JoinLobbyResponse ReadJoinLobbyResponse(Packet packet)
        {
            PacketGuard.EnsureOpcode(packet, Opcode.S2C_JoinLobbyResponse);

            PacketReader reader = new(packet.Payload);

            bool success = reader.ReadBoolean();
            int lobbyId = reader.ReadInt32();
            int playerCount = reader.ReadInt32();

            string message = reader.ReadString(
                PacketConstants.MaximumMessageByteLength);
            byte localSlot = reader.ReadByte();
            var game = reader.RemainingBytes == 0 ? GameId.TicTacToe : ReadGame(reader.ReadByte());

            reader.EnsureFullyRead();

            return new JoinLobbyResponse
            {
                Success = success,
                LobbyId = lobbyId,
                PlayerCount = playerCount,
                Message = message,
                Game = game,
                LocalSlot = localSlot
            };
        }

        public static byte[] CreateLeaveLobbyRequestPacket()
        {
            PacketWriter writer = new();

            return writer.Build(Opcode.C2S_LeaveLobbyRequest);
        }

        public static void ReadLeaveLobbyRequest(Packet packet)
        {
            PacketGuard.EnsureOpcode(packet, Opcode.C2S_LeaveLobbyRequest);
            PacketGuard.EnsureEmptyPayload(packet);
        }

        public static byte[] CreateSetReadyStateRequestPacket(
            SetReadyStateRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            PacketWriter writer = new();

            writer.WriteBoolean(request.IsReady);

            return writer.Build(Opcode.C2S_SetReadyStateRequest);
        }

        public static SetReadyStateRequest ReadSetReadyStateRequest(Packet packet)
        {
            PacketGuard.EnsureOpcode(packet, Opcode.C2S_SetReadyStateRequest);

            PacketReader reader = new(packet.Payload);

            bool isReady = reader.ReadBoolean();

            reader.EnsureFullyRead();

            return new SetReadyStateRequest
            {
                IsReady = isReady
            };
        }

        public static byte[] CreateLobbyChatRequestPacket(
            LobbyChatRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            PacketWriter writer = new();

            writer.WriteString(request.Message);

            return writer.Build(Opcode.C2S_LobbyChat);
        }

        public static LobbyChatRequest ReadLobbyChatRequest(Packet packet)
        {
            PacketGuard.EnsureOpcode(packet, Opcode.C2S_LobbyChat);

            PacketReader reader = new(packet.Payload);

            string message = reader.ReadString(
                PacketConstants.MaximumChatByteLength);

            reader.EnsureFullyRead();

            return new LobbyChatRequest
            {
                Message = message
            };
        }

        public static byte[] CreateLobbyStateUpdatePacket(
            LobbyStateUpdate update)
        {
            ArgumentNullException.ThrowIfNull(update);

            PacketWriter writer = new();

            writer.WriteInt32(update.LobbyId);
            writer.WriteInt32(update.PlayerCount);
            writer.WriteByte(update.PlayerSlot);
            writer.WriteBoolean(update.IsReady);
            writer.WriteString(update.Username);

            return writer.Build(Opcode.S2C_LobbyStateUpdate);
        }

        public static LobbyStateUpdate ReadLobbyStateUpdate(Packet packet)
        {
            PacketGuard.EnsureOpcode(packet, Opcode.S2C_LobbyStateUpdate);

            PacketReader reader = new(packet.Payload);

            int lobbyId = reader.ReadInt32();
            int playerCount = reader.ReadInt32();
            byte playerSlot = reader.ReadByte();
            bool isReady = reader.ReadBoolean();

            string username = reader.ReadString(
                PacketConstants.MaximumUsernameByteLength);

            reader.EnsureFullyRead();

            return new LobbyStateUpdate
            {
                LobbyId = lobbyId,
                PlayerCount = playerCount,
                PlayerSlot = playerSlot,
                IsReady = isReady,
                Username = username
            };
        }

        public static byte[] CreateLobbyChatPacket(
            LobbyChatMessage chatMessage)
        {
            ArgumentNullException.ThrowIfNull(chatMessage);

            PacketWriter writer = new();

            writer.WriteString(chatMessage.Username);
            writer.WriteString(chatMessage.Message);

            return writer.Build(Opcode.S2C_LobbyChat);
        }

        public static LobbyChatMessage ReadLobbyChat(Packet packet)
        {
            PacketGuard.EnsureOpcode(packet, Opcode.S2C_LobbyChat);

            PacketReader reader = new(packet.Payload);

            string username = reader.ReadString(
                PacketConstants.MaximumUsernameByteLength);

            string message = reader.ReadString(
                PacketConstants.MaximumChatByteLength);

            reader.EnsureFullyRead();

            return new LobbyChatMessage
            {
                Username = username,
                Message = message
            };
        }
    }
}
