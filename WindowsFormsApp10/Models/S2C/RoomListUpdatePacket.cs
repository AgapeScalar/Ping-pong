using Newtonsoft.Json;
using System.Collections.Generic;

namespace WindowsFormsApp10.Models.S2C
{
    public class RoomListUpdatePacket : BasePacket
    {
        [JsonProperty("rooms")]
        public List<RoomInfo> Rooms { get; set; }

        public RoomListUpdatePacket() : base(PacketType.RoomListUpdate)
        {
            Rooms = new List<RoomInfo>();
        }
    }
}