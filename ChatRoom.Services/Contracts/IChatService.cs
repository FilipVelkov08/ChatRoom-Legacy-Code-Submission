using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts;

public interface IChatService
{
    Task<(OperationStatus Status, ChatRoomViewModel? Room)> GetChatDetailsAsync(int roomId, string userId);
    Task<int> SaveChatRoomAsync(ChatRoomFormModel model, string ownerId);
    Task<(OperationStatus Status, ChatRoomModel? Room)> GetOwnedRoomAsync(int roomId, string userId);
    Task<OperationStatus> EditChatRoomAsync(int roomId, ChatRoomFormModel model, string userId);
    Task<OperationStatus> DeleteChatRoomAsync(int roomId, string userId);
}
