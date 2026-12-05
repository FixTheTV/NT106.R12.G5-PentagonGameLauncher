using PentagonLauncher.Shared.Models.Lobby;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;
using System.Collections.Concurrent;

namespace PentagonLauncher.Launcher.Networking;
public partial class LauncherTcpClient
{
    public event Action<Packet>? LobbyNotification;
    public ConcurrentDictionary<byte, LobbyStateUpdate> LobbyPlayers { get; } = new();
    private bool HandleLobbyPush(Packet packet)
    {
        if (packet.Opcode == Opcode.S2C_LobbyStateUpdate)
        {
            var update = LobbyPacketSerializer.ReadLobbyStateUpdate(packet);
            if (update.PlayerSlot > 1) throw new ProtocolException("Slot phòng không hợp lệ.");
            LobbyPlayers[update.PlayerSlot] = update;
        }
        else if (packet.Opcode == Opcode.S2C_LobbyChat) LobbyPacketSerializer.ReadLobbyChat(packet);
        else if (packet.Opcode == Opcode.S2C_GameReady) LobbyPacketSerializer.ReadGameReady(packet);
        else return false;
        LobbyNotification?.Invoke(packet);
        return true;
    }
    public async Task<JoinLobbyResponse> LobbyRequestAsync(byte[] bytes)
    {
        try
        {
            var response = await SendRequestAsync(bytes);
            if (response.Opcode == Opcode.S2C_ErrorResponse)
                return new JoinLobbyResponse { Message = ErrorPacketSerializer.ReadErrorResponsePacket(response).Message };
            return LobbyPacketSerializer.ReadJoinLobbyResponse(response);
        }
        catch (Exception e) { return new JoinLobbyResponse { Message = DescribeError(e) }; }
    }
}
