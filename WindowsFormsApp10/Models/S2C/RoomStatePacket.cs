using Newtonsoft.Json;

namespace WindowsFormsApp10.Models.S2C
{
    public class RoomStatePacket : BasePacket
    {
        [JsonProperty("roomId")]
        public string RoomId { get; set; }

        [JsonProperty("ballX")]
        public float BallX { get; set; }

        [JsonProperty("ballY")]
        public float BallY { get; set; }

        [JsonProperty("player1Y")]
        public float Player1Y { get; set; }

        [JsonProperty("player2Y")]
        public float Player2Y { get; set; }

        [JsonProperty("score1")]
        public int Score1 { get; set; }

        [JsonProperty("score2")]
        public int Score2 { get; set; }

        [JsonProperty("roomState")]
        public RoomState RoomState { get; set; }

        public RoomStatePacket() : base(PacketType.RoomStateUpdate)
        {
        }
    }
}