namespace ChatRoom.Services.Models.ChatRoom;

public class UserFormModel
{
    public int Id { get; init; }
    public string RoomName { get; init; } = string.Empty;
    public string OwnerId { get; init; } = string.Empty;
    public IReadOnlyList<RoomMemberModel> Users { get; init; } = [];
}
