using Newtonsoft.Json;

namespace WindowsFormsApp10.Models.C2S
{
    public class CreateRoomRequest : BasePacket
    {
        [JsonProperty("roomName")]
        public string RoomName { get; set; }

        public CreateRoomRequest() : base(PacketType.CreateRoomRequest)
        {
        }

        public CreateRoomRequest(string roomName) : base(PacketType.CreateRoomRequest)
        {
            RoomName = roomName;
        }
    }
}