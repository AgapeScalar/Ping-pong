using Newtonsoft.Json;

namespace WindowsFormsApp10.Models.C2S
{
    public class JoinRoomRequest : BasePacket
    {
        [JsonProperty("roomId")]
        public string RoomId { get; set; }

        public JoinRoomRequest() : base(PacketType.JoinRoomRequest)
        {
        }

        public JoinRoomRequest(string roomId) : base(PacketType.JoinRoomRequest)
        {
            RoomId = roomId;
        }
    }
}