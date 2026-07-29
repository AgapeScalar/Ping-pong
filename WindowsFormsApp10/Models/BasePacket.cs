using Newtonsoft.Json;

namespace WindowsFormsApp10.Models
{
    public abstract class BasePacket
    {
        [JsonProperty("type")]
        public PacketType Type { get; set; }

        protected BasePacket(PacketType type)
        {
            Type = type;
        }
    }
}