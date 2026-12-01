using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts;

public interface IUserService
{
    Task<(OperationStatus Status, UserFormModel? Form)> GetUsersToAddAsync(int roomId, string ownerId);
    Task<(OperationStatus Status, UserFormModel? Form)> GetUsersToRemoveAsync(int roomId, string ownerId);
    Task<OperationStatus> AddUserToRoomAsync(int roomId, string userId, string ownerId);
    Task<OperationStatus> RemoveUserFromRoomAsync(int roomId, string userId, string ownerId);
}
