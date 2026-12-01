using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Models.Home;

public class HomeViewModel
{
    public IReadOnlyList<ChatRoomModel> ChatRooms { get; init; } = [];
}
