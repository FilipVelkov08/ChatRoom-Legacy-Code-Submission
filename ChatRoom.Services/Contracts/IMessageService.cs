using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Contracts;

public interface IMessageService
{
    Task<OperationStatus> SaveMessageAsync(int roomId, MessageFormModel model, string userId);
}
