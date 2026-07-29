using Newtonsoft.Json;

namespace WindowsFormsApp10.Models
{
    public class RoomInfo
    {
        [JsonProperty("roomId")]
        public string RoomId { get; set; }

        [JsonProperty("roomName")]
        public string RoomName { get; set; }

        [JsonProperty("playerCount")]
        public int PlayerCount { get; set; }

        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }

        [JsonProperty("state")]
        public RoomState State { get; set; }

        public RoomInfo()
        {
            MaxPlayers = 2;
        }
    }
}