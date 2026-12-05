using PentagonLauncher.Shared.Models.Lobby;
using PentagonLauncher.Shared.Models;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;
namespace PentagonLauncher.Launcher.Networking;
public partial class LauncherTcpClient
{
    public async Task<List<LeaderboardEntry>> GetLeaderboardAsync(GameId game)
    {
        var response = await SendRequestAsync(LeaderboardSerializer.CreateRequest(game));
        if (response.Opcode == Opcode.S2C_ErrorResponse)
            throw new InvalidOperationException(ErrorPacketSerializer.ReadErrorResponsePacket(response).Message);
        return LeaderboardSerializer.ReadResponse(response);
    }
}
