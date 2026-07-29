using Newtonsoft.Json;

namespace WindowsFormsApp10.Models.C2S
{
    public class MoveInputPacket : BasePacket
    {
        [JsonProperty("direction")]
        public Direction Direction { get; set; }

        public MoveInputPacket() : base(PacketType.MoveInput)
        {
        }

        public MoveInputPacket(Direction direction) : base(PacketType.MoveInput)
        {
            Direction = direction;
        }
    }
}