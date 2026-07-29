namespace WindowsFormsApp10.Models
{
    public enum PacketType
    {
        // Client to Server
        JoinRoomRequest,
        CreateRoomRequest,
        MoveInput,

        // Server to Client
        ConnectionResponse,
        RoomStateUpdate,
        GameEvent,
        RoomListUpdate
    }
}