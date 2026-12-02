using System.Text.Json;

namespace PentagonLauncher.Shared.Protocol.Serializers;

// The service connection uses the same length/opcode/string framing as launcher packets.
public static class GameControlSerializer
{
    public static byte[] Create<T>(T message)
    {
        var writer = new PacketWriter();
        writer.WriteString(JsonSerializer.Serialize(message));
        return writer.Build(Opcode.GameControl);
    }

    public static JsonElement Read(Packet packet)
    {
        PacketGuard.EnsureOpcode(packet, Opcode.GameControl);
        var reader = new PacketReader(packet.Payload);
        string json = reader.ReadString(16000);
        reader.EnsureFullyRead();
        return JsonSerializer.Deserialize<JsonElement>(json);
    }
}
