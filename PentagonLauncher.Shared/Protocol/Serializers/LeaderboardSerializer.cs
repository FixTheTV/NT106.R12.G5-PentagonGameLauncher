using PentagonLauncher.Shared.Models.Lobby;
using PentagonLauncher.Shared.Models;
namespace PentagonLauncher.Shared.Protocol.Serializers;
public static class LeaderboardSerializer
{
    public static byte[] CreateRequest(GameId game)
    {
        var writer = new PacketWriter();
        if (game != GameId.TicTacToe) writer.WriteByte((byte)game);
        return writer.Build(Opcode.C2S_LeaderboardRequest);
    }
    public static GameId ReadRequest(Packet packet)
    {
        PacketGuard.EnsureOpcode(packet, Opcode.C2S_LeaderboardRequest);
        return packet.Payload switch
        {
            [] or [0] => GameId.TicTacToe,
            [1] => GameId.CrossFire,
            _ => throw new ProtocolException("Game không hợp lệ.")
        };
    }
    public static byte[] CreateResponse(IReadOnlyList<LeaderboardEntry> entries)
    {
        if (entries.Count > 10) throw new ProtocolException("Leaderboard tối đa 10 người.");
        var w = new PacketWriter(); w.WriteByte((byte)entries.Count);
        foreach (var entry in entries) { w.WriteString(entry.Username); w.WriteString(entry.Game); w.WriteInt32(entry.Wins); w.WriteInt32(entry.Losses); }
        return w.Build(Opcode.S2C_LeaderboardResponse);
    }
    public static List<LeaderboardEntry> ReadResponse(Packet packet)
    {
        PacketGuard.EnsureOpcode(packet, Opcode.S2C_LeaderboardResponse);
        var r = new PacketReader(packet.Payload); int count = r.ReadByte();
        if (count > 10) throw new ProtocolException("Leaderboard vượt quá 10 người.");
        var rows = new List<LeaderboardEntry>();
        for (int i = 0; i < count; i++)
        {
            var row = new LeaderboardEntry(r.ReadString(PacketConstants.MaximumUsernameByteLength), r.ReadString(80), r.ReadInt32(), r.ReadInt32());
            if (row.Wins < 0 || row.Losses < 0) throw new ProtocolException("Kết quả trận không hợp lệ.");
            rows.Add(row);
        }
        r.EnsureFullyRead(); return rows;
    }
}
