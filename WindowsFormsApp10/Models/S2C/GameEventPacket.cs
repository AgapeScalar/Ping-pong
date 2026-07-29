using Newtonsoft.Json;

namespace WindowsFormsApp10.Models.S2C
{
    public class GameEventPacket : BasePacket
    {
        [JsonProperty("eventType")]
        public GameEventType EventType { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public object Data { get; set; }

        public GameEventPacket() : base(PacketType.GameEvent)
        {
        }

        public GameEventPacket(GameEventType eventType, string message = null, object data = null) 
            : base(PacketType.GameEvent)
        {
            EventType = eventType;
            Message = message;
            Data = data;
        }
    }
}