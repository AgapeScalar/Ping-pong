using Newtonsoft.Json;

namespace WindowsFormsApp10.Models.S2C
{
    public class ConnectionResponse : BasePacket
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("playerId")]
        public string PlayerId { get; set; }

        public ConnectionResponse() : base(PacketType.ConnectionResponse)
        {
        }

        public ConnectionResponse(bool success, string message, string playerId = null) 
            : base(PacketType.ConnectionResponse)
        {
            Success = success;
            Message = message;
            PlayerId = playerId;
        }
    }
}